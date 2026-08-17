using System.Text.Json;
using PharmacyApi.Models;

namespace PharmacyApi.Services;

// Simple JSON-file-backed store per the assessment's "no database" requirement.
// A SemaphoreSlim serializes reads/writes since ASP.NET Core can process requests concurrently.
public class MedicineStore
{
    private readonly string _medicinesPath;
    private readonly string _salesPath;
    private readonly SemaphoreSlim _lock = new(1, 1);
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase
    };

    private List<Medicine> _medicines = new();
    private List<SaleRecord> _sales = new();

    public MedicineStore(IWebHostEnvironment env)
    {
        var dataDir = Path.Combine(env.ContentRootPath, "Data");
        Directory.CreateDirectory(dataDir);
        _medicinesPath = Path.Combine(dataDir, "medicines.json");
        _salesPath = Path.Combine(dataDir, "sales.json");
        Load();
    }

    private void Load()
    {
        if (File.Exists(_medicinesPath))
        {
            var json = File.ReadAllText(_medicinesPath);
            _medicines = JsonSerializer.Deserialize<List<Medicine>>(json, JsonOptions) ?? new();
        }
        else
        {
            _medicines = SeedData.Medicines();
            PersistMedicines();
        }

        _sales = File.Exists(_salesPath)
            ? JsonSerializer.Deserialize<List<SaleRecord>>(File.ReadAllText(_salesPath), JsonOptions) ?? new()
            : new();
    }

    private void PersistMedicines() => File.WriteAllText(_medicinesPath, JsonSerializer.Serialize(_medicines, JsonOptions));
    private void PersistSales() => File.WriteAllText(_salesPath, JsonSerializer.Serialize(_sales, JsonOptions));

    public async Task<IReadOnlyList<Medicine>> GetAllAsync()
    {
        await _lock.WaitAsync();
        try { return _medicines.ToList(); }
        finally { _lock.Release(); }
    }

    public async Task<IReadOnlyList<Medicine>> SearchAsync(string query)
    {
        await _lock.WaitAsync();
        try
        {
            if (string.IsNullOrWhiteSpace(query)) return _medicines.ToList();
            return _medicines.Where(m =>
                m.FullName.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                m.Brand.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                m.Notes.Contains(query, StringComparison.OrdinalIgnoreCase)
            ).ToList();
        }
        finally { _lock.Release(); }
    }

    public async Task<Medicine> AddAsync(Medicine medicine)
    {
        await _lock.WaitAsync();
        try
        {
            medicine.Id = Guid.NewGuid();
            _medicines.Add(medicine);
            PersistMedicines();
            return medicine;
        }
        finally { _lock.Release(); }
    }

    public async Task<Medicine?> GetByIdAsync(Guid id)
    {
        await _lock.WaitAsync();
        try { return _medicines.FirstOrDefault(m => m.Id == id); }
        finally { _lock.Release(); }
    }

    public async Task<IReadOnlyList<SaleRecord>> GetSalesAsync()
    {
        await _lock.WaitAsync();
        try { return _sales.ToList(); }
        finally { _lock.Release(); }
    }

    // Returns null if the medicine doesn't exist or there isn't enough stock.
    public async Task<SaleRecord?> RecordSaleAsync(Guid medicineId, int quantitySold)
    {
        await _lock.WaitAsync();
        try
        {
            var medicine = _medicines.FirstOrDefault(m => m.Id == medicineId);
            if (medicine is null || quantitySold <= 0 || medicine.Quantity < quantitySold) return null;

            medicine.Quantity -= quantitySold;
            var sale = new SaleRecord
            {
                MedicineId = medicine.Id,
                MedicineName = medicine.FullName,
                QuantitySold = quantitySold,
                UnitPrice = medicine.Price
            };
            _sales.Add(sale);
            PersistMedicines();
            PersistSales();
            return sale;
        }
        finally { _lock.Release(); }
    }
}

namespace PharmacyApi.Models;

public class SaleRecord
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid MedicineId { get; set; }
    public string MedicineName { get; set; } = string.Empty;
    public int QuantitySold { get; set; }
    public decimal UnitPrice { get; set; }
    public decimal Total => QuantitySold * UnitPrice;
    public DateTime SoldAtUtc { get; set; } = DateTime.UtcNow;
}

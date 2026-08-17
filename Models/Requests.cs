namespace PharmacyApi.Models;

public record CreateMedicineRequest(
    string FullName,
    string Notes,
    DateOnly ExpiryDate,
    int Quantity,
    decimal Price,
    string Brand);

public record RecordSaleRequest(Guid MedicineId, int Quantity);

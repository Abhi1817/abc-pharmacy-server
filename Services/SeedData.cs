using PharmacyApi.Models;

namespace PharmacyApi.Services;

public static class SeedData
{
    public static List<Medicine> Medicines()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return new List<Medicine>
        {
            new() { FullName = "Paracetamol 500mg", Notes = "Pain reliever / fever reducer", ExpiryDate = today.AddYears(2), Quantity = 120, Price = 3.49m, Brand = "Panadol" },
            new() { FullName = "Amoxicillin 250mg", Notes = "Antibiotic", ExpiryDate = today.AddDays(15), Quantity = 40, Price = 8.75m, Brand = "Amoxil" },
            new() { FullName = "Cetirizine 10mg", Notes = "Antihistamine", ExpiryDate = today.AddMonths(6), Quantity = 6, Price = 5.20m, Brand = "Zyrtec" },
            new() { FullName = "Ibuprofen 200mg", Notes = "Anti-inflammatory", ExpiryDate = today.AddDays(10), Quantity = 8, Price = 4.10m, Brand = "Advil" },
            new() { FullName = "Metformin 500mg", Notes = "Diabetes management", ExpiryDate = today.AddYears(1), Quantity = 75, Price = 6.60m, Brand = "Glucophage" },
            new() { FullName = "Omeprazole 20mg", Notes = "Acid reflux", ExpiryDate = today.AddDays(365), Quantity = 3, Price = 7.90m, Brand = "Prilosec" },
        };
    }
}

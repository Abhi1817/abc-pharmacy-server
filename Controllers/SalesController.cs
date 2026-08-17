using Microsoft.AspNetCore.Mvc;
using PharmacyApi.Models;
using PharmacyApi.Services;

namespace PharmacyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SalesController : ControllerBase
{
    private readonly MedicineStore _store;

    public SalesController(MedicineStore store)
    {
        _store = store;
    }

    // GET /api/sales
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<SaleRecord>>> GetAll()
    {
        return Ok(await _store.GetSalesAsync());
    }

    // POST /api/sales  { medicineId, quantity }
    [HttpPost]
    public async Task<ActionResult<SaleRecord>> RecordSale([FromBody] RecordSaleRequest request)
    {
        if (request.Quantity <= 0)
            return BadRequest("Quantity must be greater than zero.");

        var sale = await _store.RecordSaleAsync(request.MedicineId, request.Quantity);
        if (sale is null)
            return BadRequest("Medicine not found or insufficient stock.");

        return Ok(sale);
    }
}

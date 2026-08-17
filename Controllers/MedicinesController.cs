using Microsoft.AspNetCore.Mvc;
using PharmacyApi.Models;
using PharmacyApi.Services;

namespace PharmacyApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicinesController : ControllerBase
{
    private readonly MedicineStore _store;

    public MedicinesController(MedicineStore store)
    {
        _store = store;
    }

    // GET /api/medicines?search=amox
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Medicine>>> GetAll([FromQuery] string? search)
    {
        var results = string.IsNullOrWhiteSpace(search)
            ? await _store.GetAllAsync()
            : await _store.SearchAsync(search);
        return Ok(results);
    }

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<Medicine>> GetById(Guid id)
    {
        var medicine = await _store.GetByIdAsync(id);
        return medicine is null ? NotFound() : Ok(medicine);
    }

    [HttpPost]
    public async Task<ActionResult<Medicine>> Create([FromBody] CreateMedicineRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.FullName))
            return BadRequest("FullName is required.");
        if (request.Quantity < 0)
            return BadRequest("Quantity cannot be negative.");
        if (request.Price < 0)
            return BadRequest("Price cannot be negative.");

        var medicine = new Medicine
        {
            FullName = request.FullName,
            Notes = request.Notes,
            ExpiryDate = request.ExpiryDate,
            Quantity = request.Quantity,
            Price = request.Price,
            Brand = request.Brand
        };

        var created = await _store.AddAsync(medicine);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }
}

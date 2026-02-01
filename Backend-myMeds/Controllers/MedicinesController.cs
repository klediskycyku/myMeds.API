using Backend_myMeds.Data;
using Backend_myMeds.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Backend_myMeds.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MedicinesController : ControllerBase
{
    private readonly AppDbContext _db;

    public MedicinesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<List<Medicine>> GetAll()
        => await _db.Medicines.AsNoTracking().ToListAsync();

    [HttpGet("{id:int}")]
    public async Task<ActionResult<Medicine>> GetById(int id)
    {
        var med = await _db.Medicines.FindAsync(id);
        return med is null ? NotFound() : Ok(med);
    }

    [HttpPost]
    public async Task<ActionResult<Medicine>> Create(Medicine medicine)
    {
        _db.Medicines.Add(medicine);
        await _db.SaveChangesAsync();
        return CreatedAtAction(nameof(GetById), new { id = medicine.Id }, medicine);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, Medicine updated)
    {
        var existing = await _db.Medicines.FindAsync(id);
        if (existing is null) return NotFound();

        existing.Name = updated.Name;
        existing.Quantity = updated.Quantity;

        await _db.SaveChangesAsync();
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        var existing = await _db.Medicines.FindAsync(id);
        if (existing is null) return NotFound();

        _db.Medicines.Remove(existing);
        await _db.SaveChangesAsync();
        return NoContent();
    }
}
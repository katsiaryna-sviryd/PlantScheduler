using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using PlantScheduler.Data;
using PlantScheduler.Models;

namespace PlantScheduler.Controllers;

public class PlantsController : ODataController
{
    private readonly PlantSchedulerDbContext _context;

    public PlantsController(PlantSchedulerDbContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public async Task<IActionResult> Get()
    {
        return Ok(_context.Plants);
    }

    [EnableQuery]
    public async Task<IActionResult> Get([FromRoute] int key)
    {
        var plant = await _context.Plants
            .Include(p => p.Waterings)
            .FirstOrDefaultAsync(p => p.Id == key);

        if (plant == null)
        {
            return NotFound();
        }

        return Ok(plant);
    }

    public async Task<IActionResult> Post([FromBody] Plant plant)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        _context.Plants.Add(plant);
        await _context.SaveChangesAsync();

        return Created(plant);
    }

    public async Task<IActionResult> Put([FromRoute] int key, [FromBody] Plant plant)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (key != plant.Id)
        {
            return BadRequest("Key mismatch");
        }

        var existingPlant = await _context.Plants.FindAsync(key);
        if (existingPlant == null)
        {
            return NotFound();
        }

        _context.Entry(existingPlant).CurrentValues.SetValues(plant);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await PlantExistsAsync(key))
            {
                return NotFound();
            }
            throw;
        }

        return Updated(plant);
    }

    public async Task<IActionResult> Patch([FromRoute] int key, [FromBody] Delta<Plant> delta)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var plant = await _context.Plants.FindAsync(key);
        if (plant == null)
        {
            return NotFound();
        }

        delta.Patch(plant);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await PlantExistsAsync(key))
            {
                return NotFound();
            }
            throw;
        }

        return Updated(plant);
    }

    public async Task<IActionResult> Delete([FromRoute] int key)
    {
        var plant = await _context.Plants.FindAsync(key);
        if (plant == null)
        {
            return NotFound();
        }

        _context.Plants.Remove(plant);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> PlantExistsAsync(int key)
    {
        return await _context.Plants.AnyAsync(p => p.Id == key);
    }
}

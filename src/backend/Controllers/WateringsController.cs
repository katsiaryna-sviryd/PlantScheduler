using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.OData.Deltas;
using Microsoft.AspNetCore.OData.Query;
using Microsoft.AspNetCore.OData.Routing.Controllers;
using Microsoft.EntityFrameworkCore;
using PlantScheduler.Data;
using PlantScheduler.Models;

namespace PlantScheduler.Controllers;

public class WateringsController : ODataController
{
    private readonly PlantSchedulerDbContext _context;

    public WateringsController(PlantSchedulerDbContext context)
    {
        _context = context;
    }

    [EnableQuery]
    public async Task<IActionResult> Get()
    {
        return Ok(_context.Waterings);
    }

    [EnableQuery]
    public async Task<IActionResult> Get([FromRoute] int key)
    {
        var watering = await _context.Waterings
            .Include(w => w.Plant)
            .FirstOrDefaultAsync(w => w.Id == key);

        if (watering == null)
        {
            return NotFound();
        }

        return Ok(watering);
    }

    public async Task<IActionResult> Post([FromBody] Watering watering)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        // Verify that the PlantId exists
        var plantExists = await _context.Plants.AnyAsync(p => p.Id == watering.PlantId);
        if (!plantExists)
        {
            return BadRequest("Invalid PlantId");
        }

        _context.Waterings.Add(watering);
        await _context.SaveChangesAsync();

        return Created(watering);
    }

    public async Task<IActionResult> Put([FromRoute] int key, [FromBody] Watering watering)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        if (key != watering.Id)
        {
            return BadRequest("Key mismatch");
        }

        var existingWatering = await _context.Waterings.FindAsync(key);
        if (existingWatering == null)
        {
            return NotFound();
        }

        // Verify that the PlantId exists
        var plantExists = await _context.Plants.AnyAsync(p => p.Id == watering.PlantId);
        if (!plantExists)
        {
            return BadRequest("Invalid PlantId");
        }

        _context.Entry(existingWatering).CurrentValues.SetValues(watering);

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await WateringExistsAsync(key))
            {
                return NotFound();
            }
            throw;
        }

        return Updated(watering);
    }

    public async Task<IActionResult> Patch([FromRoute] int key, [FromBody] Delta<Watering> delta)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(ModelState);
        }

        var watering = await _context.Waterings.FindAsync(key);
        if (watering == null)
        {
            return NotFound();
        }

        delta.Patch(watering);

        // If PlantId was changed, verify it exists
        if (delta.GetChangedPropertyNames().Contains("PlantId"))
        {
            var plantExists = await _context.Plants.AnyAsync(p => p.Id == watering.PlantId);
            if (!plantExists)
            {
                return BadRequest("Invalid PlantId");
            }
        }

        try
        {
            await _context.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await WateringExistsAsync(key))
            {
                return NotFound();
            }
            throw;
        }

        return Updated(watering);
    }

    public async Task<IActionResult> Delete([FromRoute] int key)
    {
        var watering = await _context.Waterings.FindAsync(key);
        if (watering == null)
        {
            return NotFound();
        }

        _context.Waterings.Remove(watering);
        await _context.SaveChangesAsync();

        return NoContent();
    }

    private async Task<bool> WateringExistsAsync(int key)
    {
        return await _context.Waterings.AnyAsync(w => w.Id == key);
    }
}

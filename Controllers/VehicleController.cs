using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class VehicleController : ControllerBase {
    public VehicleController(ToLam db)
    {
        _db = db;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Vehicle>> Get(string id)
    {
        var type = await _db.Vehicles.FindAsync(id);
        if (type != null)
            return Ok(type);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Vehicle>>> Get()
    {
        return Ok(await _db.Set<Models.Vehicle>().ToListAsync());
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var type = await _db.Vehicles.FindAsync(id);

        if (type != null) {
            _db.Vehicles.Remove(type);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<Models.Vehicle>> Post(
        Models.Vehicle vehicle)
    {
        _db.Vehicles.Add(vehicle);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = vehicle.Id }, vehicle
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(
        string id,
        Models.Vehicle vehicle)
    {
        if (id != vehicle.Id)
            return BadRequest();

        _db.Entry(vehicle).State = EntityState.Modified;

        try {
            await _db.SaveChangesAsync();
        } catch (DbUpdateConcurrencyException) {
            if (!await VehicleExists(id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    private async Task<bool> VehicleExists(string id)
        => await _db.Vehicles.AnyAsync(e => e.Id == id);

    private ToLam _db;
}


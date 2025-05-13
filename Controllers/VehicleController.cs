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

    private ToLam _db;
}


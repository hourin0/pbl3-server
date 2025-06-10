using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pbl3.Dto;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class VehicleController : ControllerBase {
    public VehicleController(ToLam db)
    {
        _db = db;
    }    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Vehicle>> Get(string id)
    {
        var vehicle = await IncludeVehicles()
            .Include(v => v.Reports)
                .ThenInclude(r => r.Person)
            .Include(v => v.Reports)
                .ThenInclude(r => r.Police)
                    .ThenInclude(p => p.Person)
            .FirstOrDefaultAsync(v => v.Id == id);
            
        if (vehicle != null)
            return Ok(vehicle);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Vehicle>>> Get()
    {
        var vehicles = await IncludeVehicles().ToListAsync();
        return Ok(vehicles);
    }

    [HttpPost]
    public async Task<ActionResult<Models.Vehicle>> Post(VehicleCreateDto dto)
    {
        var vehicle = new Models.Vehicle {
            Id = dto.Id,
            BrandId = dto.BrandId,
            TypeId = dto.TypeId,
            OwnerId = dto.OwnerId
        };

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

    private IQueryable<Models.Vehicle> IncludeVehicles()
        => _db.Vehicles
            .Include(v => v.Brand)
            .Include(v => v.Owner)
            .Include(v => v.Type);

    private async Task<bool> VehicleExists(string id)
        => await _db.Vehicles.AnyAsync(e => e.Id == id);

    private ToLam _db;
}


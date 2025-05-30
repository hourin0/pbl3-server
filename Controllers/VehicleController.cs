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
        var veh = await IncludeVehicles()
            .FirstOrDefaultAsync(v => v.Id == id);
        if (veh != null)
            return Ok(veh);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Vehicle>>> Get()
    {
        var list = await IncludeVehicles()
            .ToListAsync();
        return Ok(list);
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
    }    [HttpPut("{id}")]
    public async Task<IActionResult> Put(
        string id,
        Models.Vehicle vehicle)
    {
        // Cho phép thay đổi ID (biển số xe)
        if (id != vehicle.Id)
        {
            // Tìm xe hiện tại theo ID cũ
            var existingVehicle = await _db.Vehicles.FindAsync(id);
            if (existingVehicle == null)
                return NotFound();
            
            // Kiểm tra xem ID mới đã tồn tại chưa
            if (await VehicleExists(vehicle.Id))
                return BadRequest("Biển số xe mới đã tồn tại trong hệ thống.");
                
            // Xóa bản ghi cũ
            _db.Vehicles.Remove(existingVehicle);
            
            // Thêm bản ghi mới với ID mới
            _db.Vehicles.Add(vehicle);
        }
        else
        {
            // ID không thay đổi, cập nhật bình thường
            _db.Entry(vehicle).State = EntityState.Modified;
        }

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


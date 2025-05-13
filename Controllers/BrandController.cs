using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class BrandController : ControllerBase {
    public BrandController(ToLam db)
    {
        _db = db;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Brand>> Get(int id)
    {
        var type = await _db.Brands.FindAsync(id);
        if (type != null)
            return Ok(type);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Brand>>> Get()
    {
        return Ok(await _db.Set<Models.Brand>().ToListAsync());
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var type = await _db.Brands.FindAsync(id);

        if (type != null) {
            _db.Brands.Remove(type);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    private ToLam _db;
}


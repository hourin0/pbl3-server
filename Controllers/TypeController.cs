using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class TypeController : ControllerBase {
    public TypeController(ToLam db)
    {
        _db = db;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Type>> GetType(int id)
    {
        var type = await _db.Types.FindAsync(id);
        if (type != null)
            return Ok(type);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Type>>> GetTypes()
    {
        return Ok(await _db.Set<Models.Type>().ToListAsync());
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteType(int id)
    {
        var type = await _db.Types.FindAsync(id);

        if (type != null) {
            _db.Types.Remove(type);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    private ToLam _db;
}


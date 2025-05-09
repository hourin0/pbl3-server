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
    public async Task<ActionResult<Models.Type>> GetTypes(int id)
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

    private ToLam _db;
}


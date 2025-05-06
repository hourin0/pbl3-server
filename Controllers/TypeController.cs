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
        return await _db.Types.FirstOrDefaultAsync(e => e.Id == id);
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Type>>> GetTypes()
    {
        return await _db.Set<Models.Type>().ToListAsync();
    }

    private ToLam _db;
}


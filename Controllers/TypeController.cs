using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class TypeController : ControllerBase {
    private ToLam _db;

    public TypeController(ToLam db)
    {
        _db = db;
    }

    public async Task<ActionResult<IEnumerable<Models.Type>>> GetTypes()
    {
        return await _db.Set<Models.Type>().ToListAsync();
    }
}


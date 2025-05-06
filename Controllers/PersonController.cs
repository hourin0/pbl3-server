using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase {
    public PersonController(ToLam db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Person>>> GetTypes()
    {
        return await _db.Set<Models.Person>().ToListAsync();
    }

    private ToLam _db;
}


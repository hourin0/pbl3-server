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

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Person>> GetTypes(string id)
    {
        var person = await _db.People.FindAsync(id);
        if (person != null)
            return Ok(person);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Person>>> GetTypes()
    {
        return Ok(await _db.Set<Models.Person>().ToListAsync());
    }

    private ToLam _db;
}


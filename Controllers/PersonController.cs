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
    public async Task<ActionResult<Models.Person>> GetPerson(string id)
    {
        var person = await _db.People.FindAsync(id);
        if (person != null)
            return Ok(person);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Person>>> GetPerson()
    {
        return Ok(await _db.Set<Models.Person>().ToListAsync());
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeletePerson(string id)
    {
        var person = await _db.People.FindAsync(id);

        if (person != null) {
            _db.People.Remove(person);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    private ToLam _db;
}


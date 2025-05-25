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
    public async Task<ActionResult<Models.Type>> Get(int id)
    {
        var type = await _db.Types.FindAsync(id);
        if (type != null)
            return Ok(type);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Type>>> Get()
    {
        return Ok(await _db.Set<Models.Type>().ToListAsync());
    }

    [HttpPost]
    public async Task<ActionResult<Models.Person>> Post(
        Models.Type type)
    {
        _db.Types.Add(type);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = type.Id }, type
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Models.Type type)
    {
        if (id != type.Id)
            return BadRequest();

        _db.Entry(type).State = EntityState.Modified;

        try {
            await _db.SaveChangesAsync();
        } catch (DbUpdateConcurrencyException) {
            if (!await TypeExists(id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var type = await _db.Types.FindAsync(id);

        if (type != null) {
            _db.Types.Remove(type);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    private async Task<bool> TypeExists(int id)
        => await _db.Types.AnyAsync(e => e.Id == id);

    private ToLam _db;
}


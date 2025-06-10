using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PoliceController : ControllerBase {
    public PoliceController(ToLam db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<Models.Police>> Get()
        => Ok(await IncludePolices().ToListAsync());

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Police>> Get(string id)
    {
        var police = await IncludePolices()
            .FirstOrDefaultAsync(p => p.Id == id);
        if (police != null)
            return Ok(police);
        return NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<Models.Police>> Post(
        Models.Police police)
    {
        _db.Polices.Add(police);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = police.Id }, police
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(
        string id,
        Models.Police police)
    {
        if (id != police.Id)
        {
            return BadRequest();
        }

        _db.Entry(police).State = EntityState.Modified;

        try {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException) {
            if (!await PoliceExists(id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var police = await _db.Polices.FindAsync(id);

        if (police != null) {
            _db.Polices.Remove(police);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    private IQueryable<Models.Police> IncludePolices()
        => _db.Polices.Include(p => p.Person);

    private async Task<bool> PoliceExists(string id)
    {
        return await _db.Polices.AnyAsync(e => e.Id == id);
    }

    private ToLam _db;
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ViolationController : ControllerBase {
    public ViolationController(ToLam db)
    {
        _db = db;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Violation>> Get(int id)
    {
        var violation = await _db.Violations.FindAsync(id);
        if (violation != null)
            return Ok(violation);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Violation>>> Get()
    {
        return Ok(await _db.Set<Models.Violation>().ToListAsync());
    }

    [HttpPost]
    public async Task<ActionResult<Models.Violation>> Post(
        Models.Violation violation)
    {
        _db.Violations.Add(violation);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = violation.Id }, violation
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, Models.Violation violation)
    {
        if (id != violation.Id)
        {
            return BadRequest();
        }

        _db.Entry(violation).State = EntityState.Modified;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ViolationExists(id))
            {
                return NotFound();
            }
            else
            {
                throw;
            }
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var violation = await _db.Violations.FindAsync(id);

        if (violation != null) {
            _db.Violations.Remove(violation);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    [HttpGet("fine/{violation}/{vehicle}")]
    public async Task<ActionResult<int>> GetFine(
        int violation,
        int vehicle)
    {
        var vio = await _db.Violations.FirstAsync(v => v.Id == violation);
        if (vio == null)
            return NotFound();

        var veh = await _db.Types.FirstAsync(t => t.Id == vehicle);
        if (veh == null)
            return NotFound();

        int fine = vio.MucPhat;
        return Ok(fine * veh.Id);
    }

    [HttpGet("search/{term}")]
    public async Task<ActionResult<IEnumerable<Models.Violation>>> Search(
        string term)
    {
        if (string.IsNullOrWhiteSpace(term))
            return await Get();

        return Ok(await _db.Violations
            .Where(v => v.MoTa.Contains(term) || v.Id.ToString().Contains(term))
            .ToListAsync());
    }

    private async Task<bool> ViolationExists(int id)
    {
        return await _db.Violations.AnyAsync(e => e.Id == id);
    }

    private ToLam _db;
}

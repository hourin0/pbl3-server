using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ReportController : ControllerBase {
    public ReportController(ToLam db)
    {
        _db = db;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Report>> Get(int id)
    {
        var report = await _db.Reports
            .Include(r => r.Person)
            .Include(r => r.Police)
            .Include(r => r.Vehicle)
            .FirstOrDefaultAsync(r => r.Id == id);

        if (report != null)
            return Ok(report);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Report>>> Get()
    {
        return Ok(await _db.Reports
            .Include(r => r.Person)
            .Include(r => r.Police)
            .Include(r => r.Vehicle)
            .ToListAsync());
    }

    [HttpPost]
    public async Task<ActionResult<Models.Report>> Post(
        Models.Report report)
    {
        _db.Reports.Add(report);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = report.Id }, report
        );
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(
        int id,
        Models.Report report)
    {
        if (id != report.Id)
        {
            return BadRequest();
        }

        _db.Entry(report).State = EntityState.Modified;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ReportExists(id))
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
        var report = await _db.Reports.FindAsync(id);

        if (report != null) {
            _db.Reports.Remove(report);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    private async Task<bool> ReportExists(int id)
    {
        return await _db.Reports.AnyAsync(e => e.Id == id);
    }

    private ToLam _db;
}

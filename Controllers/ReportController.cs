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
        var type = await _db.Reports.FindAsync(id);
        if (type != null)
            return Ok(type);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Report>>> Get()
    {
        return Ok(await _db.Set<Models.Report>().ToListAsync());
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

    private ToLam _db;
}


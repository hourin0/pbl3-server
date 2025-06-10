using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class MiyakoController : ControllerBase {
    public MiyakoController(
        ToLam db,
        Services.FineCalculatorService fine)
    {
        _db = db;
        _fine = fine;
    }

    [HttpGet("purge")]
    public async Task<int> PurgeReports()
    {
        var orphaned = await _db.Reports
            .Where(r =>
                !_db.ReportInfos.Any(ri =>
                    ri.ReportId == r.Id))
            .ToListAsync();

        int count = orphaned.Count();
        if (count > 0) {
            _db.Reports.RemoveRange(orphaned);
            await _db.SaveChangesAsync();
        }
        return count;
    }

    [HttpGet("recalc")]
    public async Task<int> RecalcFine()
    {
        int count = 0;

        // Recalulate fine amount for all reports here.

        return count;
    }

    private ToLam _db;
    private Services.FineCalculatorService _fine;
}


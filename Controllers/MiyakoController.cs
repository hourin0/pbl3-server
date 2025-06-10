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
        var reports = await _db.Reports
            .Include(r => r.Vehicle)
            .ToListAsync();

        int count = reports.Count();

        foreach (var report in reports) {
            var infos = await _db.ReportInfos
                .Where(r => r.ReportId == report.Id)
                .Include(r => r.Violation)
                .ToListAsync();
            if (infos == null || !infos.Any())
                continue;

            var total = 0;
            foreach (var info in infos)
                total += await _fine.GetFineForViolation(
                    info.ViolationId,
                    report.Vehicle!.TypeId
                );
            report.TongPhat = total;
        }

        if (count > 0)
            await _db.SaveChangesAsync();

        return count;
    }

    private ToLam _db;
    private Services.FineCalculatorService _fine;
}


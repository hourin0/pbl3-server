using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase
{
    public StatisticsController(ToLam db)
    {
        _db = db;
    }

    public class StatisticSummary
    {
        public int TotalReports { get; set; }
        public int OpenReports { get; set; }
        public int ClosedReports { get; set; }
        public int TotalFineAmount { get; set; }
        public int TotalViolations { get; set; }
    }

    [HttpGet("summary")]
    public async Task<ActionResult<StatisticSummary>> GetSummary()
    {
        var totalReports = await _db.Reports.CountAsync();

        var openReports = await _db.Reports.CountAsync(
            r => r.TrangThai == Models.Report.Status.Open
        );

        var closedReports = await _db.Reports.CountAsync(
            r => r.TrangThai == Models.Report.Status.Closed
        );

        var totalFineAmount = await _db.Reports.SumAsync(r => r.TongPhat);
        var totalViolations = await _db.ReportInfos.CountAsync();

        return new StatisticSummary
        {
            TotalReports = totalReports,
            OpenReports = openReports,
            ClosedReports = closedReports,
            TotalFineAmount = totalFineAmount,
            TotalViolations = totalViolations
        };
    }

    public class DateRangeQuery
    {
        required public DateOnly StartDate { get; set; }
        required public DateOnly EndDate { get; set; }
    }

    [HttpPost("date-range")]
    public async Task<ActionResult<StatisticSummary>>
        GetByDateRange(DateRangeQuery query)
    {
        var reports = await _db.Reports
            .Where(r =>
                r.NgayLap >= query.StartDate &&
                r.NgayLap <= query.EndDate)
            .ToListAsync();

        var reportIds = reports.Select(r => r.Id).ToList();
        var violations = await _db.ReportInfos
            .Where(ri => reportIds.Contains(ri.ReportId))
            .CountAsync();

        return new StatisticSummary
        {
            TotalReports = reports.Count,
            OpenReports = reports.Count(
                r => r.TrangThai == Models.Report.Status.Open),
            ClosedReports = reports.Count(
                r => r.TrangThai == Models.Report.Status.Closed),
            TotalFineAmount = reports.Sum(r => r.TongPhat),
            TotalViolations = violations
        };
    }

    [HttpGet("top-violations")]
    public async Task<ActionResult<IEnumerable<object>>>
        GetTopViolations()
    {
        var topViolations = await _db.ReportInfos
            .GroupBy(ri => ri.ViolationId)
            .Select(g => new
            {
                ViolationId = g.Key,
                Count = g.Count()
            })
            .OrderByDescending(x => x.Count)
            .Take(10)
            .ToListAsync();

        var result = new List<object>();
        foreach (var item in topViolations) {
            var violation = await _db.Violations
                .FindAsync(item.ViolationId);
            if (violation != null) {
                result.Add(new {
                    Id = violation.Id,
                    MoTa = violation.MoTa,
                    MucPhat = violation.MucPhat,
                    DiemTru = violation.DiemTru,
                    Count = item.Count
                });
            }
        }

        return Ok(result);
    }

    private ToLam _db;
}


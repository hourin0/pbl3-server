using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using pbl3.Dto;

namespace pbl3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StatisticsController : ControllerBase {
    public StatisticsController(ToLam db)
    {
        _db = db;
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

    [HttpPost("reports-by-filters")]
    public async Task<ActionResult<IEnumerable<Models.Report>>>
        GetReportsByFilters(ReportFilterQuery query)
    {
        var reportsQuery = _db.Reports
            .Include(r => r.Person)
            .Include(r => r.Police)
                .ThenInclude(p => p.Person)
            .Include(r => r.Vehicle)
            .AsQueryable();

        // Lọc theo ngày tháng
        if (query.StartDate.HasValue)
        {
            reportsQuery = reportsQuery.Where(r =>
                r.NgayLap >= query.StartDate
            );
        }

        if (query.EndDate.HasValue)
        {
            reportsQuery = reportsQuery.Where(r =>
                r.NgayLap <= query.EndDate
            );
        }

        // Lọc theo trạng thái thanh toán
        if (query.PaymentStatus.HasValue)
        {
            reportsQuery = reportsQuery.Where(r =>
                r.TrangThai == query.PaymentStatus
            );
        }

        var reports = await reportsQuery
            .OrderByDescending(r => r.NgayLap)
            .ToListAsync();

        return Ok(reports);
    }

    [HttpPost("statistics-by-filters")]
    public async Task<ActionResult<FilteredStatistics>>
        GetStatisticsByFilters(ReportFilterQuery query)
    {
        var reportsQuery = _db.Reports.AsQueryable();

        // Lọc theo ngày tháng
        if (query.StartDate.HasValue)
        {
            reportsQuery = reportsQuery.Where(r =>
                r.NgayLap >= query.StartDate
            );
        }

        if (query.EndDate.HasValue)
        {
            reportsQuery = reportsQuery.Where(r =>
                r.NgayLap <= query.EndDate
            );
        }

        // Lọc theo trạng thái thanh toán
        if (query.PaymentStatus.HasValue)
        {
            reportsQuery = reportsQuery.Where(r =>
                r.TrangThai == query.PaymentStatus.Value
            );
        }

        var reports = await reportsQuery.ToListAsync();
        var reportIds = reports.Select(r => r.Id).ToList();

        var violations = await _db.ReportInfos
            .Where(ri => reportIds.Contains(ri.ReportId))
            .CountAsync();

        return Ok(new FilteredStatistics
        {
            TotalReports = reports.Count,
            PaidReports = reports.Count(r =>
                r.TrangThai == Models.Report.Status.Closed
            ),
            UnpaidReports = reports.Count(r =>
                r.TrangThai == Models.Report.Status.Open
            ),
            TotalFineAmount = reports.Sum(r => r.TongPhat),
            TotalViolations = violations,
            StartDate = query.StartDate,
            EndDate = query.EndDate,
            PaymentStatus = query.PaymentStatus
        });
    }

    [HttpGet("test-data")]
    public async Task<ActionResult> GetTestData()
    {
        var reportsCount = await _db.Reports.CountAsync();
        var peopleCount = await _db.People.CountAsync();
        var policeCount = await _db.Polices.CountAsync();
        var vehiclesCount = await _db.Vehicles.CountAsync();

        return Ok(new {
            ReportsCount = reportsCount,
            PeopleCount = peopleCount,
            PoliceCount = policeCount,
            VehiclesCount = vehiclesCount
        });
    }

    private ToLam _db;
}


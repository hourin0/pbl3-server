using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pbl3.Dto;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ReportInfoController : ControllerBase {
    public ReportInfoController(ToLam db)
    {
        _db = db;
    }    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.ReportInfo>>> Get()
    {
        var reportInfos = await IncludeReportInfos().ToListAsync();
        return Ok(reportInfos);
    }

    [HttpGet("{reportId}/{violationId}")]
    public async Task<ActionResult<Models.ReportInfo>> Get(
        int reportId,
        int violationId)
    {
        var reportInfo = await IncludeReportInfos()
            .FirstOrDefaultAsync(p =>
                p.ReportId == reportId &&
                p.ViolationId == violationId);
        if (reportInfo != null)
            return Ok(reportInfo);
        return NotFound();
    }

    [HttpGet("report/{reportId}")]
    public async Task<ActionResult<IEnumerable<Models.ReportInfo>>>
        GetByReport(int reportId)
    {
        var reportInfos = await IncludeReportInfos()
            .Where(ri => ri.ReportId == reportId)
            .ToListAsync();

        if (reportInfos.Any())
            return Ok(reportInfos);

        return NotFound();
    }

    [HttpGet("violation/{violationId}")]
    public async Task<ActionResult<IEnumerable<Models.ReportInfo>>>
        GetByViolation(int violationId)
    {        var reportInfos = await IncludeReportInfos()
            .Where(ri => ri.ViolationId == violationId)
            .ToListAsync();

        if (reportInfos.Any())
            return Ok(reportInfos);

        return NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<Models.ReportInfo>> Post(ReportInfoCreateDto dto)
    {
        var reportInfo = new Models.ReportInfo {
            ReportId = dto.ReportId,
            ViolationId = dto.ViolationId
        };

        _db.ReportInfos.Add(reportInfo);

        try {
            await _db.SaveChangesAsync();
        } catch (DbUpdateException) {
            var exists = await ReportInfoExists(
                reportInfo.ReportId,
                reportInfo.ViolationId);
            if (exists)
                return Conflict();
            else
                throw;
        }

        return CreatedAtAction(
            nameof(Get),
            new {
                reportId = reportInfo.ReportId,
                violationId = reportInfo.ViolationId
            },
            reportInfo
        );
    }

    [HttpDelete("{reportId}/{violationId}")]
    public async Task<IActionResult> Delete(
        int reportId,
        int violationId)
    {
        var reportInfo = await _db.ReportInfos
            .FindAsync(reportId, violationId);

        if (reportInfo != null) {
            _db.ReportInfos.Remove(reportInfo);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    private IQueryable<Models.ReportInfo> IncludeReportInfos()
        => _db.ReportInfos
            .Include(r => r.Violation)
            .Include(r => r.Report)
                .ThenInclude(r => r.Person)
            .Include(r => r.Report)
                .ThenInclude(r => r.Vehicle)
            .Include(r => r.Report)
                .ThenInclude(r => r.Police);

    private async Task<bool> ReportInfoExists(
        int reportId,
        int violationId)
    {
        return await _db.ReportInfos.AnyAsync(ri =>
            ri.ReportId == reportId && ri.ViolationId == violationId);
    }

    private ToLam _db;
}

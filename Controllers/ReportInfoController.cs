using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ReportInfoController : ControllerBase {
    public ReportInfoController(ToLam db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Dto.ReportDto>>>
        Get()
        => Ok(await ToReportDto(IncludeReportInfos()));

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
    public async Task<ActionResult<IEnumerable<Dto.ReportDto>>>
        GetByReport(int reportId)
    {
        var reportInfos = IncludeReportInfos()
            .Where(ri => ri.ReportId == reportId);

        var result = await ToReportDto(reportInfos);

        if (result != null)
            return Ok(result);

        return NotFound();
    }

    [HttpGet("violation/{violationId}")]
    public async Task<ActionResult<IEnumerable<Dto.ReportDto>>>
        GetByViolation(int violationId)
    {
        var reportInfos = IncludeReportInfos()
            .Where(ri => ri.ViolationId == violationId);

        var result = await ToReportDto(reportInfos);

        if (result != null)
            return Ok(result);

        return NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<Models.ReportInfo>> Post(
        Models.ReportInfo reportInfo)
    {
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

    private async Task<Dto.ReportDto?> ToReportDto(
        IQueryable<Models.ReportInfo> inf)
    {
        if (inf.Count() == 0)
            return null;

        var first = (await inf.FirstAsync()).Report;

        if (first == null)
            throw new ArgumentNullException();

        Models.Person person = first.Person!;
        Models.Vehicle vehicle = first.Vehicle!;
        Models.Police police = first.Police!;

        // Cleaning unused and duplicated info.
        foreach (var rinf in inf) {
            if (rinf.Report == null)
                throw new ArgumentNullException();

            rinf.Report.Police = null;
            rinf.Report.Person = null;
            rinf.Report.Vehicle = null;
            rinf.Violation.ReportInfos = null;
        }

        return new Dto.ReportDto {
            Infos = await inf.ToListAsync(),
            Person = person,
            Police = police,
            Vehicle = vehicle,
            TongPhat = first.TongPhat,
        };
    }

    private async Task<bool> ReportInfoExists(
        int reportId,
        int violationId)
    {
        return await _db.ReportInfos.AnyAsync(ri =>
            ri.ReportId == reportId && ri.ViolationId == violationId);
    }

    private ToLam _db;
}

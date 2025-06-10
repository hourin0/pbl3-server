using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ReportController : ControllerBase {
    public ReportController(
        ToLam db,
        Services.FineCalculatorService fine)
    {
        _db = db;
        _fine = fine;
    }    [HttpPost]
    public async Task<ActionResult<Models.Report>> Post(
        Models.Report report)
    {
        try
        {
            // Log incoming data for debugging
            Console.WriteLine($"Creating report: PersonId={report.PersonId}, PoliceId={report.PoliceId}, VehicleId={report.VehicleId}, DiaDiem='{report.DiaDiem}', NgayLap={report.NgayLap}");

            _db.Reports.Add(report);
            await _db.SaveChangesAsync();

            return CreatedAtAction(
                nameof(Get),
                new { id = report.Id }, report
            );
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error creating report: {ex.Message}");
            return BadRequest(new { Error = ex.Message });
        }
    }

    [HttpGet("pleasecalculate/{id}")]
    public async Task<int> CalculateFine(int id)
    {
        var report = await _db.Reports
            .Include(r => r.Vehicle)
            .FirstAsync(r => r.Id == id);
        if (report == null)
            return 0;

        if (report.TongPhat > 0)
            return report.TongPhat;

        var infos = await _db.ReportInfos
            .Where(r => r.ReportId == id)
            .Include(r => r.Violation)
            .ToListAsync();
        if (infos == null || !infos.Any())
            return 0;

        var total = 0;
        foreach (var info in infos) {
            total += await _fine.GetFineForViolation(
                info.ViolationId,
                report.Vehicle!.TypeId
            );
        }

        report.TongPhat = total;
        await _db.SaveChangesAsync();

        return total;
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(
        int id,
        Models.Report report)
    {
        if (id != report.Id)
            return BadRequest();

        if (report.TrangThai == Models.Report.Status.Closed)
            if (report.NgayNopPhat == null)
                report.NgayNopPhat = DateTime.Now;
        _db.Entry(report).State = EntityState.Modified;

        try {
            await _db.SaveChangesAsync();
            await CalculateFine(id);
        }
        catch (DbUpdateConcurrencyException) {
            if (!await ReportExists(id))
                return NotFound();
            else
                throw;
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

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Report>> Get(int id)
    {
        var report = await IncludeReports()
            .FirstOrDefaultAsync(r => r.Id == id);

        if (report != null)
            return Ok(report);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Report>>> Get()
        => Ok(await IncludeReports().ToListAsync());

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<Models.Report>>>
        GetByStatus(Models.Report.Status status)
    {
        return Ok(await IncludeReports()
            .Where(r => r.TrangThai == status)
            .ToListAsync());
    }

    [HttpGet("person/{personId}")]
    public async Task<ActionResult<IEnumerable<Models.Report>>>
        GetByPerson(string personId)
    {
        return Ok(await IncludeReports()
            .Where(r => r.PersonId == personId)
            .ToListAsync());
    }

    [HttpGet("police/{policeId}")]
    public async Task<ActionResult<IEnumerable<Models.Report>>>
        GetByPolice(string policeId)
    {
        return Ok(await IncludeReports()
            .Where(r => r.PoliceId == policeId)
            .ToListAsync());
    }

    public class PaymentRequest
    {
        required public int ReportId { get; set; }
    }

    [HttpPost("pay")]
    public async Task<IActionResult> PayFine(PaymentRequest request)
    {
        var report = await _db.Reports.FindAsync(request.ReportId);

        if (report == null)
            return NotFound();

        if (report.TrangThai == Models.Report.Status.Closed)
            return BadRequest(new { Message = "Report is already paid" });

        report.TrangThai = Models.Report.Status.Closed;
        report.NgayNopPhat = DateTime.Now;
        await _db.SaveChangesAsync();

        return Ok(new { Message = "Payment successful", Report = report });
    }

    private IQueryable<Models.Report> IncludeReports()
        => _db.Reports
            .Include(r => r.Person)
            .Include(r => r.Police)
            .Include(r => r.Vehicle);

    private async Task<bool> ReportExists(int id)
    {
        return await _db.Reports.AnyAsync(e => e.Id == id);
    }

    private ToLam _db;
    private Services.FineCalculatorService _fine;
}

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pbl3.Dto;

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
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Report>>> Get()
    {
        var reports = await _db.Reports
            .Include(r => r.Person)
            .Include(r => r.Police)
                .ThenInclude(p => p.Person)
            .Include(r => r.Vehicle)
            .Include(r => r.ReportInfos)
            .ToListAsync();
            
        return Ok(reports);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Report>> Get(int id)
    {
        var report = await _db.Reports
            .Include(r => r.Person)
            .Include(r => r.Police)
                .ThenInclude(p => p.Person)
            .Include(r => r.Vehicle)
                .ThenInclude(v => v.Brand)
            .Include(r => r.Vehicle)
                .ThenInclude(v => v.Type)
            .Include(r => r.ReportInfos)
                .ThenInclude(ri => ri.Violation)
            .FirstOrDefaultAsync(r => r.Id == id);
            
        if (report == null)
            return NotFound();
            
        return Ok(report);
    }    [HttpPost]
    public async Task<ActionResult<Models.Report>> Post(ReportCreateDto dto)
    {
        try
        {
            var report = new Models.Report {
                PersonId = dto.PersonId,
                PoliceId = dto.PoliceId,
                VehicleId = dto.VehicleId,
                NgayLap = dto.NgayLap,
                DiaDiem = dto.DiaDiem,
                TrangThai = dto.TrangThai,
                TongPhat = dto.TongPhat
            };

            Console.WriteLine($"Creating report: PersonId={report.PersonId}, PoliceId={report.PoliceId}, VehicleId={report.VehicleId}, DiaDiem='{report.DiaDiem}', NgayLap={report.NgayLap}");
            
            _db.Reports.Add(report);
            await _db.SaveChangesAsync();

            return CreatedAtAction(
                nameof(Get),
                new { id = report.Id }, 
                report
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
    }    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, ReportUpdateDto dto)
    {
        var report = await _db.Reports.FindAsync(id);
        if (report == null)
            return NotFound();

        report.NgayLap = dto.NgayLap;
        report.DiaDiem = dto.DiaDiem;
        report.TrangThai = dto.TrangThai;
        report.TongPhat = dto.TongPhat;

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
        }        return NotFound();
    }    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<Models.Report>>>
        GetByStatus(Models.Report.Status status)
    {
        var reports = await IncludeReports()
            .Where(r => r.TrangThai == status)
            .ToListAsync();
        return Ok(reports);
    }

    [HttpGet("person/{personId}")]
    public async Task<ActionResult<IEnumerable<Models.Report>>>
        GetByPerson(string personId)
    {
        var reports = await IncludeReports()
            .Where(r => r.PersonId == personId)
            .ToListAsync();
        return Ok(reports);
    }

    [HttpGet("police/{policeId}")]
    public async Task<ActionResult<IEnumerable<Models.Report>>>
        GetByPolice(string policeId)
    {
        var reports = await IncludeReports()
            .Where(r => r.PoliceId == policeId)
            .ToListAsync();
        return Ok(reports);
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

using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pbl3.Dto;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class ViolationController : ControllerBase {
    public ViolationController(ToLam db, Services.FineCalculatorService fine)
    {
        _db = db;
        _fine = fine;
    }    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Violation>> Get(int id)
    {
        var violation = await _db.Violations
            .Include(v => v.ReportInfos)
                .ThenInclude(ri => ri.Report)
                    .ThenInclude(r => r.Person)
            .Include(v => v.ReportInfos)
                .ThenInclude(ri => ri.Report)
                    .ThenInclude(r => r.Police)
                        .ThenInclude(p => p.Person)
            .FirstOrDefaultAsync(v => v.Id == id);
            
        if (violation != null)
            return Ok(violation);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Violation>>> Get()
    {
        var violations = await _db.Violations.ToListAsync();
        return Ok(violations);
    }    [HttpPost]
    public async Task<ActionResult<Models.Violation>> Post(ViolationCreateDto dto)
    {
        var violation = new Models.Violation {
            MoTa = dto.MoTa,
            MucPhat = dto.MucPhat,
            DiemTru = dto.DiemTru
        };

        _db.Violations.Add(violation);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = violation.Id }, 
            violation
        );
    }[HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, ViolationUpdateDto dto)
    {
        var violation = await _db.Violations.FindAsync(id);
        if (violation == null)
            return NotFound();

        violation.MoTa = dto.MoTa;
        violation.MucPhat = dto.MucPhat;
        violation.DiemTru = dto.DiemTru;

        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException)
        {
            if (!await ViolationExists(id))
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
        var violation = await _db.Violations.FindAsync(id);

        if (violation != null) {
            _db.Violations.Remove(violation);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    [HttpGet("fine/{violation}/{vehicle}")]
    public async Task<ActionResult<int>> GetFine(
        int violation,
        int vehicle)
    {
        var res = await _fine.GetFineForViolation(
            violation,
            vehicle);
        if (res == -1)
            return NotFound();
        return res;
    }    [HttpGet("search/{term}")]
    public async Task<ActionResult<IEnumerable<Models.Violation>>> Search(
        string term)
    {
        if (string.IsNullOrWhiteSpace(term))
            return await Get();

        var violations = await _db.Violations
            .Where(v => v.MoTa.Contains(term) || v.Id.ToString().Contains(term))
            .ToListAsync();
            
        return Ok(violations);
    }

    private async Task<bool> ViolationExists(int id)
    {
        return await _db.Violations.AnyAsync(e => e.Id == id);
    }

    private ToLam _db;
    private Services.FineCalculatorService _fine;
}

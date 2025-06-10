using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pbl3.Dto;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PoliceController : ControllerBase {
    public PoliceController(ToLam db)
    {
        _db = db;
    }    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Police>>> Get()
    {
        return Ok(await IncludePolices().ToListAsync());
    }    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Police>> Get(string id)
    {
        var police = await IncludePolices()
            .Include(p => p.Reports)
                .ThenInclude(r => r.Person)
            .Include(p => p.Reports)
                .ThenInclude(r => r.Vehicle)
            .FirstOrDefaultAsync(p => p.Id == id);
            
        if (police != null)
            return Ok(police);
        return NotFound();
    }

    [HttpPost]
    public async Task<ActionResult<PoliceDto>> Post(PoliceCreateDto dto)
    {
        var police = new Models.Police {
            Id = dto.Id,
            CapBac = dto.CapBac,
            SoThe = dto.SoThe,
            DonVi = dto.DonVi,
            Pass = dto.Pass
        };

        _db.Polices.Add(police);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = police.Id }, 
            police.ToDto()
        );
    }    [HttpPut("{id}")]
    public async Task<IActionResult> Put(string id, PoliceUpdateDto dto)
    {
        var police = await _db.Polices.FindAsync(id);
        if (police == null)
            return NotFound();

        police.CapBac = dto.CapBac;
        police.SoThe = dto.SoThe;
        police.DonVi = dto.DonVi;
        if (!string.IsNullOrEmpty(dto.Pass))
            police.Pass = dto.Pass;

        try {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateConcurrencyException) {
            if (!await PoliceExists(id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var police = await _db.Polices.FindAsync(id);

        if (police != null) {
            _db.Polices.Remove(police);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    private IQueryable<Models.Police> IncludePolices()
        => _db.Polices.Include(p => p.Person);

    private async Task<bool> PoliceExists(string id)
    {
        return await _db.Polices.AnyAsync(e => e.Id == id);
    }

    private ToLam _db;
}

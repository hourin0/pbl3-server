using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using pbl3.Dto;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase {
    public PersonController(ToLam db)
    {
        _db = db;
    }    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Person>> Get(string id)
    {
        var person = await _db.People
            .Include(p => p.Vehicles)
                .ThenInclude(v => v.Brand)
            .Include(p => p.Vehicles)
                .ThenInclude(v => v.Type)
            .Include(p => p.Reports)
                .ThenInclude(r => r.Police)
                    .ThenInclude(po => po.Person)
            .FirstOrDefaultAsync(p => p.CCCD == id);
            
        if (person != null)
            return Ok(person);
        return NotFound();
    }[HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Person>>> Get()
    {
        return Ok(await _db.People.ToListAsync());
    }    [HttpPost]
    public async Task<ActionResult<Models.Person>> Post(PersonCreateDto dto)
    {
        var person = new Models.Person {
            CCCD = dto.CCCD,
            HoTen = dto.HoTen,
            DiaChi = dto.DiaChi,
            SDT = dto.SDT
        };

        _db.People.Add(person);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = person.CCCD }, 
            person
        );
    }[HttpPut("{id}")]
    public async Task<IActionResult> Put(string id, PersonUpdateDto dto)
    {
        var person = await _db.People.FindAsync(id);
        if (person == null)
            return NotFound();

        person.HoTen = dto.HoTen;
        person.DiaChi = dto.DiaChi;
        person.SDT = dto.SDT;

        try {
            await _db.SaveChangesAsync();
        } catch (DbUpdateConcurrencyException) {
            if (!await PersonExists(id))
                return NotFound();
            else
                throw;
        }

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(string id)
    {
        var person = await _db.People.FindAsync(id);

        if (person != null) {
            _db.People.Remove(person);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        return NotFound();
    }

    private async Task<bool> PersonExists(string CCCD)
    {
        return await _db.People.AnyAsync(e => e.CCCD == CCCD);
    }

    private ToLam _db;
}


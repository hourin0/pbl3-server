using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;
[ApiController]
[Route("api/[controller]")]
public class PersonController : ControllerBase {
    public PersonController(ToLam db)
    {
        _db = db;
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Models.Person>> Get(string id)
    {
        var person = await _db.People.FindAsync(id);
        if (person != null)
            return Ok(person);
        return NotFound();
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Models.Person>>> Get()
    {
        return Ok(await _db.Set<Models.Person>().ToListAsync());
    }

    [HttpPost]
    public async Task<ActionResult<Models.Person>> Post(
        Models.Person p)
    {
        _db.People.Add(p);
        await _db.SaveChangesAsync();

        return CreatedAtAction(
            nameof(Get),
            new { id = p.CCCD }, p
        );
    }    [HttpPut("{id}")]
    public async Task<IActionResult> Put(string id, Models.Person p)
    {
        // Cho phép thay đổi CCCD
        if (id != p.CCCD)
        {
            // Tìm người hiện tại theo CCCD cũ
            var existingPerson = await _db.People.FindAsync(id);
            if (existingPerson == null)
                return NotFound();
            
            // Kiểm tra xem CCCD mới đã tồn tại chưa
            if (await PersonExists(p.CCCD))
                return BadRequest("CCCD/CMND mới đã tồn tại trong hệ thống.");
                
            // Xóa bản ghi cũ
            _db.People.Remove(existingPerson);
            
            // Thêm bản ghi mới với CCCD mới
            _db.People.Add(p);
        }
        else
        {
            // CCCD không thay đổi, cập nhật bình thường
            _db.Entry(p).State = EntityState.Modified;
        }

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


using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class SearchController : ControllerBase
{
    public SearchController(ToLam db)
    {
        _db = db;
    }

    [HttpGet("person/{query}")]
    public async Task<ActionResult<IEnumerable<Models.Person>>> SearchPerson(string query)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            return BadRequest("Search query must be at least 2 characters");
            
        return await _db.People
            .Where(p => 
                p.CCCD.Contains(query) || 
                p.HoTen.Contains(query) ||
                p.SDT.Contains(query))
            .ToListAsync();
    }

    [HttpGet("vehicle/{query}")]
    public async Task<ActionResult<IEnumerable<Models.Vehicle>>> SearchVehicle(string query)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            return BadRequest("Search query must be at least 2 characters");
            
        return await _db.Vehicles
            .Include(v => v.Brand)
            .Include(v => v.Type)
            .Include(v => v.Owner)
            .Where(v => v.Id.Contains(query))
            .ToListAsync();
    }

    [HttpGet("reports/{query}")]
    public async Task<ActionResult<IEnumerable<Models.Report>>> SearchReports(string query)
    {
        if (string.IsNullOrWhiteSpace(query) || query.Length < 2)
            return BadRequest("Search query must be at least 2 characters");
            
        return await _db.Reports
            .Include(r => r.Person)
            .Include(r => r.Vehicle)
            .Include(r => r.Police)
            .Where(r => 
                r.DiaDiem.Contains(query) ||
                r.Person.HoTen.Contains(query) ||
                r.Vehicle.Id.Contains(query))
            .ToListAsync();
    }

    [HttpGet("person/details/{cccd}")]
    public async Task<ActionResult<object>> GetPersonDetails(string cccd)
    {
        if (string.IsNullOrWhiteSpace(cccd))
            return BadRequest("CCCD cannot be empty");
            
        var person = await _db.People
            .Include(p => p.Vehicles)
                .ThenInclude(v => v.Brand)
            .Include(p => p.Vehicles)
                .ThenInclude(v => v.Type)
            .FirstOrDefaultAsync(p => p.CCCD == cccd);
        
        if (person == null)
            return NotFound("Person not found");
        
        return Ok(new {
            person.CCCD,
            person.HoTen,
            person.DiaChi,
            person.SDT,
            Vehicles = person.Vehicles.Select(v => new {
                v.Id, 
                BrandName = v.Brand?.Ten, 
                TypeName = v.Type?.Ten
            }).ToList()
        });
    }

    private ToLam _db;
}

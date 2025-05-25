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

    private ToLam _db;
}

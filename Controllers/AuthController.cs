using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace pbl3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    public AuthController(ToLam db)
    {
        _db = db;
    }

    public class LoginRequest
    {
        required public string PoliceId { get; set; }
        required public string Password { get; set; }
    }

    public class LoginResponse
    {
        required public string Id { get; set; }
        required public string HoTen { get; set; }
        required public string CapBac { get; set; }
        required public string DonVi { get; set; }
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>> Login(LoginRequest request)
    {
        var police = await _db.Polices
            .Include(p => p.Person)
            .FirstOrDefaultAsync(
                p => p.Id == request.PoliceId &&
                    p.Pass == request.Password);

        if (police == null)
            return Unauthorized();

        return new LoginResponse
        {
            Id = police.Id,
            HoTen = police.Person.HoTen,
            CapBac = police.CapBac,
            DonVi = police.DonVi
        };
    }

    private ToLam _db;
}


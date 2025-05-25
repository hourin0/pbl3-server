using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

using pbl3.Dto;

namespace pbl3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase {
    public AuthController(ToLam db)
    {
        _db = db;
    }

    [HttpPost("login")]
    public async Task<ActionResult<LoginResponse>>
        Login(LoginRequest request)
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


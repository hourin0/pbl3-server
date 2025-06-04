using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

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

        // Wouldn't happen, just to disable a warning.
        if (police.Person == null)
            return Unauthorized();

        var token = GenerateJwtToken(police);
        if (token == String.Empty)
            return Unauthorized();

        return new LoginResponse
        {
            Token = token,
            Id = police.Id,
            HoTen = police.Person.HoTen,
            CapBac = police.CapBac,
            DonVi = police.DonVi,
            LoginTime = DateTime.Now,
            ExpirationTime = DateTime.Now.AddHours(8)
        };
    }

    private string GenerateJwtToken(Models.Police pol)
    {
        if (pol.Person == null)
            return String.Empty;

        var claims = new[]
        {
            new Claim(JwtRegisteredClaimNames.Sub, pol.Id),
            new Claim("id", pol.Id),
            new Claim("capbac", pol.CapBac),
            new Claim("donvi", pol.DonVi),
            new Claim(
                JwtRegisteredClaimNames.Jti,
                Guid.NewGuid()
                    .ToString()
            )
        };

        var key = new SymmetricSecurityKey(
            Encoding.UTF8.GetBytes(
                "pbl3-jwt-key-miyu-saki-miyako-moe"
            )
        );

        var creds = new SigningCredentials(
            key,
            SecurityAlgorithms.HmacSha256
        );

        var token = new JwtSecurityToken(
            issuer: "HOURIN",
            audience: "pbl3",
            claims: claims,
            expires: DateTime.Now.AddHours(8),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private ToLam _db;
}


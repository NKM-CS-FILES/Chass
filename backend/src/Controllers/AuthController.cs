using System.Security.Claims;
using LinqToDB;
using LinqToDB.Async;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private static PasswordHasher<User> Hasher = new();

    private readonly SqlService _db;
    private readonly SymmetricSecurityKey _jwtKey;

    public AuthController(SqlService db, SymmetricSecurityKey jwtKey)
    {
        _db = db;
        _jwtKey = jwtKey;
    }

    private string GenerateJwt(User user)
    {
        var token = new JsonWebTokenHandler().CreateToken(new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity([
                new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new Claim(JwtRegisteredClaimNames.UniqueName, user.Username),
            ]),
            Expires = DateTime.UtcNow.AddDays(7), // todo: refresh token, limit this
            SigningCredentials = new SigningCredentials(_jwtKey, SecurityAlgorithms.HmacSha256)
        });

        return token;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login(LoginDto dto)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == dto.Username);

        if (user == default)
            return Unauthorized();

        if (Hasher.VerifyHashedPassword(user, user.PasswordHash, dto.Password) == PasswordVerificationResult.Failed)
            return Unauthorized();

        return Ok(new LoginResultDto(GenerateJwt(user)));
    }

    [HttpPost("register")]
    [EnableRateLimiting("register")]
    public async Task<IActionResult> Register(RegisterDto dto)
    {
        var exists = await _db.Users
            .AnyAsync(u => u.Username.ToLower() == dto.Username.ToLower());

        if (exists)
            return Conflict();

        var hasher = new PasswordHasher<User>();

        var user = new User
        {
            Id = Guid.NewGuid(), // todo collision check???
            Username = dto.Username,
            PasswordHash = string.Empty
        };

        user.PasswordHash = hasher.HashPassword(user, dto.Password);

        try
        {
            var result = await _db.InsertAsync(user);

            if (result != 1)
                throw new(); // bit slower
        }
        catch
        {
            return StatusCode(500, "Unknown Error");
        }

        return Ok(new LoginResultDto(GenerateJwt(user)));
    }
}
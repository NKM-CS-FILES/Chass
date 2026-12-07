using LinqToDB;
using LinqToDB.Async;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

[ApiController]
[Route("api/user")]
public class UserController : ControllerBase
{
    private readonly SqlService _db;

    public UserController(SqlService db)
    {
        _db = db;
    }

    [HttpPost("exists")]
    public async Task<IActionResult> Exists(UserExistsDto dto)
    {
        var exists = await _db.Users
            .AnyAsync(u => u.Username.ToLower() == dto.Username.ToLower());

        return !exists ? Ok() : Conflict();
    } 
}
using System.Security.Cryptography;
using Chess;
using LinqToDB;
using LinqToDB.Async;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.Sqlite;

[ApiController]
[Route("api/game")]
public class GameController : ControllerBase
{
    private readonly SqlService _db;

    public GameController(SqlService db)
    {
        _db = db;
    }

    [HttpPost]
    public async Task<IActionResult> Create()
    {
        string code;

        do
        {
            code = RandomNumberGenerator
                .GetInt32(0, 100000000)
                .ToString("D8");
        }
        while (await _db.Games.AnyAsync(g => g.Code == code));

        var game = new GameRecord { 
            Code = code, 
            Fen = new ChessBoard().ToFen() 
        };

        await _db.InsertAsync(game);

        return Ok(new { code });
    }
}
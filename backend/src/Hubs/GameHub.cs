using System.Security.Cryptography;
using Chess;
using LinqToDB;
using LinqToDB.Async;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

public class GameHub : Hub
{
    private readonly SqlService _db;

    public GameHub(SqlService db)
    {
        _db = db;
    }

    [Authorize]
    public async Task<string> CreateGame()
    {
        var userId = Guid.Parse(Context.User!.FindFirst("sub")!.Value);
        var side = "Random";

        string code;
        
        do
        {
            code = RandomNumberGenerator.GetInt32(0, 100000000).ToString("D8");
        }
        while (await _db.Games.AnyAsync(g => g.Code == code));

        var game = new GameRecord
        {
            Code = code,
            Fen = new ChessBoard().ToFen(),
            WhiteId = side == "White" ? userId : null,
            BlackId = side == "Black" ? userId : null
        };

        await _db.InsertAsync(game);
        await Groups.AddToGroupAsync(Context.ConnectionId, game.Id.ToString());

        return code;
    }

    public async Task JoinGame(string code)
    {
        var game = await _db.Games.FirstOrDefaultAsync(g => g.Code == code);

        if (game == default)
        {
            await Clients.Caller.SendAsync("Error", "Game not found");
            return;
        }

        await Groups.AddToGroupAsync(Context.ConnectionId, game.Id.ToString());
        await Clients.Caller.SendAsync("Board", ToBoardDto(LoadChessBoard(game), game));
    }

    private static ChessBoard LoadChessBoard(GameRecord game)
    {
        if (string.IsNullOrEmpty(game.Pgn))
            return new ChessBoard();

        return ChessBoard.LoadFromPgn(game.Pgn);
    }

    private static BoardDto ToBoardDto(ChessBoard board, GameRecord game)
    {
        return new(board.ToFen(),
            game.Result is null
                ? board.Moves().Select(m => new MoveDto(m.OriginalPosition.ToString(), m.NewPosition.ToString())).ToList()
                : [],
            game.Result,
            game.Reason);
    }

    private static EndReason MapReason(EndgameType t)
    {
        switch (t)
        {
            case EndgameType.Checkmate: return EndReason.Checkmate;
            case EndgameType.Resigned: return EndReason.Resigned;
            case EndgameType.Timeout: return EndReason.Timeout;
            case EndgameType.Stalemate: return EndReason.Stalemate;
            case EndgameType.DrawDeclared: return EndReason.DrawDeclared;
            case EndgameType.InsufficientMaterial: return EndReason.InsufficientMaterial;
            case EndgameType.FiftyMoveRule: return EndReason.FiftyMoveRule;
            case EndgameType.Repetition: return EndReason.Repetition;
            default: return EndReason.Stalemate; // todo none?
        }
    }
}
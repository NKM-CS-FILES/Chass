using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

[Authorize]
public class GameHub : Hub
{
    private readonly GameManager _gameManager;
    private readonly SqlService _db;

    public GameHub(GameManager gameManager, SqlService db)
    {
        _gameManager = gameManager;
        _db = db;
    }

    public override Task OnConnectedAsync()
    {
        _gameManager.UserConnect(Context.UserIdentifier!);
        return base.OnConnectedAsync();
    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        await _gameManager.UserDisconnectAsync(Context.UserIdentifier!);
        await base.OnDisconnectedAsync(exception);
    }

    public string CreateGame()
    {
        Console.WriteLine($"auth={Context.User?.Identity?.IsAuthenticated} id={Context.UserIdentifier}");
        return _gameManager.CreatePendingGame(Context.UserIdentifier!);
    }

    public Task<bool> JoinByCode(string code)
    {
        Console.WriteLine($"auth={Context.User?.Identity?.IsAuthenticated} id={Context.UserIdentifier}");
        return _gameManager.JoinByCodeAsync(Context.UserIdentifier!, code);
    }

    public void CancelGame()
    {
        _gameManager.CancelPendingGame(Context.UserIdentifier!);
    }

    public async Task<BoardDto?> EnterGame(Guid gameId)
    {
        var userId = Context.UserIdentifier!;
        var game = _gameManager.GetGame(gameId);

        if (game == null || (userId != game.WhiteId && userId != game.BlackId))
            return null;

        await Groups.AddToGroupAsync(Context.ConnectionId, gameId.ToString());
        return game.ToBoardDto(userId);
    }

    public async Task MakeMove(Guid gameId, string from, string to)
    {
        var game = _gameManager.GetGame(gameId);
        if (game == null) return;

        var result = game.TryMove(Context.UserIdentifier!, from, to);
        if (!result.Ok) return;

        await Clients.User(game.WhiteId).SendAsync("Board", game.ToBoardDto(game.WhiteId));
        await Clients.User(game.BlackId).SendAsync("Board", game.ToBoardDto(game.BlackId));
    }
}
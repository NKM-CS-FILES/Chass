using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.AspNetCore.SignalR;

public class GameManager
{
    private readonly IHubContext<GameHub> _hub;

    private readonly ConcurrentDictionary<string, string> _pending = new();
    private readonly ConcurrentDictionary<Guid, Game> _games = new();
    private readonly ConcurrentDictionary<string, int> _connections = new();



    public GameManager(IHubContext<GameHub> hub)
    {
        _hub = hub;
    }

    public void UserConnect(string userId)
    {
        _connections.AddOrUpdate(userId, 1, (_, n) => n + 1);
    }

    public async Task UserDisconnectAsync(string userId)
    {
        var left = _connections.AddOrUpdate(userId, 0, (_, n) => Math.Max(0, n - 1));

        if (left > 0)
            return;

        foreach (var game in _games.Values)
        {
            if (!game.Abandon(userId)) 
                continue;

            await _hub.Clients.User(game.WhiteId).SendAsync("Board", game.ToBoardDto(game.WhiteId));
            await _hub.Clients.User(game.BlackId).SendAsync("Board", game.ToBoardDto(game.BlackId));
        }
    }

    public string CreatePendingGame(string creatorId)
    {
        CancelPendingGame(creatorId);

        while (true)
        {
            var code = RandomNumberGenerator.GetInt32(0, 100_000_000).ToString("D8");
            if (_pending.TryAdd(code, creatorId))
                return code;
        }
    }

    public void CancelPendingGame(string creatorId)
    {
        foreach (var entry in _pending)
        {
            if (entry.Value == creatorId)
                _pending.TryRemove(entry);
        }
    }

    public async Task<bool> JoinByCodeAsync(string userId, string code)
    {
        if (!_pending.TryGetValue(code, out var creatorId) || creatorId == userId)
            return false;

        if (!_pending.TryRemove(new KeyValuePair<string, string>(code, creatorId)))
            return false;

        var game = new Game(Guid.NewGuid(), creatorId, userId);

        _games[game.Id] = game;

        await _hub.Clients.Users(creatorId, userId).SendAsync("GameStarted", game.Id);

        return true;
    }

    public Game? GetGame(Guid id)
    {
        return _games.TryGetValue(id, out var g) ? g : null;
    }
}
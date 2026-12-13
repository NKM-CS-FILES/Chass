using System.Collections.Concurrent;
using System.Security.Cryptography;
using Microsoft.AspNetCore.SignalR;

public class GameManager
{
    private readonly IHubContext<GameHub> _hub;

    private readonly ConcurrentDictionary<string, string> _pending = new();
    private readonly ConcurrentDictionary<Guid, Game> _games = new();

    public GameManager(IHubContext<GameHub> hub)
    {
        _hub = hub;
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

    public Game? GetGame(Guid id) {
        return _games.TryGetValue(id, out var g) ? g : null;
    }
}
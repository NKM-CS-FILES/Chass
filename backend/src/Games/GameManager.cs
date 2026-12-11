using System.Collections.Concurrent;
using Microsoft.AspNetCore.SignalR;

public class GameManager
{
    private readonly IHubContext<GameHub> _hub;
    private readonly ConcurrentDictionary<Guid, Game> _games = new();
    private readonly ConcurrentDictionary<string, Guid> _usersToGame = new();

    public GameManager(IHubContext<GameHub> hub)
    {
        _hub = hub;
    }
}
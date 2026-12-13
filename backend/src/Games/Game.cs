using Chess;

public class Game
{
    private readonly ChessBoard _board;
    private readonly object _lock = new();

    private bool _abandoned;

    public Guid Id { get; }
    public string WhiteId { get; }
    public string BlackId { get; }

    public Game(Guid id, string whiteId, string blackId)
    {
        Id = id;
        WhiteId = whiteId;
        BlackId = blackId;

        _board = new ChessBoard { AutoEndgameRules = AutoEndgameRules.All };
    }

    public BoardDto ToBoardDto(string userId)
    {
        lock (_lock)
        {
            var myColor = userId == WhiteId ? PieceColor.White : PieceColor.Black;
            var legal = new Dictionary<string, List<string>>();

            if (!_board.IsEndGame && _board.Turn == myColor)
            {
                foreach (var m in _board.Moves())
                {
                    var from = m.OriginalPosition.ToString();
                    var to = m.NewPosition.ToString();

                    if (!legal.TryGetValue(from, out var list))
                        legal[from] = list = new List<string>();

                    list.Add(to);
                }
            }

            GameResultDto? result = null;

            if (_board.IsEndGame)
            {
                var endGame = _board.EndGame!;

                result = new GameResultDto(
                    _abandoned ? "Abandoned" : endGame.EndgameType.ToString(),
                    endGame.WonSide?.ToString().ToLower()
                );
            }

            return new BoardDto(
                _board.ToFen(),
                _board.Turn == PieceColor.White ? "white" : "black",
                myColor == PieceColor.White ? "white" : "black",
                legal.ToDictionary(kv => kv.Key, kv => kv.Value.ToArray()),
                result);
        }
    }

    public MoveResult TryMove(string playerId, string from, string to)
    {
        lock (_lock)
        {
            if (playerId != WhiteId && playerId != BlackId)
                return FailResult(MoveResultError.NotAPlayer);

            var moverId = _board.Turn == PieceColor.White ? WhiteId : BlackId;

            if (moverId != playerId)
                return FailResult(MoveResultError.NotYourTurn);

            if (_board.IsEndGame)
                return FailResult(MoveResultError.IllegalMove);

            try
            {
                var move = new Move(from, to);

                if (!_board.IsValidMove(move) || !_board.Move(move))
                    return FailResult(MoveResultError.IllegalMove);
            }
            catch
            {
                return FailResult(MoveResultError.IllegalMove);
            }

            return OkResult();
        }
    }

    public bool Abandon(string userId)
    {
        lock (_lock)
        {
            if (_board.IsEndGame)
                return false;

            if (userId != WhiteId && userId != BlackId)
                return false;

            _board.Resign(userId == WhiteId ? PieceColor.White : PieceColor.Black);
            _abandoned = true;

            return true;
        }
    }

    private MoveResult OkResult() => new MoveResult(true);

    private MoveResult FailResult(MoveResultError error) => new MoveResult(false, error);
}
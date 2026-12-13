using Chess;

public class Game
{
    private readonly ChessBoard _board;
    private readonly object _lock = new();

    private int _whiteMs;
    private int _blackMs;
    private int _ply;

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

            return new BoardDto(
                _board.ToFen(),
                _board.Turn == PieceColor.White ? "white" : "black",
                myColor == PieceColor.White ? "white" : "black",
                legal.ToDictionary(kv => kv.Key, kv => kv.Value.ToArray()));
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

            ++_ply;

            // if (_board.IsEndGame)

            return OkResult();
        }
    }

    private MoveResult OkResult() => new MoveResult(true);

    private MoveResult FailResult(MoveResultError error) => new MoveResult(false, error);
}
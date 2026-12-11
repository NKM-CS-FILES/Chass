using Chess;

public class Game
{
    private readonly ChessBoard _board;
    private readonly object _lock;

    private int _whiteMs;
    private int _blackMs;
    private int _ply;

    private string _whiteId;
    private string _blackId;

    public Guid Id { get; }

    public Game(Guid id, string whiteId, string blackId)
    {
        Id = id;

        _whiteId = whiteId;
        _blackId = blackId;

        _board = new ChessBoard { AutoEndgameRules = AutoEndgameRules.All };
        _ply = 0;
        _lock = new();
    }

    public MoveResult TryMove(string playerId, string from, string to)
    {
        if (playerId != _whiteId && playerId != _blackId)
            return FailResult(MoveResultError.NotAPlayer);

        var mover = _board.Turn;
        var moverId = (mover == PieceColor.White) ? _whiteId : _blackId;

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

    private MoveResult OkResult()
    {
        return new MoveResult(true);
    }

    private MoveResult FailResult(MoveResultError error)
    {
        return new MoveResult(false, error);
    }
}
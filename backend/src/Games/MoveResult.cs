public enum MoveResultError
{
    None,
    GameOver,
    NotAPlayer,
    NotYourTurn,
    IllegalMove,
    OutOfTime
}

public record MoveResult(
    bool Ok,
    MoveResultError Error = MoveResultError.None
);
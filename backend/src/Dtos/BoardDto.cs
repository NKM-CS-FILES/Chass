public record BoardDto(
    string Fen,
    List<MoveDto> Moves,
    EndResult? Result,
    EndReason? Reason
);
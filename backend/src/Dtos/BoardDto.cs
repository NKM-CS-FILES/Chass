public record BoardDto(
    string Fen, 
    string Turn, 
    string YourColor,
    Dictionary<string, string[]> Moves,
    GameResultDto? GameResult
);
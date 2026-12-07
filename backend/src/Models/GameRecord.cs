
using LinqToDB.Mapping;

[Table("games")]
public class GameRecord
{
    [Column("id"), PrimaryKey]
    public Guid Id { get; set; } = Guid.NewGuid();

    [Column("white_id")]
    public Guid? WhiteId { get; set; } = null;

    [Column("black_id")]
    public Guid? BlackId { get; set; } = null;

    [Column("code")]
    public string? Code { get; set; } = null;

    [Column("pgn")] 
    public string Pgn { get; set; } = string.Empty;

    [Column("fen")]
    public string Fen { get; set; } = string.Empty;

    [Column("result")]
    public EndResult? Result { get; set; } = null;

    [Column("reason")]
    public EndReason? Reason { get; set; } = null;
}
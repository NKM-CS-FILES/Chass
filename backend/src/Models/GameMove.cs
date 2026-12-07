using LinqToDB.Mapping;

[Table("moves")]
public class GameMove
{
    [PrimaryKey, Identity]
    public int Id { get; set; }

    [Column("game_id")]
    public Guid GameId { get; set; } = Guid.Empty;

    [Column("ply")]
    public int Ply { get; set; } = 0;

    [Column("algebra")]
    public string Algebra { get; set;} = string.Empty;
}
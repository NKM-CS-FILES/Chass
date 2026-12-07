using LinqToDB.Mapping;

[Table("users")]
public class User
{
    [Column("id"), PrimaryKey]
    public Guid Id;

    [Column("username")]
    public string Username = string.Empty;

    [Column("password_hash")]
    public string PasswordHash = string.Empty;
}
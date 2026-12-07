using LinqToDB;
using LinqToDB.Data;

public class SqlService : DataConnection
{
    private static DataOptions GetDataOptions()
    {
        return new DataOptions()
            .UseSQLite("Data Source=chass.sqlite");
    }
    static SqlService()
    {
        using var db = new SqlService();

        db.CreateTable<GameRecord>(tableOptions: TableOptions.CreateIfNotExists);
        db.CreateTable<GameMove>(tableOptions: TableOptions.CreateIfNotExists);
        db.CreateTable<User>(tableOptions: TableOptions.CreateIfNotExists);

        db.Execute("create unique index if not exists idx_games_code on games(code)");
        db.Execute("create unique index if not exists idx_moves_game_ply on moves(game_id, ply)");
        db.Execute("create unique index if not exists idx_users_username on users(username collate nocase)");
    }

    //
    //

    public SqlService() : base(GetDataOptions()) { }

    public ITable<GameRecord> Games => this.GetTable<GameRecord>();
    public ITable<GameMove>   Moves => this.GetTable<GameMove>();
    public ITable<User>       Users => this.GetTable<User>();
}
using LinqToDB;
using LinqToDB.Data;

public class SqlService : DataConnection
{
    private static DataOptions GetDataOptions()
    {
        return new DataOptions()
            .UseSQLite("Data Source=chass.sqlite");
    }

    public SqlService() : base(GetDataOptions()) { }

    
}
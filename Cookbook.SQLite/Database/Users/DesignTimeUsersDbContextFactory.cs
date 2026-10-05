using Microsoft.EntityFrameworkCore.Design;
using Cookbook.Util;

namespace Cookbook.SQLite.Database;

public class DesignTimeUserDbContextFactory : IDesignTimeDbContextFactory<WriteUserDbContext>
{
    public WriteUserDbContext CreateDbContext(string[] args)
    {
        string connectionString = Env.GetRequired("SQLITE_CONNECTION_STRING");

        return new WriteUserDbContext(connectionString);
    }
}

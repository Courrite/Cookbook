using Microsoft.EntityFrameworkCore.Design;
using Cookbook.Util;
using Cookbook.SQLite.Database;

namespace Cookbook.SQLite.DesignTime;

public class CookbookContextFactory : IDesignTimeDbContextFactory<CookbookWriteContext>
{
    public CookbookWriteContext CreateDbContext(string[] args)
    {
        string connectionString = Env.GetRequired("SQLITE_CONNECTION_STRING");
        return new CookbookWriteContext(connectionString);
    }
}

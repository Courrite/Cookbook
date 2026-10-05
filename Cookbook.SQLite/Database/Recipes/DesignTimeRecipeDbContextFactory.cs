using Microsoft.EntityFrameworkCore.Design;
using Cookbook.Util;

namespace Cookbook.SQLite.Database;

public class DesignTimeRecipeDbContextFactory : IDesignTimeDbContextFactory<WriteRecipeDbContext>
{
    public WriteRecipeDbContext CreateDbContext(string[] args)
    {
        string connectionString = Env.GetRequired("SQLITE_CONNECTION_STRING");

        return new WriteRecipeDbContext(connectionString);
    }
}

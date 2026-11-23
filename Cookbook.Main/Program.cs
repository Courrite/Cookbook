using Cookbook.Api;
using Cookbook.SQLite;
using Cookbook.Util;

namespace Cookbook.Main;

class Program
{
    static async Task Main(string[] args)
    {
        string connectionString = Env.GetRequired("SQLITE_CONNECTION_STRING");
        var sqliteService = new SQLiteService(connectionString);

        await Server.RunAsync(sqliteService, args);
    }
} 
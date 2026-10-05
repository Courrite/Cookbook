using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public class UserQuery(ReadUserDbContext _readCtx)
{
    ReadUserDbContext _readContext = _readCtx;

    public async Task<List<UserSearchDto>> SearchAsync(string rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput)) return [];

        var sql = @"
            SELECT rowid AS Id 
            FROM users_search 
            WHERE users_search MATCH {0}
            ORDER BY rank ASC";

        return await _readContext.SearchResults
            .FromSqlRaw(sql, rawInput)
            .ToListAsync();
    }
}
using Cookbook.SQLite.Database;
using Cookbook.SQLite.Queries.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Queries.Handlers;

public class UserQuery(CookbookReadContext _readCtx)
{
    CookbookReadContext _readContext = _readCtx;

    public async Task<List<UserSearchDto>> SearchAsync(string rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput)) return [];

        var sql = @"
            SELECT rowid AS Id 
            FROM Users_FTS 
            WHERE Users_FTS MATCH {0}
            ORDER BY rank ASC";

        return await _readContext.UserSearchResults
            .FromSqlRaw(sql, rawInput)
            .ToListAsync();
    }
}
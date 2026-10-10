using Cookbook.SQLite.Database;
using Cookbook.SQLite.Queries.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Queries.Handlers;

public class RecipeQuery(CookbookReadContext _readCtx)
{
    CookbookReadContext _readContext = _readCtx;

    public async Task<List<RecipeSearchDto>> ExecuteAsync(string rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput)) return [];

        var sql = @"
            SELECT rowid AS Id 
            FROM recipes_search 
            WHERE recipes_search MATCH {0}
            ORDER BY rank ASC";

        return await _readContext.RecipeSearchResults
            .FromSqlRaw(sql, rawInput)
            .ToListAsync();
    }
}
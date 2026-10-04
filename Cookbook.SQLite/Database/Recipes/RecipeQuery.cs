using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Database;

public class RecipeQuery(ReadRecipeDbContext _readCtx)
{
    ReadRecipeDbContext _readContext = _readCtx;

    public async Task<List<RecipeSearchDto>> SearchAsync(string rawInput)
    {
        if (string.IsNullOrWhiteSpace(rawInput)) return [];

        var sql = @"
            SELECT rowid AS Id 
            FROM recipes_search 
            WHERE recipes_search MATCH {0}
            ORDER BY rank ASC";

        return await _readContext.SearchResults
            .FromSqlRaw(sql, rawInput)
            .ToListAsync();
    }
}
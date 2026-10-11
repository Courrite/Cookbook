using Cookbook.SQLite.Database;
using Cookbook.SQLite.Queries.Dtos;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.SQLite.Queries.Handlers;

public class RecipeQuery(string connectionString)
{
    private readonly string _connectionString = connectionString;

    public async Task<List<RecipeSearchDto>> ExecuteAsync(string searchTerm)
    {
        if (string.IsNullOrWhiteSpace(searchTerm)) return [];

        using var readCtx = new CookbookReadContext(_connectionString);

        return await readCtx.RecipeSearchResults
            .FromSqlRaw(@"
                SELECT r.Id, r.Name, r.RecipeText
                FROM Recipes_FTS f
                INNER JOIN Recipes r ON r.Id = f.rowid
                WHERE f.Recipes_FTS MATCH {0}
                ORDER BY f.rank", searchTerm)
            .ToListAsync();
    }
}

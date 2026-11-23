using Cookbook.Api.Contracts;
using Cookbook.SQLite;
using Cookbook.SQLite.Models;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;

namespace Cookbook.Api.Endpoints;

public static class RecipeEndpoints
{
    public static RouteGroupBuilder MapRecipeEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/recipes");

        group.MapGet("/search", async (string q, SQLiteService db) =>
        {
            var results = await db.SearchRecipesAsync(q);
            return Results.Ok(results);
        });

        group.MapPost("/", async (CreateRecipeRequest req, SQLiteService db) =>
        {
            if (string.IsNullOrWhiteSpace(req.Name) || string.IsNullOrWhiteSpace(req.RecipeText))
                return Results.BadRequest("Name and recipe text are required.");

            var recipe = new Recipe { Name = req.Name, RecipeText = req.RecipeText };
            await db.AddRecipeAsync(recipe);
            return Results.Created($"/api/recipes/{recipe.Id}", recipe);
        });

        group.MapDelete("/{id}", async (uint id, SQLiteService db) =>
        {
            await db.RemoveRecipeAsync(id);
            return Results.NoContent();
        });

        return group;
    }
}
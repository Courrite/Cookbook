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

        group.MapGet("/{id}", async(uint id, SQLiteService db) =>
        {
            var recipe = await db.GetRecipeAsync(id);
            return recipe is not null ? Results.Ok(recipe) : Results.NotFound();
        });

        group.MapPost("/", async (CreateRecipeRequest req, SQLiteService db) =>
        {
            if (string.IsNullOrWhiteSpace(req.Name) || req.Steps is null)
                return Results.BadRequest("Name and steps are required.");

            var recipe = new Recipe { Name = req.Name };
            uint idx = 0;
            foreach (string s in req.Steps) {
                var step = new RecipeStep(s)
                {
                    Order = idx
                };
                recipe.Steps.Add(step);
                idx++;
            }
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
using Cookbook.Api.Contracts;
using Cookbook.SQLite;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Api.Endpoints;

public static class UserEndpoints
{
    public static RouteGroupBuilder MapUserEndpoints(this IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("/api/users");

        group.MapPost("/register", async (AuthRequest req, SQLiteService db) =>
        {
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return Results.BadRequest("Username and password are required.");

            try
            {
                await db.RegisterUserAsync(req.Username, req.Password);
                return Results.Created();
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("Username already exists.");
            }
        });

        group.MapPost("/login", async (AuthRequest req, SQLiteService db) =>
        {
            bool valid = await db.ValidateUserLoginAsync(req.Username, req.Password);
            return valid ? Results.Ok(new AuthResponse(true)) : Results.Unauthorized();
        });

        group.MapDelete("/{id}", async (uint id, SQLiteService db) =>
        {
            await db.DeleteUserAsync(id);
            return Results.NoContent();
        });

        group.MapPost("/{userId}/saved/{recipeId}", async (uint userId, uint recipeId, SQLiteService db) =>
        {
            try
            {
                await db.AddRecipeToSavedCardsAsync(userId, recipeId);
                return Results.Created();
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("Recipe already saved or invalid ID.");
            }
        });

        group.MapDelete("/{userId}/saved/{recipeId}", async (uint userId, uint recipeId, SQLiteService db) =>
        {
            await db.RemoveRecipeFromSavedCardsAsync(userId, recipeId);
            return Results.NoContent();
        });

        return group;
    }
}
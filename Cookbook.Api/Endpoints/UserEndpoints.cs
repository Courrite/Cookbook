using Cookbook.Api.Contracts;
using Cookbook.SQLite;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;

namespace Cookbook.Api.Endpoints;

public static class UserEndpoints
{
    private const string SessionHeader = "X-Session-Token";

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
            if (string.IsNullOrWhiteSpace(req.Username) || string.IsNullOrWhiteSpace(req.Password))
                return Results.BadRequest("Username and password are required.");

            var sesh = await db.LoginAsync(req.Username, req.Password);
            return sesh is not null
                ? Results.Ok(new { token = sesh.Key })
                : Results.Unauthorized();
        });

        group.MapPost("/logout", async ([FromHeader(Name = SessionHeader)] string? token, SQLiteService db) =>
        {
            if (string.IsNullOrWhiteSpace(token))
                return Results.Unauthorized();

            await db.LogoutAsync(token.Trim());
            return Results.NoContent();
        });

        group.MapDelete("/me", async ([FromHeader(Name = SessionHeader)] string? token, SQLiteService db) =>
        {
            var userId = await GetUserIdAsync(token, db);
            if (userId is null)
                return Results.Unauthorized();

            await db.DeleteUserAsync(userId.Value);
            return Results.NoContent();
        });

        group.MapPost("/me/saved/{recipeId}", async (uint recipeId, [FromHeader(Name = SessionHeader)] string? token, SQLiteService db) =>
        {
            var userId = await GetUserIdAsync(token, db);
            if (userId is null)
                return Results.Unauthorized();

            try
            {
                await db.AddRecipeToSavedCardsAsync(userId.Value, recipeId);
                return Results.Created();
            }
            catch (DbUpdateException)
            {
                return Results.Conflict("Recipe already saved or invalid ID.");
            }
        });

        group.MapDelete("/me/saved/{recipeId}", async (uint recipeId, [FromHeader(Name = SessionHeader)] string? token, SQLiteService db) =>
        {
            var userId = await GetUserIdAsync(token, db);
            if (userId is null)
                return Results.Unauthorized();

            await db.RemoveRecipeFromSavedCardsAsync(userId.Value, recipeId);
            return Results.NoContent();
        });

        return group;
    }

    private static async Task<uint?> GetUserIdAsync(string? token, SQLiteService db)
    {
        if (string.IsNullOrWhiteSpace(token))
            return null;

        var session = await db.GetSessionAsync(token.Trim());
        return session?.UserId;
    }
}
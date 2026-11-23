using Cookbook.Api.Endpoints;
using Cookbook.SQLite;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace Cookbook.Api;

public static class Server
{
    public static Task RunAsync(SQLiteService db, string[] args, string defaultUrl = "http://0.0.0.0:5080")
    {
        var builder = WebApplication.CreateBuilder(args);

        builder.Services.AddSingleton(db);
        builder.Services.AddCors(options =>
        {
            options.AddDefaultPolicy(policy =>
                policy.AllowAnyOrigin()
                      .AllowAnyHeader()
                      .AllowAnyMethod());
        });

        var app = builder.Build();
        app.UseCors();

        app.MapRecipeEndpoints();
        app.MapUserEndpoints();

        if (!args.Any(a => a.StartsWith("--urls", StringComparison.OrdinalIgnoreCase)))
        {
            app.Urls.Add(defaultUrl);
        }

        return app.RunAsync();
    }
}
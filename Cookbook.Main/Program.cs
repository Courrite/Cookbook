using Cookbook.SQLite;
using Cookbook.SQLite.Models;
using Cookbook.Util;

namespace Cookbook.Main;

class Program {
    public static SQLiteService SQLiteService = null!;
    static async Task<int> Main(string[] args) {
        string connectionString = Env.GetRequired("SQLITE_CONNECTION_STRING");
        SQLiteService = new SQLiteService(connectionString);

        if (args[0] == "--add")
        {
            if (args.Length < 3)
            {
                Console.WriteLine("Please provide both a recipe name and the recipe text.");
                return 1;
            }

            string name = args[1];
            string text = args[2];

            var recipe = new Recipe
            {
                Name = name,
                RecipeText = text
            };

            await SQLiteService.AddRecipeAsync(recipe);
        }
        else if (args[0] == "--register") {
            if (args.Length < 3)
            {
                Console.WriteLine("Please provide the username and the password");
                return 1;
            }

            string name = args[1];
            string pass = args[2];

            await SQLiteService.RegisterUserAsync(name, pass);
        }
        else
        {
            var recipes = await SQLiteService.SearchRecipesAsync(args[0]);
            if (recipes.Count == 0)
            {
                Console.WriteLine("No recipe found");
                return 0;
            }
            else
            {
                foreach(var r in recipes) {
                    Console.Write($"{r.Name}: {r.RecipeText}\n");
                }
            }
        }
        return 0;
    }
}
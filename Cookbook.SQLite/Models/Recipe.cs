using System.ComponentModel.DataAnnotations;

namespace Cookbook.SQLite.Models;

public class Recipe
{
    [Key]
    public uint Id { get; set; }
    public string Name { get; set; } = null!;
    public ICollection<RecipeStep> Steps { get; set; } = [];
}

public class RecipeStep(string text)
{
    [Key]
    public uint Id { get; set; }
    public uint RecipeId { get; set; }
    public string Text { get; set; } = text;
    public uint Order { get; set; } = 0;
}
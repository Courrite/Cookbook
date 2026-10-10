using System.ComponentModel.DataAnnotations;

namespace Cookbook.SQLite.Models;

public class Recipe
{
    [Key]
    public uint Id { get; set; }
    public string Name { get; set; } = null!;
    public string RecipeText { get; set; } = null!;
}
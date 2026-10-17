using System.ComponentModel.DataAnnotations;

namespace Cookbook.SQLite.Models;

public class Rating
{
    [Key]
    public uint Id { get; set; }
    public uint UserId { get; set; }
    public uint RecipeId { get; set; }
}
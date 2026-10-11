using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Cookbook.SQLite.Models;

public class User
{
    [Key]
    public uint Id { get; set; }
    public string Name = null!;
    public ICollection<UserToSavedRecipe> SavedCards = [];
}

public class UserToSavedRecipe
{
    public uint UserId { get; set; }
    public uint RecipeId { get; set; }
}
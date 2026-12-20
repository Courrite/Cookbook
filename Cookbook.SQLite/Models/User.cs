using System.ComponentModel.DataAnnotations;

namespace Cookbook.SQLite.Models;

public class User
{
    [Key]
    public uint Id { get; set; }
    public string Name { get; set; } = null!;
    public string Salt { get; set; } = null!;
    public string Hash { get; set; } = null!;
    public ICollection<UserToSavedRecipe> SavedCards { get; set; } = [];
    public ICollection<SessionToUser> Sessions { get; set; } = [];
}

public class UserToSavedRecipe
{
    public uint UserId { get; set; }
    public uint RecipeId { get; set; }
}

public class SessionToUser
{
    [Key]
    public string Key { get; set; } = null!;
    public uint UserId { get; set; }
}
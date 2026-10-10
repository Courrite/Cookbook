using System.ComponentModel.DataAnnotations;

namespace Cookbook.SQLite.Models;

public class User
{
    [Key]
    public uint Id { get; set; }
    public string Name = null!;
    public List<uint> SavedCards = [];
}
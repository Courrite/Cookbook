using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cookbook.SQLite.Models;

public class Recipe
{
    [Key]
    public uint Id { get; set; }
    public string Name { get; set; } = null!;
    public string RecipeText { get; set; } = null!;
}

public class RecipeEntityTypeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.HasIndex(r => r.Name);
        builder.Property(r => r.Name).IsRequired();
        builder.Property(r => r.RecipeText).IsRequired();
    }
}
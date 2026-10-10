using Cookbook.SQLite.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cookbook.SQLite.Configurations;

public class RecipeConfiguration : IEntityTypeConfiguration<Recipe>
{
    public void Configure(EntityTypeBuilder<Recipe> builder)
    {
        builder.ToTable("Recipes");

        builder.Property(r => r.Name).IsRequired();
        builder.Property(r => r.RecipeText).IsRequired();

        builder.HasAnnotation("Sqlite:Fts5Table", "Recipes_FTS")
               .HasAnnotation("Sqlite:Fts5Columns", new[] { "Name", "RecipeText" });
    }
}

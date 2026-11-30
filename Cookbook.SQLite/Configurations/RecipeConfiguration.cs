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
        builder.HasMany(r => r.Steps)
        .WithOne()
        .HasForeignKey(r => r.RecipeId)
        .OnDelete(DeleteBehavior.Cascade);

        builder.HasAnnotation("Sqlite:Fts5Table", "Recipes_FTS")
               .HasAnnotation("Sqlite:Fts5Columns", new[] { "Name" });
    }
}

public class RecipeStepConfiguration : IEntityTypeConfiguration<RecipeStep>
{
    public void Configure(EntityTypeBuilder<RecipeStep> builder)
    {
        builder.ToTable("RecipeSteps");

        builder.Property(r => r.Text).IsRequired();
        builder.HasIndex(r => new {r.RecipeId, r.Order}).IsUnique();
    }
}


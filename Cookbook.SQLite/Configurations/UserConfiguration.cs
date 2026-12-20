using Cookbook.SQLite.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Cookbook.SQLite.Configurations;

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.Property(u => u.Name).IsRequired();
        builder.HasIndex(u => u.Name).IsUnique();

        builder.HasAnnotation("Sqlite:Fts5Table", "Users_FTS")
               .HasAnnotation("Sqlite:Fts5Columns", new[] { "Id", "Name" });
    }
}
public class UserToSavedRecipeConfiguration : IEntityTypeConfiguration<UserToSavedRecipe>
{
    public void Configure(EntityTypeBuilder<UserToSavedRecipe> builder)
    {
        builder.ToTable("UserToSavedRecipe");

        builder.HasKey(u => new { u.UserId, u.RecipeId });
        builder.HasOne<Recipe>().WithMany().HasForeignKey(r => r.RecipeId);
        builder.HasOne<User>().WithMany(u => u.SavedCards).HasForeignKey(u => u.UserId);
    }
}
public class SessionToUserConfiguration : IEntityTypeConfiguration<SessionToUser>
{
    public void Configure(EntityTypeBuilder<SessionToUser> builder)
    {
        builder.ToTable("SessionToUser");

        builder.HasKey(u => new { u.Key, u.UserId });
        builder.HasOne<User>().WithMany(u => u.Sessions).HasForeignKey(u => u.UserId);
    }
}


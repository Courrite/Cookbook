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
        builder.Property(u => u.SavedCards).IsRequired();

        builder.HasAnnotation("Sqlite:Fts5Table", "Users_FTS")
               .HasAnnotation("Sqlite:Fts5Columns", new[] { "Name", "UsersText" });
    }
}

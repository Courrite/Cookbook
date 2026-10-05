using System.ComponentModel.DataAnnotations;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

public class User
{
    [Key]
    public uint Id { get; set; }
    public string Name = null!;
    public List<uint> SavedCards = [];
}

public class UserEntityTypeConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable("Users");

        builder.Property(u => u.Name).IsRequired();
        builder.Property(u => u.SavedCards).IsRequired();
    }
}
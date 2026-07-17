using Microsoft.EntityFrameworkCore;
using TeamChat.Api.Models;

namespace TeamChat.Api.Data;

/// <summary>
/// EF Core database context for TeamChat.
/// Entity sets are added by the corresponding feature branches.
/// </summary>
public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
            entity.HasIndex(u => u.Username).IsUnique();
        });
    }
}

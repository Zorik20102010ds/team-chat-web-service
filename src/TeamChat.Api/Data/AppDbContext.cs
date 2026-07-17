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

    public DbSet<ChatRoom> ChatRooms => Set<ChatRoom>();

    public DbSet<Message> Messages => Set<Message>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.Property(u => u.Username).IsRequired().HasMaxLength(50);
            entity.HasIndex(u => u.Username).IsUnique();
        });

        modelBuilder.Entity<ChatRoom>(entity =>
        {
            entity.Property(r => r.Name).IsRequired().HasMaxLength(80);
            entity.HasIndex(r => r.Name).IsUnique();
        });

        modelBuilder.Entity<Message>(entity =>
        {
            entity.Property(m => m.Text).IsRequired().HasMaxLength(1000);

            entity.HasOne(m => m.User)
                .WithMany()
                .HasForeignKey(m => m.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(m => m.ChatRoom)
                .WithMany()
                .HasForeignKey(m => m.ChatRoomId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(m => new { m.ChatRoomId, m.SentAt });
        });
    }
}

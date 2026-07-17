using Microsoft.EntityFrameworkCore;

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
}

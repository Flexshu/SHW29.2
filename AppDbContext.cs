using Microsoft.EntityFrameworkCore;
using UserCrudApp.Entities;

namespace UserCrudApp;

public class AppDbContext : DbContext
{
    public DbSet<User> Users => Set<User>();

    protected override void OnConfiguring(DbContextOptionsBuilder options)
    {
        options.UseNpgsql("Host=localhost;Port=5432;Database=CS_DB_29;Username=postgres");
    }
}
using CombSort.API.Models;
using Microsoft.EntityFrameworkCore;

namespace CombSort.API.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<HistoryItem> History => Set<HistoryItem>();
    public DbSet<ArrayItem> Arrays => Set<ArrayItem>();
}
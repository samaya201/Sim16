using Microsoft.EntityFrameworkCore;
using sim16.Models;

namespace sim16.Context;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions options) : base(options)
    {
    }

    public DbSet<Trainer> Trainers { get; set; }
    public DbSet<Category> Categories { get; set; }
}
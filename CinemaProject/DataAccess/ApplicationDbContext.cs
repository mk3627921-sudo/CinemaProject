using CinemaProject.Data.Configurations;
using CinemaProject.Models;
using Microsoft.EntityFrameworkCore;

namespace CinemaProject.Data;

public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
    : DbContext(options)
{

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Moive> Moives => Set<Moive>();
    public DbSet<Actor> Actors => Set<Actor>();
    public DbSet<Cinema> Cinemas => Set<Cinema>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(ApplicationDbContext).Assembly);
    }
}

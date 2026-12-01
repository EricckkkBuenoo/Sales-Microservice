using Microsoft.EntityFrameworkCore;
using Sales.Infrastructure.ReadModels;

namespace Sales.Infrastructure.Context;


public class SalesDbContext(DbContextOptions options) : DbContext(options)
{
    public DbSet<OrderReadModel> Orders { get; set; }
    public DbSet<ProjectionCheckpoint> ProjectionCheckpoints { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(SalesDbContext).Assembly);
        modelBuilder.HasDefaultSchema("Sales");

    }
}
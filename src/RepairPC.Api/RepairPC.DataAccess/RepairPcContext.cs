using Microsoft.EntityFrameworkCore;
using RepairPC.DataAccess.Configurations;
using RepairPC.Domain.Entity;

namespace RepairPC.DataAccess;

public sealed class RepairPcContext : DbContext
{
    public DbSet<Request> Requests { get; set; }
    public DbSet<Setup> Setups { get; set; }

    public RepairPcContext(DbContextOptions<RepairPcContext> options) : base(options)
    {
        ChangeTracker.LazyLoadingEnabled = false;
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.HasDefaultSchema(Constants.Schema);
        
        modelBuilder.ApplyConfiguration(new RequestConfiguration());
        modelBuilder.ApplyConfiguration(new SetupConfiguration());
    }
}
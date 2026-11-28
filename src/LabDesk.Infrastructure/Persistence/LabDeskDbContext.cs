using LabDesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using LabDesk.Application.Common.Interfaces;

namespace LabDesk.Infrastructure.Persistence;

public class LabDeskDbContext : DbContext, ILabDeskDbContext
{
    public LabDeskDbContext(DbContextOptions<LabDeskDbContext> options) : base(options) { }

    public DbSet<User> Users => Set<User>();
    public DbSet<Device> Devices => Set<Device>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);
        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<Device>().HasIndex(d => d.DeviceCode).IsUnique();
    }
}
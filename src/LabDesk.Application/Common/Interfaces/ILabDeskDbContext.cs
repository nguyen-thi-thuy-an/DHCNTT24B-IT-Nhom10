using LabDesk.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LabDesk.Application.Common.Interfaces;

public interface ILabDeskDbContext
{
    DbSet<User> Users { get; }
    DbSet<Device> Devices { get; }
    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}

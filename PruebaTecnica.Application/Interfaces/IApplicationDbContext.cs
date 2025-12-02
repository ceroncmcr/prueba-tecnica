using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Domain.Entities;

namespace PruebaTecnica.Application.Interfaces;

public interface IApplicationDbContext
{
    DbSet<Incident> Incidents { get; }
    DbSet<Category> Categories { get; }
    DbSet<IncidentAuditLog> IncidentAuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}


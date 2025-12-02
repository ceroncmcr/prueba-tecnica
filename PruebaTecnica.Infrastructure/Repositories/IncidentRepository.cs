using Microsoft.EntityFrameworkCore;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Domain.Entities;
using PruebaTecnica.Infrastructure.Data;

namespace PruebaTecnica.Infrastructure.Repositories;

public class IncidentRepository : Repository<Incident>, IIncidentRepository
{
    public IncidentRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<Incident?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Category)
            .Include(x => x.AuditLogs.OrderByDescending(a => a.CreatedAt))
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);
    }

    public async Task<IEnumerable<Incident>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Category)
            .Include(x => x.AuditLogs.OrderByDescending(a => a.CreatedAt))
            .OrderByDescending(x => x.RegistrationDate)
            .ToListAsync(cancellationToken);
    }

    public async Task<string> GenerateInternalCodeAsync(CancellationToken cancellationToken = default)
    {
        var year = DateTime.UtcNow.Year;
        var lastIncident = await _dbSet
            .Where(x => x.InternalCode.StartsWith($"INC{year}"))
            .OrderByDescending(x => x.InternalCode)
            .FirstOrDefaultAsync(cancellationToken);

        if (lastIncident == null)
        {
            return $"INC{year}0001";
        }

        var lastNumber = int.Parse(lastIncident.InternalCode.Substring(7));
        var newNumber = lastNumber + 1;
        return $"INC{year}{newNumber:D4}";
    }

    public async Task<IEnumerable<Incident>> GetByStatusAsync(string status, CancellationToken cancellationToken = default)
    {
        return await _dbSet
            .Include(x => x.Category)
            .Where(x => x.Status.ToString() == status)
            .ToListAsync(cancellationToken);
    }
}


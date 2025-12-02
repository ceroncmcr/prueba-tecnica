using PruebaTecnica.Domain.Entities;

namespace PruebaTecnica.Application.Interfaces;

public interface IIncidentRepository : IRepository<Incident>
{
    Task<Incident?> GetByIdWithDetailsAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Incident>> GetAllWithDetailsAsync(CancellationToken cancellationToken = default);
    Task<string> GenerateInternalCodeAsync(CancellationToken cancellationToken = default);
    Task<IEnumerable<Incident>> GetByStatusAsync(string status, CancellationToken cancellationToken = default);
}


using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Features.Incidents.DTOs;

public class IncidentDto
{
    public Guid Id { get; set; }
    public string InternalCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public SeverityLevel Severity { get; set; }
    public string SeverityName { get; set; } = string.Empty;
    public IncidentStatus Status { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public DateTime RegistrationDate { get; set; }
    public string? InitialLog { get; set; }
    public List<IncidentAuditLogDto> AuditLogs { get; set; } = new();
}


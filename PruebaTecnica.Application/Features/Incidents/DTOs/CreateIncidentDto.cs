using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Features.Incidents.DTOs;

public class CreateIncidentDto
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public SeverityLevel Severity { get; set; }
    public string? InitialLog { get; set; }
}


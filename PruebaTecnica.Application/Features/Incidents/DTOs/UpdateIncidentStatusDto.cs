using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Features.Incidents.DTOs;

public class UpdateIncidentStatusDto
{
    public IncidentStatus Status { get; set; }
    public string? Comment { get; set; }
    public string? UserId { get; set; }
}


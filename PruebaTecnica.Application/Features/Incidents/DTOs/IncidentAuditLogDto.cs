namespace PruebaTecnica.Application.Features.Incidents.DTOs;

public class IncidentAuditLogDto
{
    public int Id { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Action { get; set; } = string.Empty;
    public string StatusChange { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public string UserId { get; set; } = string.Empty;
}


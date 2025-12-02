namespace PruebaTecnica.Domain.Entities;

public class IncidentAuditLog
{
    public int Id { get; set; }
    public Guid IncidentId { get; set; }
    public DateTime CreatedAt { get; set; }
    public string Action { get; set; } = string.Empty;
    public string StatusChange { get; set; } = string.Empty;
    public string? Comment { get; set; }
    public string UserId { get; set; } = string.Empty;

    // Navigation property
    public Incident Incident { get; set; } = null!;
}


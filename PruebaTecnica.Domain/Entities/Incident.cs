using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Domain.Entities;

public class Incident
{
    public Guid Id { get; set; }
    public string InternalCode { get; set; } = string.Empty;
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public int CategoryId { get; set; }
    public SeverityLevel Severity { get; set; }
    public IncidentStatus Status { get; set; } = IncidentStatus.Pendiente;
    public DateTime RegistrationDate { get; set; } = DateTime.UtcNow;
    public string? InitialLog { get; set; }

    // Navigation properties
    public Category Category { get; set; } = null!;
    public ICollection<IncidentAuditLog> AuditLogs { get; set; } = new List<IncidentAuditLog>();

    // Methods for domain logic
    public void UpdateStatus(IncidentStatus newStatus, string? comment = null, string? userId = null)
    {
        if (Status == newStatus)
            return;

        var oldStatus = Status;
        Status = newStatus;

        var auditLog = new IncidentAuditLog
        {
            IncidentId = Id,
            Action = $"Estado actualizado de {oldStatus} a {newStatus}",
            StatusChange = $"{oldStatus} -> {newStatus}",
            Comment = comment,
            UserId = userId ?? "System",
            CreatedAt = DateTime.UtcNow
        };

        AuditLogs.Add(auditLog);
    }
}


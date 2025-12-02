using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using PruebaTecnica.Domain.Entities;

namespace PruebaTecnica.Infrastructure.Data.Configurations;

public class IncidentAuditLogConfiguration : IEntityTypeConfiguration<IncidentAuditLog>
{
    public void Configure(EntityTypeBuilder<IncidentAuditLog> builder)
    {
        builder.HasKey(x => x.Id);

        builder.Property(x => x.Id)
            .ValueGeneratedOnAdd();

        builder.Property(x => x.IncidentId)
            .IsRequired();

        builder.Property(x => x.CreatedAt)
            .IsRequired();

        builder.Property(x => x.Action)
            .IsRequired()
            .HasMaxLength(500);

        builder.Property(x => x.StatusChange)
            .IsRequired()
            .HasMaxLength(200);

        builder.Property(x => x.Comment)
            .HasMaxLength(1000);

        builder.Property(x => x.UserId)
            .IsRequired()
            .HasMaxLength(100);

        builder.HasOne(x => x.Incident)
            .WithMany(i => i.AuditLogs)
            .HasForeignKey(x => x.IncidentId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasIndex(x => x.IncidentId);
        builder.HasIndex(x => x.CreatedAt);
    }
}


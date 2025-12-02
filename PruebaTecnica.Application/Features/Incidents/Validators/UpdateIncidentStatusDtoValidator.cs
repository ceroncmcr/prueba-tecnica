using FluentValidation;
using PruebaTecnica.Application.Features.Incidents.DTOs;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Features.Incidents.Validators;

public class UpdateIncidentStatusDtoValidator : AbstractValidator<UpdateIncidentStatusDto>
{
    public UpdateIncidentStatusDtoValidator()
    {
        RuleFor(x => x.Status)
            .IsInEnum().WithMessage("El estado debe ser un valor válido")
            .Must(BeValidStatus).WithMessage("El estado debe ser: Pendiente, EnProceso, EnEspera, Resuelto o Cerrado");

        RuleFor(x => x.Comment)
            .MaximumLength(1000).WithMessage("El comentario no puede exceder 1000 caracteres")
            .When(x => !string.IsNullOrEmpty(x.Comment));

        RuleFor(x => x.UserId)
            .MaximumLength(100).WithMessage("El ID de usuario no puede exceder 100 caracteres")
            .When(x => !string.IsNullOrEmpty(x.UserId));
    }

    private bool BeValidStatus(IncidentStatus status)
    {
        return Enum.IsDefined(typeof(IncidentStatus), status);
    }
}


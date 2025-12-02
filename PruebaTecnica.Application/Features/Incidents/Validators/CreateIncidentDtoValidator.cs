using FluentValidation;
using PruebaTecnica.Application.Features.Incidents.DTOs;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Features.Incidents.Validators;

public class CreateIncidentDtoValidator : AbstractValidator<CreateIncidentDto>
{
    public CreateIncidentDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage("El título no puede estar vacío")
            .MaximumLength(200).WithMessage("El título no puede exceder 200 caracteres");

        RuleFor(x => x.Description)
            .NotEmpty().WithMessage("La descripción no puede estar vacía")
            .MinimumLength(10).WithMessage("La descripción debe tener mínimo 10 caracteres")
            .MaximumLength(2000).WithMessage("La descripción no puede exceder 2000 caracteres");

        RuleFor(x => x.CategoryId)
            .GreaterThan(0).WithMessage("La categoría es requerida");

        RuleFor(x => x.Severity)
            .IsInEnum().WithMessage("La severidad debe ser un valor válido")
            .Must(BeValidSeverity).WithMessage("La severidad debe ser: Baja, Media, Alta o Crítica");

        RuleFor(x => x.InitialLog)
            .MaximumLength(1000).WithMessage("La bitácora inicial no puede exceder 1000 caracteres")
            .When(x => !string.IsNullOrEmpty(x.InitialLog));
    }

    private bool BeValidSeverity(SeverityLevel severity)
    {
        return Enum.IsDefined(typeof(SeverityLevel), severity);
    }
}


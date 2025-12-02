using FluentValidation;
using PruebaTecnica.Application.Features.Incidents.Commands;

namespace PruebaTecnica.Application.Features.Incidents.Validators;

public class CreateIncidentCommandValidator : AbstractValidator<CreateIncidentCommand>
{
    public CreateIncidentCommandValidator()
    {
        RuleFor(x => x.Dto).SetValidator(new CreateIncidentDtoValidator());
    }
}

using MediatR;
using PruebaTecnica.Application.Common;
using PruebaTecnica.Application.Features.Incidents.DTOs;

namespace PruebaTecnica.Application.Features.Incidents.Commands;

public record CreateIncidentCommand(CreateIncidentDto Dto) : IRequest<Result<IncidentDto>>;


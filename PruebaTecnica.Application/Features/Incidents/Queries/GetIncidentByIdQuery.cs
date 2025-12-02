using MediatR;
using PruebaTecnica.Application.Common;
using PruebaTecnica.Application.Features.Incidents.DTOs;

namespace PruebaTecnica.Application.Features.Incidents.Queries;

public record GetIncidentByIdQuery(Guid Id) : IRequest<Result<IncidentDto>>;

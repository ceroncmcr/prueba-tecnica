using MediatR;
using PruebaTecnica.Application.Common;
using PruebaTecnica.Application.Features.Incidents.DTOs;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Features.Incidents.Commands;

public record UpdateIncidentStatusCommand(Guid Id, UpdateIncidentStatusDto Dto) : IRequest<Result<IncidentDto>>;


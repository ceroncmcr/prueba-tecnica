using AutoMapper;
using MediatR;
using PruebaTecnica.Application.Common;
using PruebaTecnica.Application.Features.Incidents.DTOs;
using PruebaTecnica.Application.Features.Incidents.Queries;
using PruebaTecnica.Application.Interfaces;

namespace PruebaTecnica.Application.Features.Incidents.Handlers;

public class GetIncidentByIdQueryHandler : IRequestHandler<GetIncidentByIdQuery, Result<IncidentDto>>
{
    private readonly IIncidentRepository _incidentRepository;
    private readonly IMapper _mapper;

    public GetIncidentByIdQueryHandler(
        IIncidentRepository incidentRepository,
        IMapper mapper)
    {
        _incidentRepository = incidentRepository;
        _mapper = mapper;
    }

    public async Task<Result<IncidentDto>> Handle(GetIncidentByIdQuery request, CancellationToken cancellationToken)
    {
        var incident = await _incidentRepository.GetByIdWithDetailsAsync(request.Id, cancellationToken);

        if (incident == null)
        {
            return Result.Failure<IncidentDto>("Incidencia no encontrada");
        }

        var mappedDto = _mapper.Map<IncidentDto>(incident);
        return Result.Success(mappedDto);
    }
}

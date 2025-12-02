using AutoMapper;
using MediatR;
using PruebaTecnica.Application.Common;
using PruebaTecnica.Application.Features.Incidents.DTOs;
using PruebaTecnica.Application.Features.Incidents.Queries;
using PruebaTecnica.Application.Interfaces;

namespace PruebaTecnica.Application.Features.Incidents.Handlers;

public class GetAllIncidentsQueryHandler : IRequestHandler<GetAllIncidentsQuery, Result<List<IncidentDto>>>
{
    private readonly IIncidentRepository _incidentRepository;
    private readonly IMapper _mapper;

    public GetAllIncidentsQueryHandler(
        IIncidentRepository incidentRepository,
        IMapper mapper)
    {
        _incidentRepository = incidentRepository;
        _mapper = mapper;
    }

    public async Task<Result<List<IncidentDto>>> Handle(GetAllIncidentsQuery request, CancellationToken cancellationToken)
    {
        var incidents = await _incidentRepository.GetAllWithDetailsAsync(cancellationToken);
        var mappedDtos = _mapper.Map<List<IncidentDto>>(incidents);
        return Result.Success(mappedDtos);
    }
}

using AutoMapper;
using MediatR;
using PruebaTecnica.Application.Common;
using PruebaTecnica.Application.Features.Incidents.Commands;
using PruebaTecnica.Application.Features.Incidents.DTOs;
using PruebaTecnica.Application.Interfaces;

namespace PruebaTecnica.Application.Features.Incidents.Handlers;

public class UpdateIncidentStatusCommandHandler : IRequestHandler<UpdateIncidentStatusCommand, Result<IncidentDto>>
{
    private readonly IIncidentRepository _incidentRepository;
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public UpdateIncidentStatusCommandHandler(
        IIncidentRepository incidentRepository,
        IApplicationDbContext context,
        IMapper mapper)
    {
        _incidentRepository = incidentRepository;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<IncidentDto>> Handle(UpdateIncidentStatusCommand request, CancellationToken cancellationToken)
    {
        var incident = await _incidentRepository.GetByIdWithDetailsAsync(request.Id, cancellationToken);

        if (incident == null)
        {
            return Result.Failure<IncidentDto>("Incidencia no encontrada");
        }

        // Update status using domain method
        incident.UpdateStatus(
            request.Dto.Status,
            request.Dto.Comment,
            request.Dto.UserId ?? "System"
        );

        await _incidentRepository.UpdateAsync(incident, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);

        var updatedIncident = await _incidentRepository.GetByIdWithDetailsAsync(request.Id, cancellationToken);
        if (updatedIncident == null)
        {
            return Result.Failure<IncidentDto>("Error al recuperar la incidencia actualizada");
        }

        var mappedDto = _mapper.Map<IncidentDto>(updatedIncident);
        return Result.Success(mappedDto);
    }
}


using AutoMapper;
using MediatR;
using PruebaTecnica.Application.Common;
using PruebaTecnica.Application.Features.Incidents.Commands;
using PruebaTecnica.Application.Features.Incidents.DTOs;
using PruebaTecnica.Application.Interfaces;
using PruebaTecnica.Domain.Entities;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Features.Incidents.Handlers;

public class CreateIncidentCommandHandler : IRequestHandler<CreateIncidentCommand, Result<IncidentDto>>
{
    private readonly IIncidentRepository _incidentRepository;
    private readonly ICategoryRepository _categoryRepository;
    private readonly IApplicationDbContext _context;
    private readonly IMapper _mapper;

    public CreateIncidentCommandHandler(
        IIncidentRepository incidentRepository,
        ICategoryRepository categoryRepository,
        IApplicationDbContext context,
        IMapper mapper)
    {
        _incidentRepository = incidentRepository;
        _categoryRepository = categoryRepository;
        _context = context;
        _mapper = mapper;
    }

    public async Task<Result<IncidentDto>> Handle(CreateIncidentCommand request, CancellationToken cancellationToken)
    {
        // Validate category exists
        var categoryExists = await _categoryRepository.ExistsAsync(request.Dto.CategoryId, cancellationToken);
        if (!categoryExists)
        {
            return Result.Failure<IncidentDto>("La categoría especificada no existe en el catálogo");
        }

        // Generate internal code
        var internalCode = await _incidentRepository.GenerateInternalCodeAsync(cancellationToken);

        // Create incident
        var incident = new Incident
        {
            Id = Guid.NewGuid(),
            InternalCode = internalCode,
            Title = request.Dto.Title,
            Description = request.Dto.Description,
            CategoryId = request.Dto.CategoryId,
            Severity = request.Dto.Severity,
            Status = IncidentStatus.Pendiente,
            RegistrationDate = DateTime.UtcNow,
            InitialLog = request.Dto.InitialLog
        };

        // Add initial audit log if InitialLog is provided
        if (!string.IsNullOrEmpty(request.Dto.InitialLog))
        {
            incident.AuditLogs.Add(new IncidentAuditLog
            {
                IncidentId = incident.Id,
                Action = "Incidencia creada",
                StatusChange = $"Nueva -> {IncidentStatus.Pendiente}",
                Comment = request.Dto.InitialLog,
                UserId = "System",
                CreatedAt = DateTime.UtcNow
            });
        }

        var createdIncident = await _incidentRepository.AddAsync(incident, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        
        var incidentDto = await _incidentRepository.GetByIdWithDetailsAsync(createdIncident.Id, cancellationToken);

        if (incidentDto == null)
        {
            return Result.Failure<IncidentDto>("Error al recuperar la incidencia creada");
        }

        var mappedDto = _mapper.Map<IncidentDto>(incidentDto);
        return Result.Success(mappedDto);
    }
}


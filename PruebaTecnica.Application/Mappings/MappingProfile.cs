using AutoMapper;
using PruebaTecnica.Application.Features.Incidents.DTOs;
using PruebaTecnica.Domain.Entities;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Incident, IncidentDto>()
            .ForMember(dest => dest.CategoryName, opt => opt.MapFrom(src => src.Category.Name))
            .ForMember(dest => dest.SeverityName, opt => opt.MapFrom(src => src.Severity.ToString()))
            .ForMember(dest => dest.StatusName, opt => opt.MapFrom(src => src.Status.ToString()))
            .ForMember(dest => dest.AuditLogs, opt => opt.MapFrom(src => src.AuditLogs.OrderByDescending(x => x.CreatedAt)));

        CreateMap<IncidentAuditLog, IncidentAuditLogDto>();

        CreateMap<CreateIncidentDto, Incident>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.InternalCode, opt => opt.Ignore())
            .ForMember(dest => dest.RegistrationDate, opt => opt.MapFrom(src => DateTime.UtcNow))
            .ForMember(dest => dest.Status, opt => opt.MapFrom(src => IncidentStatus.Pendiente))
            .ForMember(dest => dest.Category, opt => opt.Ignore())
            .ForMember(dest => dest.AuditLogs, opt => opt.Ignore());
    }
}


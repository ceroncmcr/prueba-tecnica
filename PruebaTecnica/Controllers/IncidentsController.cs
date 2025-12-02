using MediatR;
using Microsoft.AspNetCore.Mvc;
using PruebaTecnica.Application.Common.Exceptions;
using PruebaTecnica.Application.Features.Incidents.Commands;
using PruebaTecnica.Application.Features.Incidents.DTOs;
using PruebaTecnica.Application.Features.Incidents.Queries;

namespace PruebaTecnica.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IncidentsController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly ILogger<IncidentsController> _logger;

    public IncidentsController(IMediator mediator, ILogger<IncidentsController> logger)
    {
        _mediator = mediator;
        _logger = logger;
    }

    /// <summary>
    /// Obtiene todas las incidencias
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<IncidentDto>), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<List<IncidentDto>>> GetAll()
    {
        try
        {
            var query = new GetAllIncidentsQuery();
            var result = await _mediator.Send(query);

            if (result.IsFailure)
            {
                return BadRequest(new { errors = result.Errors });
            }

            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener las incidencias");
            return StatusCode(500, new { error = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Obtiene una incidencia por su ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(IncidentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IncidentDto>> GetById(Guid id)
    {
        try
        {
            var query = new GetIncidentByIdQuery(id);
            var result = await _mediator.Send(query);

            if (result.IsFailure)
            {
                return NotFound(new { error = result.Error });
            }

            return Ok(result.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener la incidencia {IncidentId}", id);
            return StatusCode(500, new { error = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Crea una nueva incidencia (HU-001)
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(IncidentDto), StatusCodes.Status201Created)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IncidentDto>> Create([FromBody] CreateIncidentDto dto)
    {
        try
        {
            var command = new CreateIncidentCommand(dto);
            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                return BadRequest(new { errors = result.Errors });
            }

            return CreatedAtAction(nameof(GetById), new { id = result.Value!.Id }, result.Value);
        }
        catch (ValidationException ex)
        {
            _logger.LogError(ex, "Error de validacion al crear la incidencia");
            return StatusCode(400, new { errors = ex.Errors });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear la incidencia");
            return StatusCode(500, new { error = "Error interno del servidor" });
        }
    }

    /// <summary>
    /// Actualiza el estado de una incidencia (HU-002)
    /// </summary>
    [HttpPut("{id}/status")]
    [ProducesResponseType(typeof(IncidentDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    [ProducesResponseType(typeof(ProblemDetails), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<IncidentDto>> UpdateStatus(Guid id, [FromBody] UpdateIncidentStatusDto dto)
    {
        try
        {
            var command = new UpdateIncidentStatusCommand(id, dto);
            var result = await _mediator.Send(command);

            if (result.IsFailure)
            {
                if (result.Error?.Contains("no encontrada") == true)
                {
                    return NotFound(new { error = result.Error });
                }
                return BadRequest(new { errors = result.Errors });
            }

            return Ok(result.Value);
        }
        catch (ValidationException ex)
        {
            _logger.LogError(ex, "Error de validacion al crear la incidencia");
            return StatusCode(400, new { errors = ex.Errors });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al actualizar el estado de la incidencia {IncidentId}", id);
            return StatusCode(500, new { error = "Error interno del servidor" });
        }
    }
}


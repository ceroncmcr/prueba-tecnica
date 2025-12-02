using FluentAssertions;
using FluentValidation.TestHelper;
using PruebaTecnica.Application.Features.Incidents.DTOs;
using PruebaTecnica.Application.Features.Incidents.Validators;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Tests.Features.Incidents.Validators;

public class UpdateIncidentStatusDtoValidatorTests
{
    private readonly UpdateIncidentStatusDtoValidator _validator;

    public UpdateIncidentStatusDtoValidatorTests()
    {
        _validator = new UpdateIncidentStatusDtoValidator();
    }

    [Fact]
    public void Should_Have_Error_When_Status_Is_Invalid()
    {
        // Arrange
        var dto = new UpdateIncidentStatusDto
        {
            Status = (IncidentStatus)999, // Valor inválido
            Comment = "Comentario válido"
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Status);
    }

    [Fact]
    public void Should_Be_Valid_When_Status_Is_Valid()
    {
        // Arrange
        var dto = new UpdateIncidentStatusDto
        {
            Status = IncidentStatus.EnProceso,
            Comment = "Estado actualizado correctamente",
            UserId = "admin@empresa.com"
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Be_Valid_When_Comment_Is_Null()
    {
        // Arrange
        var dto = new UpdateIncidentStatusDto
        {
            Status = IncidentStatus.Resuelto,
            Comment = null,
            UserId = "admin@empresa.com"
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.Comment);
    }

    [Fact]
    public void Should_Have_Error_When_Comment_Exceeds_MaxLength()
    {
        // Arrange
        var dto = new UpdateIncidentStatusDto
        {
            Status = IncidentStatus.EnProceso,
            Comment = new string('A', 1001), // Más de 1000 caracteres
            UserId = "admin@empresa.com"
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Comment)
            .WithErrorMessage("El comentario no puede exceder 1000 caracteres");
    }
}


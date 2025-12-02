using FluentAssertions;
using FluentValidation.TestHelper;
using PruebaTecnica.Application.Features.Incidents.DTOs;
using PruebaTecnica.Application.Features.Incidents.Validators;
using PruebaTecnica.Domain.Enums;

namespace PruebaTecnica.Tests.Features.Incidents.Validators;

public class CreateIncidentDtoValidatorTests
{
    private readonly CreateIncidentDtoValidator _validator;

    public CreateIncidentDtoValidatorTests()
    {
        _validator = new CreateIncidentDtoValidator();
    }

    [Fact]
    public void Should_Have_Error_When_Title_Is_Empty()
    {
        // Arrange
        var dto = new CreateIncidentDto
        {
            Title = string.Empty,
            Description = "Esta es una descripción válida que tiene más de 10 caracteres",
            CategoryId = 1,
            Severity = SeverityLevel.Media
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Title)
            .WithErrorMessage("El título no puede estar vacío");
    }

    [Fact]
    public void Should_Have_Error_When_Description_Is_Less_Than_10_Characters()
    {
        // Arrange
        var dto = new CreateIncidentDto
        {
            Title = "Título válido",
            Description = "Corta",
            CategoryId = 1,
            Severity = SeverityLevel.Media
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Description)
            .WithErrorMessage("La descripción debe tener mínimo 10 caracteres");
    }

    [Fact]
    public void Should_Have_Error_When_CategoryId_Is_Zero()
    {
        // Arrange
        var dto = new CreateIncidentDto
        {
            Title = "Título válido",
            Description = "Esta es una descripción válida que tiene más de 10 caracteres",
            CategoryId = 0,
            Severity = SeverityLevel.Media
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.CategoryId)
            .WithErrorMessage("La categoría es requerida");
    }

    [Fact]
    public void Should_Have_Error_When_Severity_Is_Invalid()
    {
        // Arrange
        var dto = new CreateIncidentDto
        {
            Title = "Título válido",
            Description = "Esta es una descripción válida que tiene más de 10 caracteres",
            CategoryId = 1,
            Severity = (SeverityLevel)999 // Valor inválido
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldHaveValidationErrorFor(x => x.Severity);
    }

    [Fact]
    public void Should_Be_Valid_When_All_Fields_Are_Correct()
    {
        // Arrange
        var dto = new CreateIncidentDto
        {
            Title = "Título válido de la incidencia",
            Description = "Esta es una descripción válida que tiene más de 10 caracteres para cumplir con los requisitos",
            CategoryId = 1,
            Severity = SeverityLevel.Alta,
            InitialLog = "Comentario inicial opcional"
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveAnyValidationErrors();
    }

    [Fact]
    public void Should_Be_Valid_When_InitialLog_Is_Null()
    {
        // Arrange
        var dto = new CreateIncidentDto
        {
            Title = "Título válido",
            Description = "Esta es una descripción válida que tiene más de 10 caracteres",
            CategoryId = 1,
            Severity = SeverityLevel.Media,
            InitialLog = null
        };

        // Act
        var result = _validator.TestValidate(dto);

        // Assert
        result.ShouldNotHaveValidationErrorFor(x => x.InitialLog);
    }
}


using FluentValidation.Results;

namespace PruebaTecnica.Application.Common.Exceptions;

public class ValidationException : Exception
{
    public ValidationException()
        : base("Uno o mas errores de validación ocurrieron")
    {
        Errors = new Dictionary<string, string[]>();

    }

    public ValidationException(IEnumerable<ValidationFailure> failures)
        : this()
    {
        var failureGroups = failures
            .GroupBy(e => e.PropertyName, e => e.ErrorMessage);

        foreach (var failureGroup in failureGroups)
        {
            var key = failureGroup.Key;
            if (string.IsNullOrEmpty(key)) 
            {
                key = "general";
            }

            var propertyName = key;
            var propertyFailures = failureGroup.ToArray();

            Errors.Add(propertyName, propertyFailures);
        }

    }

    public IDictionary<string, string[]> Errors { get; set; }
}

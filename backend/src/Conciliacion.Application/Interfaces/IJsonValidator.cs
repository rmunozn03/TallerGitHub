namespace Conciliacion.Application.Interfaces;

public interface IJsonValidator
{
    ValidationResult Validate(string json);
}

public class ValidationResult
{
    public bool IsValid { get; private set; }
    public IReadOnlyList<string> Errors { get; private set; }

    private ValidationResult(bool isValid, IReadOnlyList<string> errors)
    {
        IsValid = isValid;
        Errors = errors;
    }

    public static ValidationResult Success() => new(true, []);
    public static ValidationResult Failure(IReadOnlyList<string> errors) => new(false, errors);
}

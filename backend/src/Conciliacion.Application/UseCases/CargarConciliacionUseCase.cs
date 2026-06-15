using System.Text.Json;
using Conciliacion.Application.Interfaces;
using Conciliacion.Domain.Entities;

namespace Conciliacion.Application.UseCases;

public class CargarConciliacionUseCase(IJsonValidator validator, IConciliacionSession session)
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public CargarResult Execute(string jsonContent, string sessionId)
    {
        var validationResult = validator.Validate(jsonContent);
        if (!validationResult.IsValid)
            return CargarResult.Failure(validationResult.Errors);

        ConciliacionJson conciliacion;
        try
        {
            conciliacion = JsonSerializer.Deserialize<ConciliacionJson>(jsonContent, JsonOptions)
                ?? throw new InvalidOperationException("Deserialización retornó null.");
        }
        catch (Exception ex)
        {
            return CargarResult.Failure([$"Error al deserializar JSON: {ex.Message}"]);
        }

        session.Cargar(conciliacion, sessionId);
        return CargarResult.Success(conciliacion.Ejecucion.IdEjecucion);
    }
}

public class CargarResult
{
    public bool IsSuccess { get; private set; }
    public string? IdEjecucion { get; private set; }
    public IReadOnlyList<string> Errors { get; private set; }

    private CargarResult(bool isSuccess, string? idEjecucion, IReadOnlyList<string> errors)
    {
        IsSuccess = isSuccess;
        IdEjecucion = idEjecucion;
        Errors = errors;
    }

    public static CargarResult Success(string idEjecucion) => new(true, idEjecucion, []);
    public static CargarResult Failure(IReadOnlyList<string> errors) => new(false, null, errors);
}

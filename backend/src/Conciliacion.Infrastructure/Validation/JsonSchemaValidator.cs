using System.Text.Json;
using Conciliacion.Application.Interfaces;

namespace Conciliacion.Infrastructure.Validation;

public class JsonSchemaValidator : IJsonValidator
{
    private static readonly string[] RequiredRootFields =
        ["metadata", "ejecucion", "contexto", "cuentas", "controlTotales", "incidentes"];

    public ValidationResult Validate(string json)
    {
        if (string.IsNullOrWhiteSpace(json))
            return ValidationResult.Failure(["El contenido JSON está vacío."]);

        JsonDocument document;
        try
        {
            document = JsonDocument.Parse(json);
        }
        catch (JsonException ex)
        {
            return ValidationResult.Failure([$"JSON malformado: {ex.Message}"]);
        }

        using (document)
        {
            var errors = new List<string>();
            var root = document.RootElement;

            if (root.ValueKind != JsonValueKind.Object)
            {
                errors.Add("El JSON raíz debe ser un objeto.");
                return ValidationResult.Failure(errors);
            }

            foreach (var field in RequiredRootFields)
            {
                if (!root.TryGetProperty(field, out _))
                    errors.Add($"Campo obligatorio faltante: '{field}'.");
            }

            if (errors.Count > 0)
                return ValidationResult.Failure(errors);

            if (!root.TryGetProperty("cuentas", out var cuentas) ||
                cuentas.ValueKind != JsonValueKind.Array)
            {
                errors.Add("'cuentas' debe ser un arreglo.");
                return ValidationResult.Failure(errors);
            }

            if (!root.TryGetProperty("controlTotales", out var ct))
            {
                errors.Add("'controlTotales' faltante.");
                return ValidationResult.Failure(errors);
            }

            if (ct.TryGetProperty("totalCuentasProcesadas", out var totalProp) &&
                totalProp.TryGetInt32(out var totalDeclarado))
            {
                var conteoReal = cuentas.GetArrayLength();
                if (totalDeclarado != conteoReal)
                    errors.Add($"Inconsistencia: controlTotales.totalCuentasProcesadas={totalDeclarado} " +
                               $"pero cuentas[] contiene {conteoReal} elementos.");
            }

            return errors.Count == 0
                ? ValidationResult.Success()
                : ValidationResult.Failure(errors);
        }
    }
}

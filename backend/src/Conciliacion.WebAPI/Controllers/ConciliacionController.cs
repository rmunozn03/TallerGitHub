using System.Security.Claims;
using System.Text;
using Conciliacion.Application.UseCases;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Conciliacion.WebAPI.Controllers;

[ApiController]
[Route("api/conciliacion")]
[Authorize]
public class ConciliacionController(
    CargarConciliacionUseCase cargarUseCase,
    ObtenerDashboardUseCase dashboardUseCase,
    ObtenerCuentasUseCase cuentasUseCase,
    ObtenerDetalleCuentaUseCase detalleUseCase) : ControllerBase
{
    [HttpPost("cargar")]
    public async Task<IActionResult> Cargar(IFormFile archivo)
    {
        if (archivo is null || archivo.Length == 0)
            return BadRequest(new { error = "ERR-JSON-000: Archivo vacío o no proporcionado." });

        if (!archivo.FileName.EndsWith(".json", StringComparison.OrdinalIgnoreCase))
            return BadRequest(new { error = "ERR-JSON-000: Solo se aceptan archivos .json." });

        string jsonContent;
        using (var reader = new StreamReader(archivo.OpenReadStream(), Encoding.UTF8))
            jsonContent = await reader.ReadToEndAsync();

        var sessionId = ObtenerSessionId();
        var result = cargarUseCase.Execute(jsonContent, sessionId);

        if (!result.IsSuccess)
            return UnprocessableEntity(new { error = "ERR-JSON-001: Estructura inválida.", detalles = result.Errors });

        return Ok(new { idEjecucion = result.IdEjecucion, mensaje = "JSON cargado correctamente." });
    }

    [HttpGet("dashboard")]
    public IActionResult ObtenerDashboard()
    {
        var sessionId = ObtenerSessionId();
        var dashboard = dashboardUseCase.Execute(sessionId);
        if (dashboard is null)
            return NotFound(new { error = "ERR-SES-001: No hay datos de conciliación cargados en la sesión." });

        return Ok(dashboard);
    }

    [HttpGet("cuentas")]
    public IActionResult ObtenerCuentas(
        [FromQuery] string? banco,
        [FromQuery] string? sucursal,
        [FromQuery] string? moneda,
        [FromQuery] string? estado,
        [FromQuery] string? severidad,
        [FromQuery] string? cuenta,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 20)
    {
        if (page < 1) page = 1;
        if (pageSize < 1 || pageSize > 100) pageSize = 20;

        var sessionId = ObtenerSessionId();
        var filtros = new FiltrosCuentas
        {
            Banco = banco,
            Sucursal = sucursal,
            Moneda = moneda,
            Estado = estado,
            Severidad = severidad,
            CuentaContable = cuenta,
            Page = page,
            PageSize = pageSize
        };

        var resultado = cuentasUseCase.Execute(sessionId, filtros);
        if (resultado is null)
            return NotFound(new { error = "ERR-SES-001: No hay datos de conciliación cargados en la sesión." });

        return Ok(resultado);
    }

    [HttpGet("cuentas/{cuentaContable}")]
    public IActionResult ObtenerDetalle(string cuentaContable)
    {
        var sessionId = ObtenerSessionId();
        var detalle = detalleUseCase.Execute(sessionId, cuentaContable);
        if (detalle is null)
            return NotFound(new { error = $"ERR-CTA-001: Cuenta '{cuentaContable}' no encontrada en la sesión." });

        return Ok(detalle);
    }

    [HttpGet("exportar")]
    public IActionResult Exportar(
        [FromQuery] string formato = "json",
        [FromQuery] string? banco = null,
        [FromQuery] string? estado = null)
    {
        var sessionId = ObtenerSessionId();
        var filtros = new FiltrosCuentas
        {
            Banco = banco,
            Estado = estado,
            Page = 1,
            PageSize = int.MaxValue
        };

        var resultado = cuentasUseCase.Execute(sessionId, filtros);
        if (resultado is null)
            return NotFound(new { error = "ERR-SES-001: No hay datos de conciliación cargados en la sesión." });

        if (formato.Equals("csv", StringComparison.OrdinalIgnoreCase))
        {
            var csv = new StringBuilder();
            csv.AppendLine("cuentaContable,descripcionCuenta,saldoFinalFuente,saldoFinalConciliado,diferenciaNeta,estadoCodigo,severidad");
            foreach (var c in resultado.Items)
                csv.AppendLine($"{c.CuentaContable},{c.DescripcionCuenta},{c.SaldoFinalFuente},{c.SaldoFinalConciliado},{c.DiferenciaNeta},{c.EstadoCodigo},{c.Severidad}");

            return File(Encoding.UTF8.GetBytes(csv.ToString()), "text/csv", "cuentas.csv");
        }

        return Ok(resultado.Items);
    }

    private string ObtenerSessionId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)
        ?? User.FindFirstValue(ClaimTypes.Name)
        ?? "default";
}

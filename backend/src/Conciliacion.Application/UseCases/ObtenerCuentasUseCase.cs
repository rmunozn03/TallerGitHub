using Conciliacion.Application.DTOs;
using Conciliacion.Application.Interfaces;
using Conciliacion.Domain.Entities;

namespace Conciliacion.Application.UseCases;

public class FiltrosCuentas
{
    public string? Banco { get; set; }
    public string? Sucursal { get; set; }
    public string? Moneda { get; set; }
    public string? Estado { get; set; }
    public string? Severidad { get; set; }
    public string? CuentaContable { get; set; }
    public int Page { get; set; } = 1;
    public int PageSize { get; set; } = 20;
}

public class ObtenerCuentasUseCase(IConciliacionSession session)
{
    public PagedResult<CuentaResumenDto>? Execute(string sessionId, FiltrosCuentas filtros)
    {
        var data = session.Obtener(sessionId);
        if (data is null) return null;

        var query = data.Cuentas.AsQueryable();

        if (!string.IsNullOrWhiteSpace(filtros.Banco))
            query = query.Where(c => c.CuentaMayor.CodigoBanco == filtros.Banco);

        if (!string.IsNullOrWhiteSpace(filtros.Sucursal))
            query = query.Where(c => c.CuentaMayor.CodigoSucursal == filtros.Sucursal);

        if (!string.IsNullOrWhiteSpace(filtros.Moneda))
            query = query.Where(c => c.CuentaMayor.CodigoMoneda == filtros.Moneda);

        if (!string.IsNullOrWhiteSpace(filtros.Estado))
            query = query.Where(c => c.EstadoConciliacion.Codigo == filtros.Estado);

        if (!string.IsNullOrWhiteSpace(filtros.Severidad))
            query = query.Where(c => c.EstadoConciliacion.Severidad == filtros.Severidad);

        if (!string.IsNullOrWhiteSpace(filtros.CuentaContable))
            query = query.Where(c => c.CuentaMayor.CuentaContable.Contains(filtros.CuentaContable));

        var ordered = query.OrderByDescending(c => c.Diferencias.DiferenciaAbsoluta);
        var total = ordered.Count();
        var items = ordered
            .Skip((filtros.Page - 1) * filtros.PageSize)
            .Take(filtros.PageSize)
            .Select(MapToResumen)
            .ToList();

        return new PagedResult<CuentaResumenDto>
        {
            Items = items,
            Total = total,
            Page = filtros.Page,
            PageSize = filtros.PageSize
        };
    }

    private static CuentaResumenDto MapToResumen(Cuenta c) => new()
    {
        CuentaContable = c.CuentaMayor.CuentaContable,
        DescripcionCuenta = c.CuentaMayor.DescripcionCuenta,
        CodigoBanco = c.CuentaMayor.CodigoBanco,
        CodigoSucursal = c.CuentaMayor.CodigoSucursal,
        CodigoMoneda = c.CuentaMayor.CodigoMoneda,
        SaldoFinalFuente = c.Saldos.SaldoFinalFuente,
        SaldoFinalConciliado = c.Saldos.SaldoFinalConciliado,
        DiferenciaNeta = c.Diferencias.DiferenciaNeta,
        ToleranciaPermitida = c.Diferencias.ToleranciaPermitida,
        ExcedeTolerancia = c.Diferencias.ExcedeTolerancia,
        EstadoCodigo = c.EstadoConciliacion.Codigo,
        EstadoDescripcion = c.EstadoConciliacion.Descripcion,
        Severidad = c.EstadoConciliacion.Severidad,
        RequiereRevision = c.EstadoConciliacion.RequiereRevision
    };
}

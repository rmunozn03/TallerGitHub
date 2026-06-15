using Conciliacion.Application.DTOs;
using Conciliacion.Application.Interfaces;

namespace Conciliacion.Application.UseCases;

public class ObtenerDetalleCuentaUseCase(IConciliacionSession session)
{
    public CuentaDetalleDto? Execute(string sessionId, string cuentaContable)
    {
        var data = session.Obtener(sessionId);
        if (data is null) return null;

        var cuenta = data.Cuentas.FirstOrDefault(c =>
            c.CuentaMayor.CuentaContable == cuentaContable);
        if (cuenta is null) return null;

        var incidentesCuenta = data.Incidentes
            .Where(i => i.CuentaContable == cuentaContable)
            .Select(i => new IncidenteDto
            {
                Codigo = i.Codigo,
                Tipo = i.Tipo,
                CuentaContable = i.CuentaContable,
                Mensaje = i.Mensaje,
                Severidad = i.Severidad
            }).ToList();

        return new CuentaDetalleDto
        {
            CuentaContable = cuenta.CuentaMayor.CuentaContable,
            DescripcionCuenta = cuenta.CuentaMayor.DescripcionCuenta,
            CodigoBanco = cuenta.CuentaMayor.CodigoBanco,
            CodigoSucursal = cuenta.CuentaMayor.CodigoSucursal,
            CodigoMoneda = cuenta.CuentaMayor.CodigoMoneda,
            SaldoInicial = cuenta.Saldos.SaldoInicial,
            DebitosPeriodo = cuenta.Saldos.DebitosPeriodo,
            CreditosPeriodo = cuenta.Saldos.CreditosPeriodo,
            SaldoFinalCalculado = cuenta.Saldos.SaldoFinalCalculado,
            SaldoFinalFuente = cuenta.Saldos.SaldoFinalFuente,
            SaldoFinalConciliado = cuenta.Saldos.SaldoFinalConciliado,
            CantidadMovimientos = cuenta.ResumenMovimientos.CantidadMovimientos,
            PrimerMovimiento = cuenta.ResumenMovimientos.PrimerMovimiento,
            UltimoMovimiento = cuenta.ResumenMovimientos.UltimoMovimiento,
            DiferenciaNeta = cuenta.Diferencias.DiferenciaNeta,
            ToleranciaPermitida = cuenta.Diferencias.ToleranciaPermitida,
            ExcedeTolerancia = cuenta.Diferencias.ExcedeTolerancia,
            DiferenciaMotivoPrincipal = cuenta.Diferencias.MotivoPrincipal,
            EstadoCodigo = cuenta.EstadoConciliacion.Codigo,
            EstadoDescripcion = cuenta.EstadoConciliacion.Descripcion,
            Severidad = cuenta.EstadoConciliacion.Severidad,
            RequiereRevision = cuenta.EstadoConciliacion.RequiereRevision,
            PartidasConciliatorias = cuenta.PartidasConciliatorias
                .Select(p => new PartidaDto
                {
                    IdPartida = p.IdPartida,
                    Tipo = p.Tipo,
                    Subtipo = p.Subtipo,
                    Referencia = p.Referencia,
                    FechaPartida = p.FechaPartida,
                    Monto = p.Monto,
                    Signo = p.Signo,
                    Estado = p.Estado,
                    Origen = p.Origen,
                    Observacion = p.Observacion
                }).ToList(),
            Incidentes = incidentesCuenta,
            Trazabilidad = new TrazabilidadDto
            {
                HashCuenta = cuenta.Trazabilidad.HashCuenta,
                RegistrosGlbln = cuenta.Trazabilidad.RegistrosFuente.Glbln,
                RegistrosTrans = cuenta.Trazabilidad.RegistrosFuente.Trans,
                RegistrosTrdsc = cuenta.Trazabilidad.RegistrosFuente.Trdsc,
                RegistrosTtran = cuenta.Trazabilidad.RegistrosFuente.Ttran
            }
        };
    }
}

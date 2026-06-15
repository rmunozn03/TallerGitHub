using Conciliacion.Application.DTOs;
using Conciliacion.Application.Interfaces;

namespace Conciliacion.Application.UseCases;

public class ObtenerDashboardUseCase(IConciliacionSession session)
{
    public DashboardDto? Execute(string sessionId)
    {
        var data = session.Obtener(sessionId);
        if (data is null) return null;

        return new DashboardDto
        {
            Ejecucion = new EjecucionDto
            {
                IdEjecucion = data.Ejecucion.IdEjecucion,
                FechaProceso = data.Ejecucion.FechaProceso,
                FechaHoraInicio = data.Ejecucion.FechaHoraInicio,
                FechaHoraFin = data.Ejecucion.FechaHoraFin,
                Ambiente = data.Metadata.Ambiente,
                EstadoEjecucion = data.Ejecucion.EstadoEjecucion,
                Usuario = data.Ejecucion.Usuario,
                Programa = data.Ejecucion.Programa
            },
            Kpis = new KpiDto
            {
                TotalCuentasProcesadas = data.ControlTotales.TotalCuentasProcesadas,
                TotalCuentasConciliadas = data.ControlTotales.TotalCuentasConciliadas,
                TotalCuentasConDiferencia = data.ControlTotales.TotalCuentasConDiferencia,
                SumatoriaSaldoFinalFuente = data.ControlTotales.SumatoriaSaldoFinalFuente,
                SumatoriaSaldoFinalConciliado = data.ControlTotales.SumatoriaSaldoFinalConciliado,
                SumatoriaDiferenciaNeta = data.ControlTotales.SumatoriaDiferenciaNeta
            }
        };
    }
}

namespace Conciliacion.Application.DTOs;

public class DashboardDto
{
    public EjecucionDto Ejecucion { get; set; } = new();
    public KpiDto Kpis { get; set; } = new();
}

public class EjecucionDto
{
    public string IdEjecucion { get; set; } = string.Empty;
    public string FechaProceso { get; set; } = string.Empty;
    public string FechaHoraInicio { get; set; } = string.Empty;
    public string FechaHoraFin { get; set; } = string.Empty;
    public string Ambiente { get; set; } = string.Empty;
    public string EstadoEjecucion { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string Programa { get; set; } = string.Empty;
}

public class KpiDto
{
    public int TotalCuentasProcesadas { get; set; }
    public int TotalCuentasConciliadas { get; set; }
    public int TotalCuentasConDiferencia { get; set; }
    public decimal SumatoriaSaldoFinalFuente { get; set; }
    public decimal SumatoriaSaldoFinalConciliado { get; set; }
    public decimal SumatoriaDiferenciaNeta { get; set; }
}

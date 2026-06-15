namespace Conciliacion.Domain.Entities;

public class ConciliacionJson
{
    public MetadataInfo Metadata { get; set; } = new();
    public EjecucionInfo Ejecucion { get; set; } = new();
    public ContextoInfo Contexto { get; set; } = new();
    public List<Cuenta> Cuentas { get; set; } = [];
    public ControlTotales ControlTotales { get; set; } = new();
    public List<Incidente> Incidentes { get; set; } = [];
}

public class MetadataInfo
{
    public string VersionEstructura { get; set; } = string.Empty;
    public string SistemaOrigen { get; set; } = string.Empty;
    public string Proceso { get; set; } = string.Empty;
    public string Ambiente { get; set; } = string.Empty;
    public string Charset { get; set; } = string.Empty;
}

public class EjecucionInfo
{
    public string IdEjecucion { get; set; } = string.Empty;
    public string FechaProceso { get; set; } = string.Empty;
    public string FechaHoraInicio { get; set; } = string.Empty;
    public string FechaHoraFin { get; set; } = string.Empty;
    public string Usuario { get; set; } = string.Empty;
    public string Programa { get; set; } = string.Empty;
    public string Libreria { get; set; } = string.Empty;
    public string EstadoEjecucion { get; set; } = string.Empty;
}

public class ContextoInfo
{
    public string Banco { get; set; } = string.Empty;
    public string Sucursal { get; set; } = string.Empty;
    public string Moneda { get; set; } = string.Empty;
    public PeriodoInfo Periodo { get; set; } = new();
    public RangoCuentas RangoCuentas { get; set; } = new();
}

public class PeriodoInfo
{
    public int Anio { get; set; }
    public int Mes { get; set; }
    public string FechaCorte { get; set; } = string.Empty;
}

public class RangoCuentas
{
    public string Desde { get; set; } = string.Empty;
    public string Hasta { get; set; } = string.Empty;
}

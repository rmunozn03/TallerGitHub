namespace Conciliacion.Application.DTOs;

public class CuentaResumenDto
{
    public string CuentaContable { get; set; } = string.Empty;
    public string DescripcionCuenta { get; set; } = string.Empty;
    public string CodigoBanco { get; set; } = string.Empty;
    public string CodigoSucursal { get; set; } = string.Empty;
    public string CodigoMoneda { get; set; } = string.Empty;
    public decimal SaldoFinalFuente { get; set; }
    public decimal SaldoFinalConciliado { get; set; }
    public decimal DiferenciaNeta { get; set; }
    public decimal ToleranciaPermitida { get; set; }
    public bool ExcedeTolerancia { get; set; }
    public string EstadoCodigo { get; set; } = string.Empty;
    public string EstadoDescripcion { get; set; } = string.Empty;
    public string Severidad { get; set; } = string.Empty;
    public bool RequiereRevision { get; set; }
}

public class CuentaDetalleDto : CuentaResumenDto
{
    public decimal SaldoInicial { get; set; }
    public decimal DebitosPeriodo { get; set; }
    public decimal CreditosPeriodo { get; set; }
    public decimal SaldoFinalCalculado { get; set; }
    public int CantidadMovimientos { get; set; }
    public string PrimerMovimiento { get; set; } = string.Empty;
    public string UltimoMovimiento { get; set; } = string.Empty;
    public string DiferenciaMotivoPrincipal { get; set; } = string.Empty;
    public List<PartidaDto> PartidasConciliatorias { get; set; } = [];
    public List<IncidenteDto> Incidentes { get; set; } = [];
    public TrazabilidadDto Trazabilidad { get; set; } = new();
}

public class PartidaDto
{
    public string IdPartida { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string Subtipo { get; set; } = string.Empty;
    public string Referencia { get; set; } = string.Empty;
    public string FechaPartida { get; set; } = string.Empty;
    public decimal Monto { get; set; }
    public string Signo { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
    public string Origen { get; set; } = string.Empty;
    public string Observacion { get; set; } = string.Empty;
}

public class IncidenteDto
{
    public string Codigo { get; set; } = string.Empty;
    public string Tipo { get; set; } = string.Empty;
    public string CuentaContable { get; set; } = string.Empty;
    public string Mensaje { get; set; } = string.Empty;
    public string Severidad { get; set; } = string.Empty;
}

public class TrazabilidadDto
{
    public string HashCuenta { get; set; } = string.Empty;
    public int RegistrosGlbln { get; set; }
    public int RegistrosTrans { get; set; }
    public int RegistrosTrdsc { get; set; }
    public int RegistrosTtran { get; set; }
}

public class PagedResult<T>
{
    public List<T> Items { get; set; } = [];
    public int Total { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
    public int TotalPages => (int)Math.Ceiling((double)Total / PageSize);
}

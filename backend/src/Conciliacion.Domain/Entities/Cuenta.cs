namespace Conciliacion.Domain.Entities;

public class Cuenta
{
    public CuentaMayor CuentaMayor { get; set; } = new();
    public Saldos Saldos { get; set; } = new();
    public ResumenMovimientos ResumenMovimientos { get; set; } = new();
    public List<PartidaConciliatoria> PartidasConciliatorias { get; set; } = [];
    public Diferencias Diferencias { get; set; } = new();
    public EstadoConciliacion EstadoConciliacion { get; set; } = new();
    public Trazabilidad Trazabilidad { get; set; } = new();
}

public class CuentaMayor
{
    public string CodigoBanco { get; set; } = string.Empty;
    public string CodigoSucursal { get; set; } = string.Empty;
    public string CodigoMoneda { get; set; } = string.Empty;
    public string CuentaContable { get; set; } = string.Empty;
    public string DescripcionCuenta { get; set; } = string.Empty;
    public string Naturaleza { get; set; } = string.Empty;
    public int NivelCuenta { get; set; }
    public string CentroCosto { get; set; } = string.Empty;
}

public class Saldos
{
    public decimal SaldoInicial { get; set; }
    public decimal DebitosPeriodo { get; set; }
    public decimal CreditosPeriodo { get; set; }
    public decimal SaldoFinalCalculado { get; set; }
    public decimal SaldoFinalFuente { get; set; }
    public decimal SaldoFinalConciliado { get; set; }
}

public class ResumenMovimientos
{
    public int CantidadMovimientos { get; set; }
    public string PrimerMovimiento { get; set; } = string.Empty;
    public string UltimoMovimiento { get; set; } = string.Empty;
}

public class Diferencias
{
    public decimal DiferenciaNeta { get; set; }
    public decimal DiferenciaAbsoluta { get; set; }
    public decimal ToleranciaPermitida { get; set; }
    public bool ExcedeTolerancia { get; set; }
    public string MotivoPrincipal { get; set; } = string.Empty;
}

public class EstadoConciliacion
{
    public string Codigo { get; set; } = string.Empty;
    public string Descripcion { get; set; } = string.Empty;
    public string Severidad { get; set; } = string.Empty;
    public bool RequiereRevision { get; set; }
}

public class Trazabilidad
{
    public string HashCuenta { get; set; } = string.Empty;
    public RegistrosFuente RegistrosFuente { get; set; } = new();
}

public class RegistrosFuente
{
    public int Glbln { get; set; }
    public int Trans { get; set; }
    public int Trdsc { get; set; }
    public int Ttran { get; set; }
}

namespace Conciliacion.Domain.Entities;

public class ControlTotales
{
    public int TotalCuentasProcesadas { get; set; }
    public int TotalCuentasConciliadas { get; set; }
    public int TotalCuentasConDiferencia { get; set; }
    public decimal SumatoriaSaldoFinalFuente { get; set; }
    public decimal SumatoriaSaldoFinalConciliado { get; set; }
    public decimal SumatoriaDiferenciaNeta { get; set; }
}

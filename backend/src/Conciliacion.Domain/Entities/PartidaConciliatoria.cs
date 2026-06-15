namespace Conciliacion.Domain.Entities;

public class PartidaConciliatoria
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

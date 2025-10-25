namespace FerreteriaAmericana.API.Models;

public class Detalle
{
    public int Id { get; set; }
    public int EncabezadoId { get; set; }
    public string TipoRegistro { get; set; } = "D";
    public string Cedula { get; set; } = string.Empty;
    public string Empleado { get; set; } = string.Empty;
    public decimal SalarioCotizable { get; set; }
    public string AFP { get; set; } = string.Empty;
    public string ARS { get; set; } = string.Empty;
    public string TipoMovimiento { get; set; } = string.Empty;
    public DateTime? FechaMovimiento { get; set; }
    public DateTime FechaCreacion { get; set; }
}

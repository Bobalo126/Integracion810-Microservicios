namespace FerreteriaAmericana.API.Models;

public class ReporteTSS
{
    public Encabezado? Encabezado { get; set; }
    public List<Detalle> Detalles { get; set; } = new List<Detalle>();
    public Sumario? Sumario { get; set; }
}

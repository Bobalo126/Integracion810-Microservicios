namespace FerreteriaAmericana.API.Models;

public class Encabezado
{
    public int Id { get; set; }
    public string TipoRegistro { get; set; } = "E";
    public string RNCEmpresa { get; set; } = string.Empty;
    public DateTime FechaProceso { get; set; }
    public DateTime FechaCreacion { get; set; }
}

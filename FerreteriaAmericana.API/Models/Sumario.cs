namespace FerreteriaAmericana.API.Models;

public class Sumario
{
    public int Id { get; set; }
    public int EncabezadoId { get; set; }
    public string TipoRegistro { get; set; } = "S";
    public int TotalEmpleados { get; set; }
    public decimal TotalCotizable { get; set; }
    public DateTime FechaCreacion { get; set; }
}

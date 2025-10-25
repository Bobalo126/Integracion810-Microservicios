using FerreteriaAmericana.API.Models;

namespace FerreteriaAmericana.API.Services;

public interface ITSSService
{
    Task<ReporteTSS> GetReporteTSSAsync(int? encabezadoId = null);
    Task<List<Encabezado>> GetAllEncabezadosAsync();
    Task<int> CreateReporteAsync(ReporteTSS reporte);
}

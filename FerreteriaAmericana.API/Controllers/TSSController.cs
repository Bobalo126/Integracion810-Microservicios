using Microsoft.AspNetCore.Mvc;
using FerreteriaAmericana.API.Models;
using FerreteriaAmericana.API.Services;

namespace FerreteriaAmericana.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TSSController : ControllerBase
{
    private readonly ITSSService _tssService;
    private readonly ILogger<TSSController> _logger;

    public TSSController(ITSSService tssService, ILogger<TSSController> logger)
    {
        _tssService = tssService;
        _logger = logger;
    }

    /// <summary>
    /// </summary>
    /// <param name="encabezadoId"></param>
    /// <returns>Reporte completo con encabezado, detalles y sumario</returns>
    [HttpGet("reporte")]
    public async Task<ActionResult<ReporteTSS>> GetReporte([FromQuery] int? encabezadoId = null)
    {
        try
        {
            var reporte = await _tssService.GetReporteTSSAsync(encabezadoId);
            
            if (reporte.Encabezado == null)
            {
                return NotFound(new { message = "No se encontró ningún reporte" });
            }

            return Ok(reporte);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener el reporte TSS");
            return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
        }
    }

    /// <summary>
    /// Obtiene todos los encabezados disponibles
    /// </summary>
    /// <returns>Lista de todos los encabezados</returns>
    [HttpGet("encabezados")]
    public async Task<ActionResult<List<Encabezado>>> GetEncabezados()
    {
        try
        {
            var encabezados = await _tssService.GetAllEncabezadosAsync();
            return Ok(encabezados);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al obtener los encabezados");
            return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
        }
    }

    /// <summary>
    /// Crea un nuevo reporte de TSS
    /// </summary>
    /// <param name="reporte">Datos del reporte completo</param>
    /// <returns>ID del encabezado creado</returns>
    [HttpPost("reporte")]
    public async Task<ActionResult<int>> CreateReporte([FromBody] ReporteTSS reporte)
    {
        try
        {
            if (reporte.Encabezado == null)
            {
                return BadRequest(new { message = "El encabezado es requerido" });
            }

            var encabezadoId = await _tssService.CreateReporteAsync(reporte);
            
            return CreatedAtAction(
                nameof(GetReporte),
                new { encabezadoId },
                new { id = encabezadoId, message = "Reporte creado exitosamente" }
            );
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error al crear el reporte TSS");
            return StatusCode(500, new { message = "Error interno del servidor", error = ex.Message });
        }
    }
}

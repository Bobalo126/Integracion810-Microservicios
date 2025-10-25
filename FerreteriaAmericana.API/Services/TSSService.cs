using System.Data;
using System.Data.SqlClient;
using Dapper;
using FerreteriaAmericana.API.Models;

namespace FerreteriaAmericana.API.Services;

public class TSSService : ITSSService
{
    private readonly string _connectionString;

    public TSSService(string connectionString)
    {
        _connectionString = connectionString;
    }

    private IDbConnection CreateConnection()
    {
        return new SqlConnection(_connectionString);
    }

    public async Task<ReporteTSS> GetReporteTSSAsync(int? encabezadoId = null)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var multi = await connection.QueryMultipleAsync(
            "sp_GetReporteTSS",
            new { EncabezadoId = encabezadoId },
            commandType: CommandType.StoredProcedure
        );

        var encabezado = await multi.ReadFirstOrDefaultAsync<Encabezado>();
        var detalles = (await multi.ReadAsync<Detalle>()).ToList();
        var sumario = await multi.ReadFirstOrDefaultAsync<Sumario>();

        return new ReporteTSS
        {
            Encabezado = encabezado,
            Detalles = detalles,
            Sumario = sumario
        };
    }

    public async Task<List<Encabezado>> GetAllEncabezadosAsync()
    {
        using var connection = CreateConnection();
        
        var sql = @"
            SELECT Id, TipoRegistro, RNCEmpresa, FechaProceso, FechaCreacion 
            FROM dbo.Encabezado 
            ORDER BY FechaProceso DESC";

        var result = await connection.QueryAsync<Encabezado>(sql);
        return result.ToList();
    }

    public async Task<int> CreateReporteAsync(ReporteTSS reporte)
    {
        using var connection = CreateConnection();
        connection.Open();

        using var transaction = connection.BeginTransaction();
        
        try
        {
            // Insertar Encabezado
            var encabezadoSql = @"
                INSERT INTO dbo.Encabezado (TipoRegistro, RNCEmpresa, FechaProceso)
                VALUES (@TipoRegistro, @RNCEmpresa, @FechaProceso);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            var encabezadoId = await connection.QuerySingleAsync<int>(
                encabezadoSql,
                reporte.Encabezado,
                transaction
            );

            // Insertar Detalles
            if (reporte.Detalles.Any())
            {
                var detalleSql = @"
                    INSERT INTO dbo.Detalle 
                    (EncabezadoId, TipoRegistro, Cedula, Empleado, SalarioCotizable, 
                     AFP, ARS, TipoMovimiento, FechaMovimiento)
                    VALUES 
                    (@EncabezadoId, @TipoRegistro, @Cedula, @Empleado, @SalarioCotizable, 
                     @AFP, @ARS, @TipoMovimiento, @FechaMovimiento);";

                foreach (var detalle in reporte.Detalles)
                {
                    detalle.EncabezadoId = encabezadoId;
                    await connection.ExecuteAsync(detalleSql, detalle, transaction);
                }
            }

            // Insertar Sumario
            if (reporte.Sumario != null)
            {
                var sumarioSql = @"
                    INSERT INTO dbo.Sumario (EncabezadoId, TipoRegistro, TotalEmpleados, TotalCotizable)
                    VALUES (@EncabezadoId, @TipoRegistro, @TotalEmpleados, @TotalCotizable);";

                reporte.Sumario.EncabezadoId = encabezadoId;
                await connection.ExecuteAsync(sumarioSql, reporte.Sumario, transaction);
            }

            transaction.Commit();
            return encabezadoId;
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }
}

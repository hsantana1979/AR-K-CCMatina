using System.Data;
using Microsoft.Data.SqlClient;
using AR_K.DAL.Models;

namespace AR_K.DAL.Data;

public class GastoRepository
{
    private readonly string _cadenaSql;

    public GastoRepository(string cadenaSql)
    {
        _cadenaSql = cadenaSql;
    }

    public async Task<List<Gasto>> ListarAsync(string? tipo = null)
    {
        var lista = new List<Gasto>();
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var filtro = tipo?.ToLower() switch
        {
            "operativo" => "WHERE g.Cod_Proyecto IS NULL AND g.Id_TipoVenta IS NULL",
            "proyecto" => "WHERE g.Cod_Proyecto IS NOT NULL",
            "venta" => "WHERE g.Id_TipoVenta IS NOT NULL",
            _ => string.Empty
        };

        var query = $@"
            SELECT g.Cod_Gasto,
                   g.Id_Categoria,
                   c.Nombre_Categoria,
                   g.Cod_Proyecto,
                   p.Nombre_Proyecto,
                   g.Id_TipoVenta,
                   t.Nombre_TipoVenta,
                   g.Detalle,
                   g.Fecha,
                   g.Monto
            FROM dbo.TB_Gastos g
            INNER JOIN dbo.TB_Categorias c ON g.Id_Categoria = c.Id_Categoria
            LEFT JOIN dbo.TB_Proyectos p ON g.Cod_Proyecto = p.Cod_Proyecto
            LEFT JOIN dbo.TB_TiposVenta t ON g.Id_TipoVenta = t.Id_TipoVenta
            {filtro}
            ORDER BY g.Fecha DESC, g.Cod_Gasto DESC";

        using var comando = new SqlCommand(query, conexion);
        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Gasto
            {
                Cod_Gasto = reader.GetInt32(0),
                Id_Categoria = reader.GetInt32(1),
                Nombre_Categoria = reader.GetString(2),
                Cod_Proyecto = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                Nombre_Proyecto = reader.IsDBNull(4) ? null : reader.GetString(4),
                Id_TipoVenta = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                Nombre_TipoVenta = reader.IsDBNull(6) ? null : reader.GetString(6),
                Detalle = reader.IsDBNull(7) ? null : reader.GetString(7),
                Fecha = reader.GetDateTime(8),
                Monto = reader.GetDecimal(9)
            });
        }

        return lista;
    }

    public async Task RegistrarAsync(Gasto gasto)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        using var comando = new SqlCommand("dbo.usp_RegistrarGasto", conexion);
        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.AddWithValue("@Id_Categoria", gasto.Id_Categoria);
        comando.Parameters.AddWithValue("@Cod_Proyecto", (object?)gasto.Cod_Proyecto ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Id_TipoVenta", (object?)gasto.Id_TipoVenta ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Detalle", (object?)gasto.Detalle ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Fecha", gasto.Fecha);
        comando.Parameters.AddWithValue("@Monto", gasto.Monto);
        comando.Parameters.AddWithValue("@Cedula_Usuario", gasto.Cedula_Usuario);
        comando.Parameters.AddWithValue("@Direccion_IP", (object?)gasto.Direccion_IP ?? DBNull.Value);

        await comando.ExecuteNonQueryAsync();
    }
}
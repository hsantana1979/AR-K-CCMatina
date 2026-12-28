using System.Data;
using Microsoft.Data.SqlClient;
using AR_K.DAL.Models;

namespace AR_K.DAL.Data;

public class IngresoRepository
{
    private readonly string _cadenaSql;

    public IngresoRepository(string cadenaSql)
    {
        _cadenaSql = cadenaSql;
    }

    public async Task<List<Ingreso>> ListarAsync(string? tipoIngreso = null)
    {
        var lista = new List<Ingreso>();
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            SELECT i.Cod_Ingreso,
                   i.Cedula_Miembro,
                   m.Nombre AS Nombre_Miembro,
                   i.Cod_Proyecto,
                   p.Nombre_Proyecto,
                   i.Id_TipoVenta,
                   t.Nombre_TipoVenta,
                   i.Fecha,
                   i.Monto,
                   i.Tipo_Ingreso,
                   i.Detalle
            FROM dbo.TB_Ingresos i
            LEFT JOIN dbo.TB_Miembros m ON i.Cedula_Miembro = m.Cedula_Miembro
            LEFT JOIN dbo.TB_Proyectos p ON i.Cod_Proyecto = p.Cod_Proyecto
            LEFT JOIN dbo.TB_TiposVenta t ON i.Id_TipoVenta = t.Id_TipoVenta
            WHERE (@TipoIngreso IS NULL OR i.Tipo_Ingreso = @TipoIngreso)
            ORDER BY i.Fecha DESC, i.Cod_Ingreso DESC";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@TipoIngreso", (object?)tipoIngreso ?? DBNull.Value);

        using var reader = await comando.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new Ingreso
            {
                Cod_Ingreso = reader.GetInt32(0),
                Cedula_Miembro = reader.IsDBNull(1) ? null : reader.GetString(1),
                Nombre_Miembro = reader.IsDBNull(2) ? null : reader.GetString(2),
                Cod_Proyecto = reader.IsDBNull(3) ? null : reader.GetInt32(3),
                Nombre_Proyecto = reader.IsDBNull(4) ? null : reader.GetString(4),
                Id_TipoVenta = reader.IsDBNull(5) ? null : reader.GetInt32(5),
                Nombre_TipoVenta = reader.IsDBNull(6) ? null : reader.GetString(6),
                Fecha = reader.GetDateTime(7),
                Monto = reader.GetDecimal(8),
                Tipo_Ingreso = reader.GetString(9),
                Detalle = reader.IsDBNull(10) ? null : reader.GetString(10)
            });
        }

        return lista;
    }

    public async Task RegistrarAsync(Ingreso ingreso)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        using var comando = new SqlCommand("dbo.usp_RegistrarIngreso", conexion);
        comando.CommandType = CommandType.StoredProcedure;

        comando.Parameters.AddWithValue("@Cedula_Miembro", (object?)ingreso.Cedula_Miembro ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Cod_Proyecto", (object?)ingreso.Cod_Proyecto ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Id_TipoVenta", (object?)ingreso.Id_TipoVenta ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Fecha", ingreso.Fecha);
        comando.Parameters.AddWithValue("@Monto", ingreso.Monto);
        comando.Parameters.AddWithValue("@Tipo_Ingreso", ingreso.Tipo_Ingreso);
        comando.Parameters.AddWithValue("@Detalle", (object?)ingreso.Detalle ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Cedula_Usuario", ingreso.Cedula_Usuario);
        comando.Parameters.AddWithValue("@Direccion_IP", (object?)ingreso.Direccion_IP ?? DBNull.Value);

        await comando.ExecuteNonQueryAsync();
    }
}
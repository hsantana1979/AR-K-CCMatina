using Microsoft.Data.SqlClient;
using AR_K.DAL.Models;

namespace AR_K.DAL.Data;

public class TipoVentaRepository
{
    private readonly string _cadenaSql;

    public TipoVentaRepository(string cadenaSql)
    {
        _cadenaSql = cadenaSql;
    }

    public async Task<List<TipoVenta>> ListarAsync()
    {
        var lista = new List<TipoVenta>();
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            SELECT Id_TipoVenta, Nombre_TipoVenta, Descripcion, Estado
            FROM TB_TiposVenta
            WHERE Estado = 1
            ORDER BY Nombre_TipoVenta";

        using var comando = new SqlCommand(query, conexion);
        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new TipoVenta
            {
                Id_TipoVenta = reader.GetInt32(0),
                Nombre_TipoVenta = reader.GetString(1),
                Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                Estado = reader.GetBoolean(3)
            });
        }

        return lista;
    }

    public async Task<bool> InsertarAsync(TipoVenta tipoVenta)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            INSERT INTO TB_TiposVenta (Nombre_TipoVenta, Descripcion, Estado)
            VALUES (@Nombre, @Descripcion, 1)";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Nombre", tipoVenta.Nombre_TipoVenta);
        comando.Parameters.AddWithValue("@Descripcion", (object?)tipoVenta.Descripcion ?? DBNull.Value);

        return await comando.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> ActualizarAsync(TipoVenta tipoVenta)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            UPDATE TB_TiposVenta
            SET Nombre_TipoVenta = @Nombre,
                Descripcion = @Descripcion
            WHERE Id_TipoVenta = @Id";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Id", tipoVenta.Id_TipoVenta);
        comando.Parameters.AddWithValue("@Nombre", tipoVenta.Nombre_TipoVenta);
        comando.Parameters.AddWithValue("@Descripcion", (object?)tipoVenta.Descripcion ?? DBNull.Value);

        return await comando.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> EliminarAsync(int idTipoVenta)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = "UPDATE TB_TiposVenta SET Estado = 0 WHERE Id_TipoVenta = @Id";
        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Id", idTipoVenta);

        return await comando.ExecuteNonQueryAsync() > 0;
    }
}
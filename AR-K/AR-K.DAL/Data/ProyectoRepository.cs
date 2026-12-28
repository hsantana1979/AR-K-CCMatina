using Microsoft.Data.SqlClient;
using AR_K.DAL.Models;

namespace AR_K.DAL.Data;

public class ProyectoRepository
{
    private readonly string _cadenaSql;

    public ProyectoRepository(string cadenaSql)
    {
        _cadenaSql = cadenaSql;
    }

    public async Task<List<Proyecto>> ListarAsync()
    {
        var lista = new List<Proyecto>();
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            SELECT Cod_Proyecto, Nombre_Proyecto, Descripcion, Saldo_Actual, Estado
            FROM TB_Proyectos
            WHERE Estado = 1
            ORDER BY Nombre_Proyecto";

        using var comando = new SqlCommand(query, conexion);
        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Proyecto
            {
                Cod_Proyecto = reader.GetInt32(0),
                Nombre_Proyecto = reader.GetString(1),
                Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                Saldo_Actual = reader.GetDecimal(3),
                Estado = reader.GetBoolean(4)
            });
        }

        return lista;
    }

    public async Task<bool> InsertarAsync(Proyecto proyecto)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            INSERT INTO TB_Proyectos (Nombre_Proyecto, Descripcion, Saldo_Actual, Estado)
            VALUES (@Nombre, @Descripcion, @Saldo, 1)";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Nombre", proyecto.Nombre_Proyecto);
        comando.Parameters.AddWithValue("@Descripcion", (object?)proyecto.Descripcion ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Saldo", proyecto.Saldo_Actual);

        return await comando.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> ActualizarAsync(Proyecto proyecto)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            UPDATE TB_Proyectos
            SET Nombre_Proyecto = @Nombre,
                Descripcion = @Descripcion,
                Saldo_Actual = @Saldo
            WHERE Cod_Proyecto = @Cod";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Cod", proyecto.Cod_Proyecto);
        comando.Parameters.AddWithValue("@Nombre", proyecto.Nombre_Proyecto);
        comando.Parameters.AddWithValue("@Descripcion", (object?)proyecto.Descripcion ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Saldo", proyecto.Saldo_Actual);

        return await comando.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> EliminarAsync(int codProyecto)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = "UPDATE TB_Proyectos SET Estado = 0 WHERE Cod_Proyecto = @Cod";
        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Cod", codProyecto);

        return await comando.ExecuteNonQueryAsync() > 0;
    }
}
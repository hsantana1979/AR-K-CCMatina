using Microsoft.Data.SqlClient;
using AR_K.DAL.Models;

namespace AR_K.DAL.Data;

public class CategoriaRepository
{
    private readonly string _cadenaSql;

    public CategoriaRepository(string cadenaSql)
    {
        _cadenaSql = cadenaSql;
    }

    public async Task<List<Categoria>> ListarAsync()
    {
        var lista = new List<Categoria>();
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            SELECT Id_Categoria, Nombre_Categoria, Descripcion, Estado
            FROM TB_Categorias
            WHERE Estado = 1
            ORDER BY Nombre_Categoria";

        using var comando = new SqlCommand(query, conexion);
        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Categoria
            {
                Id_Categoria = reader.GetInt32(0),
                Nombre_Categoria = reader.GetString(1),
                Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                Estado = reader.GetBoolean(3)
            });
        }

        return lista;
    }

    public async Task<bool> InsertarAsync(Categoria categoria)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            INSERT INTO TB_Categorias (Nombre_Categoria, Descripcion, Estado)
            VALUES (@Nombre, @Descripcion, 1)";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Nombre", categoria.Nombre_Categoria);
        comando.Parameters.AddWithValue("@Descripcion", (object?)categoria.Descripcion ?? DBNull.Value);

        return await comando.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> ActualizarAsync(Categoria categoria)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            UPDATE TB_Categorias
            SET Nombre_Categoria = @Nombre,
                Descripcion = @Descripcion
            WHERE Id_Categoria = @Id";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Id", categoria.Id_Categoria);
        comando.Parameters.AddWithValue("@Nombre", categoria.Nombre_Categoria);
        comando.Parameters.AddWithValue("@Descripcion", (object?)categoria.Descripcion ?? DBNull.Value);

        return await comando.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> EliminarAsync(int idCategoria)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = "UPDATE TB_Categorias SET Estado = 0 WHERE Id_Categoria = @Id";
        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Id", idCategoria);

        return await comando.ExecuteNonQueryAsync() > 0;
    }
}
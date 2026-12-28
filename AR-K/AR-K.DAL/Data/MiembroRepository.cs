using Microsoft.Data.SqlClient;
using AR_K.DAL.Models;

namespace AR_K.DAL.Data;

public class MiembroRepository
{
    private readonly string _cadenaSql;

    public MiembroRepository(string cadenaSql)
    {
        _cadenaSql = cadenaSql;
    }

    public async Task<List<Miembro>> ListarAsync()
    {
        var lista = new List<Miembro>();
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            SELECT Cedula_Miembro, Nombre, Telefono, Direccion, Estado
            FROM TB_Miembros
            WHERE Estado = 1
            ORDER BY Nombre";

        using var comando = new SqlCommand(query, conexion);
        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Miembro
            {
                Cedula_Miembro = reader.GetString(0),
                Nombre = reader.GetString(1),
                Telefono = reader.IsDBNull(2) ? null : reader.GetString(2),
                Direccion = reader.IsDBNull(3) ? null : reader.GetString(3),
                Estado = reader.GetBoolean(4)
            });
        }

        return lista;
    }

    public async Task<bool> InsertarAsync(Miembro miembro)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            INSERT INTO TB_Miembros (Cedula_Miembro, Nombre, Telefono, Direccion, Estado)
            VALUES (@Cedula, @Nombre, @Telefono, @Direccion, 1)";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Cedula", miembro.Cedula_Miembro);
        comando.Parameters.AddWithValue("@Nombre", miembro.Nombre);
        comando.Parameters.AddWithValue("@Telefono", (object?)miembro.Telefono ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Direccion", (object?)miembro.Direccion ?? DBNull.Value);

        return await comando.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> ActualizarAsync(Miembro miembro)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            UPDATE TB_Miembros
            SET Nombre = @Nombre,
                Telefono = @Telefono,
                Direccion = @Direccion
            WHERE Cedula_Miembro = @Cedula";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Cedula", miembro.Cedula_Miembro);
        comando.Parameters.AddWithValue("@Nombre", miembro.Nombre);
        comando.Parameters.AddWithValue("@Telefono", (object?)miembro.Telefono ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Direccion", (object?)miembro.Direccion ?? DBNull.Value);

        return await comando.ExecuteNonQueryAsync() > 0;
    }

    public async Task<bool> EliminarAsync(string cedula)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = "UPDATE TB_Miembros SET Estado = 0 WHERE Cedula_Miembro = @Cedula";
        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Cedula", cedula);

        return await comando.ExecuteNonQueryAsync() > 0;
    }
}
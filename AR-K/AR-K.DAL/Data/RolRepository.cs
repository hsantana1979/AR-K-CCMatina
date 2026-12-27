using Microsoft.Data.SqlClient;
using AR_K.DAL.Models;

namespace AR_K.DAL.Data;

public class RolRepository
{
    private readonly string _cadenaSql;

    public RolRepository(string cadenaSql)
    {
        _cadenaSql = cadenaSql;
    }

    public async Task<List<Rol>> ListarAsync()
    {
        var lista = new List<Rol>();
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = "SELECT Cod_Rol, Nombre_Rol, Descripcion, Estado FROM TB_Roles WHERE Estado = 1";
        using var comando = new SqlCommand(query, conexion);
        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Rol
            {
                Cod_Rol = reader.GetInt32(0),
                Nombre_Rol = reader.GetString(1),
                Descripcion = reader.IsDBNull(2) ? null : reader.GetString(2),
                Estado = reader.GetBoolean(3)
            });
        }

        return lista;
    }
}
using Microsoft.Data.SqlClient;
using AR_K.DAL.Models;

namespace AR_K.DAL.Data;

public class UsuarioRepository
{
    private readonly string _cadenaSql;

    public UsuarioRepository(string cadenaSql)
    {
        _cadenaSql = cadenaSql;
    }

    public async Task<List<Usuario>> ListarAsync()
    {
        var lista = new List<Usuario>();
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            SELECT u.Cedula_Usuario, u.Nombre, u.Login, u.Cod_Rol, r.Nombre_Rol, u.Estado
            FROM TB_Usuarios u
            INNER JOIN TB_Roles r ON u.Cod_Rol = r.Cod_Rol
            WHERE u.Estado = 1";

        using var comando = new SqlCommand(query, conexion);
        using var reader = await comando.ExecuteReaderAsync();

        while (await reader.ReadAsync())
        {
            lista.Add(new Usuario
            {
                Cedula_Usuario = reader.GetString(0),
                Nombre = reader.GetString(1),
                Login = reader.GetString(2),
                Cod_Rol = reader.GetInt32(3),
                Nombre_Rol = reader.GetString(4),
                Estado = reader.GetBoolean(5)
            });
        }

        return lista;
    }

    public async Task<Usuario?> ValidarLoginAsync(string login, string password)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            SELECT u.Cedula_Usuario, u.Nombre, u.Login, u.Cod_Rol, r.Nombre_Rol, u.Estado
            FROM TB_Usuarios u
            INNER JOIN TB_Roles r ON u.Cod_Rol = r.Cod_Rol
            WHERE u.Login = @Login AND u.Password = @Password AND u.Estado = 1";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Login", login);
        comando.Parameters.AddWithValue("@Password", password);

        using var reader = await comando.ExecuteReaderAsync();
        if (await reader.ReadAsync())
        {
            return new Usuario
            {
                Cedula_Usuario = reader.GetString(0),
                Nombre = reader.GetString(1),
                Login = reader.GetString(2),
                Cod_Rol = reader.GetInt32(3),
                Nombre_Rol = reader.GetString(4),
                Estado = reader.GetBoolean(5)
            };
        }

        return null;
    }
}
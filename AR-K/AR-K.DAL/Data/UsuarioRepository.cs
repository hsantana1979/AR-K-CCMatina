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
            ORDER BY u.Nombre";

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

    public async Task CrearAsync(Usuario usuario)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            INSERT INTO TB_Usuarios (Cedula_Usuario, Nombre, Login, Password, Cod_Rol, Estado)
            VALUES (@Cedula, @Nombre, @Login, @Password, @CodRol, @Estado)";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Cedula", usuario.Cedula_Usuario);
        comando.Parameters.AddWithValue("@Nombre", usuario.Nombre);
        comando.Parameters.AddWithValue("@Login", usuario.Login);
        comando.Parameters.AddWithValue("@Password", usuario.Password ?? string.Empty);
        comando.Parameters.AddWithValue("@CodRol", usuario.Cod_Rol);
        comando.Parameters.AddWithValue("@Estado", usuario.Estado);

        await comando.ExecuteNonQueryAsync();
    }

    public async Task ActualizarAsync(Usuario usuario)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var actualizarPassword = !string.IsNullOrWhiteSpace(usuario.Password);
        var query = actualizarPassword
            ? @"UPDATE TB_Usuarios
                SET Nombre = @Nombre, Login = @Login, Password = @Password, Cod_Rol = @CodRol, Estado = @Estado
                WHERE Cedula_Usuario = @Cedula"
            : @"UPDATE TB_Usuarios
                SET Nombre = @Nombre, Login = @Login, Cod_Rol = @CodRol, Estado = @Estado
                WHERE Cedula_Usuario = @Cedula";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Cedula", usuario.Cedula_Usuario);
        comando.Parameters.AddWithValue("@Nombre", usuario.Nombre);
        comando.Parameters.AddWithValue("@Login", usuario.Login);
        comando.Parameters.AddWithValue("@CodRol", usuario.Cod_Rol);
        comando.Parameters.AddWithValue("@Estado", usuario.Estado);
        if (actualizarPassword)
            comando.Parameters.AddWithValue("@Password", usuario.Password!);

        await comando.ExecuteNonQueryAsync();
    }

    public async Task CambiarEstadoAsync(string cedula, bool estado)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = "UPDATE TB_Usuarios SET Estado = @Estado WHERE Cedula_Usuario = @Cedula";
        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Cedula", cedula);
        comando.Parameters.AddWithValue("@Estado", estado);

        await comando.ExecuteNonQueryAsync();
    }
}
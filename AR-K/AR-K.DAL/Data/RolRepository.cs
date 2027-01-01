using System.Data;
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

        var query = "SELECT Cod_Rol, Nombre_Rol, Descripcion, Estado FROM TB_Roles ORDER BY Cod_Rol";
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

    public async Task CrearAsync(Rol rol)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            INSERT INTO TB_Roles (Nombre_Rol, Descripcion, Estado)
            VALUES (@Nombre, @Descripcion, @Estado)";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@Nombre", rol.Nombre_Rol);
        comando.Parameters.AddWithValue("@Descripcion", (object?)rol.Descripcion ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Estado", rol.Estado);

        await comando.ExecuteNonQueryAsync();
    }

    public async Task ActualizarAsync(Rol rol)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            UPDATE TB_Roles
            SET Nombre_Rol = @Nombre, Descripcion = @Descripcion, Estado = @Estado
            WHERE Cod_Rol = @CodRol";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@CodRol", rol.Cod_Rol);
        comando.Parameters.AddWithValue("@Nombre", rol.Nombre_Rol);
        comando.Parameters.AddWithValue("@Descripcion", (object?)rol.Descripcion ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Estado", rol.Estado);

        await comando.ExecuteNonQueryAsync();
    }

    public async Task CambiarEstadoAsync(int codRol, bool estado)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = "UPDATE TB_Roles SET Estado = @Estado WHERE Cod_Rol = @CodRol";
        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@CodRol", codRol);
        comando.Parameters.AddWithValue("@Estado", estado);

        await comando.ExecuteNonQueryAsync();
    }

    public async Task<List<string>> ObtenerModulosPorRolAsync(int codRol)
    {
        var modulos = new List<string>();
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = "SELECT Modulo FROM dbo.TB_Rol_Modulos WHERE Cod_Rol = @CodRol ORDER BY Modulo";
        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@CodRol", codRol);

        using var reader = await comando.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            modulos.Add(reader.GetString(0));
        }

        return modulos;
    }

    public async Task GuardarModulosAsync(int codRol, List<string> modulos)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var modulosTexto = string.Join(",", modulos ?? new List<string>());

        using var comando = new SqlCommand("dbo.SP_GuardarPermisosRol", conexion)
        {
            CommandType = CommandType.StoredProcedure
        };
        comando.Parameters.AddWithValue("@Cod_Rol", codRol);
        comando.Parameters.AddWithValue("@Modulos", modulosTexto);

        await comando.ExecuteNonQueryAsync();
    }
}
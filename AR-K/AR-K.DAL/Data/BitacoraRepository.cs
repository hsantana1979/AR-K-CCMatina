using Microsoft.Data.SqlClient;
using AR_K.DAL.Models;

namespace AR_K.DAL.Data;

public class BitacoraRepository
{
    private readonly string _cadenaSql;

    public BitacoraRepository(string cadenaSql)
    {
        _cadenaSql = cadenaSql;
    }

    public async Task<List<Bitacora>> ListarAsync(
        string? tipo = null,
        string? cedulaUsuario = null,
        string? tabla = null,
        string? accion = null,
        DateTime? fechaInicio = null,
        DateTime? fechaFin = null)
    {
        var lista = new List<Bitacora>();
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var filtroTipo = tipo?.ToLower() switch
        {
            "accesos" => "AND b.Accion IN ('LOGIN', 'LOGOUT', 'LOGIN_FALLIDO')",
            "movimientos" => "AND (b.Accion IS NULL OR b.Accion NOT IN ('LOGIN', 'LOGOUT', 'LOGIN_FALLIDO'))",
            _ => string.Empty
        };

        var query = $@"
            SELECT b.Cod_Bit_Mov,
                   b.Cedula_Usuario,
                   u.Nombre AS Nombre_Usuario,
                   b.Fecha_Mov,
                   b.Accion,
                   b.Tabla,
                   b.Direccion_IP,
                   b.Detalle
            FROM dbo.TB_Bitacora b
            LEFT JOIN dbo.TB_Usuarios u ON b.Cedula_Usuario = u.Cedula_Usuario
            WHERE (@CedulaUsuario IS NULL OR b.Cedula_Usuario = @CedulaUsuario)
              AND (@Tabla IS NULL OR b.Tabla = @Tabla)
              AND (@Accion IS NULL OR b.Accion = @Accion)
              AND (@FechaInicio IS NULL OR CAST(b.Fecha_Mov AS DATE) >= CAST(@FechaInicio AS DATE))
              AND (@FechaFin IS NULL OR CAST(b.Fecha_Mov AS DATE) <= CAST(@FechaFin AS DATE))
              {filtroTipo}
            ORDER BY b.Fecha_Mov DESC, b.Cod_Bit_Mov DESC";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@CedulaUsuario", (object?)cedulaUsuario ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Tabla", (object?)tabla ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Accion", (object?)accion ?? DBNull.Value);
        comando.Parameters.AddWithValue("@FechaInicio", (object?)fechaInicio ?? DBNull.Value);
        comando.Parameters.AddWithValue("@FechaFin", (object?)fechaFin ?? DBNull.Value);

        using var reader = await comando.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            lista.Add(new Bitacora
            {
                Cod_Bit_Mov = reader.GetInt32(0),
                Cedula_Usuario = reader.IsDBNull(1) ? string.Empty : reader.GetString(1),
                Nombre_Usuario = reader.IsDBNull(2) ? "No identificado" : reader.GetString(2),
                Fecha_Mov = reader.GetDateTime(3),
                Accion = reader.IsDBNull(4) ? null : reader.GetString(4),
                Tabla = reader.IsDBNull(5) ? null : reader.GetString(5),
                Direccion_IP = reader.IsDBNull(6) ? null : reader.GetString(6),
                Detalle = reader.IsDBNull(7) ? null : reader.GetString(7)
            });
        }

        return lista;
    }

    public async Task RegistrarAsync(string? cedulaUsuario, string accion, string tabla, string? direccionIp, string detalle)
    {
        using var conexion = new SqlConnection(_cadenaSql);
        await conexion.OpenAsync();

        var query = @"
            INSERT INTO dbo.TB_Bitacora (Cedula_Usuario, Fecha_Mov, Accion, Tabla, Direccion_IP, Detalle)
            VALUES (@CedulaUsuario, GETDATE(), @Accion, @Tabla, @DireccionIP, @Detalle)";

        using var comando = new SqlCommand(query, conexion);
        comando.Parameters.AddWithValue("@CedulaUsuario", (object?)cedulaUsuario ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Accion", accion);
        comando.Parameters.AddWithValue("@Tabla", tabla);
        comando.Parameters.AddWithValue("@DireccionIP", (object?)direccionIp ?? DBNull.Value);
        comando.Parameters.AddWithValue("@Detalle", detalle);

        await comando.ExecuteNonQueryAsync();
    }
}
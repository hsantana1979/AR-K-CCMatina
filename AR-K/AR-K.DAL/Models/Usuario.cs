namespace AR_K.DAL.Models;

public class Usuario
{
    public string Cedula_Usuario { get; set; } = string.Empty;
    public string Nombre { get; set; } = string.Empty;
    public string Login { get; set; } = string.Empty;
    public string? Password { get; set; }
    public int Cod_Rol { get; set; }
    public string? Nombre_Rol { get; set; }
    public bool Estado { get; set; }
}

public class LoginRequest
{
    public string Login { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
}
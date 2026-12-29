namespace AR_K.UI.Services;

public class SesionService
{
    public string? Cedula { get; private set; }
    public string? Nombre { get; private set; }
    public string? Login { get; private set; }
    public string? Rol { get; private set; }
    public bool EstaAutenticado => !string.IsNullOrEmpty(Login);

    public event Action? OnChange;

    public void IniciarSesion(string cedula, string nombre, string login, string rol)
    {
        Cedula = cedula;
        Nombre = nombre;
        Login = login;
        Rol = rol;
        OnChange?.Invoke();
    }

    public void CerrarSesion()
    {
        Cedula = null;
        Nombre = null;
        Login = null;
        Rol = null;
        OnChange?.Invoke();
    }
}
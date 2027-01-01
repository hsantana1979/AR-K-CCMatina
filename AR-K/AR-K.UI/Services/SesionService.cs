namespace AR_K.UI.Services;

public class SesionService
{
    public string? Cedula { get; private set; }
    public string? Nombre { get; private set; }
    public string? Login { get; private set; }
    public string? Rol { get; private set; }
    public List<string> ModulosPermitidos { get; private set; } = new();
    public bool EstaAutenticado => !string.IsNullOrEmpty(Login);

    public event Action? OnChange;

    public void IniciarSesion(string cedula, string nombre, string login, string rol, List<string>? modulos = null)
    {
        Cedula = cedula;
        Nombre = nombre;
        Login = login;
        Rol = rol;
        ModulosPermitidos = modulos ?? new List<string>();
        OnChange?.Invoke();
    }

    public bool TieneAcceso(string modulo)
    {
        if (!EstaAutenticado)
            return false;

        return ModulosPermitidos.Any(m =>
            string.Equals(m.Trim(), modulo.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public void CerrarSesion()
    {
        Cedula = null;
        Nombre = null;
        Login = null;
        Rol = null;
        ModulosPermitidos = new List<string>();
        OnChange?.Invoke();
    }
}
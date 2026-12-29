using AR_K.DAL.Data;
using AR_K.DAL.Models;

namespace AR_K.BLL.Services;

public class UsuarioService
{
    private readonly UsuarioRepository _usuarioRepository;

    public UsuarioService(UsuarioRepository usuarioRepository)
    {
        _usuarioRepository = usuarioRepository;
    }

    public async Task<List<Usuario>> ObtenerUsuariosAsync()
    {
        return await _usuarioRepository.ListarAsync();
    }

    public async Task<Usuario?> IniciarSesionAsync(string login, string password)
    {
        if (string.IsNullOrWhiteSpace(login) || string.IsNullOrWhiteSpace(password))
            return null;

        return await _usuarioRepository.ValidarLoginAsync(login, password);
    }

    public async Task CrearUsuarioAsync(Usuario usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario.Cedula_Usuario) ||
            string.IsNullOrWhiteSpace(usuario.Nombre) ||
            string.IsNullOrWhiteSpace(usuario.Login) ||
            string.IsNullOrWhiteSpace(usuario.Password))
        {
            throw new ArgumentException("Todos los campos obligatorios deben completarse.");
        }

        usuario.Estado = true;
        await _usuarioRepository.CrearAsync(usuario);
    }

    public async Task ActualizarUsuarioAsync(Usuario usuario)
    {
        if (string.IsNullOrWhiteSpace(usuario.Cedula_Usuario) ||
            string.IsNullOrWhiteSpace(usuario.Nombre) ||
            string.IsNullOrWhiteSpace(usuario.Login))
        {
            throw new ArgumentException("Cédula, nombre y usuario son obligatorios.");
        }

        await _usuarioRepository.ActualizarAsync(usuario);
    }

    public async Task CambiarEstadoUsuarioAsync(string cedula, bool estado)
    {
        await _usuarioRepository.CambiarEstadoAsync(cedula, estado);
    }
}
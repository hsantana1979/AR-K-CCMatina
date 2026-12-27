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
}
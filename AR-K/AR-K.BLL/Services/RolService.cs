using AR_K.DAL.Data;
using AR_K.DAL.Models;

namespace AR_K.BLL.Services;

public class RolService
{
    private readonly RolRepository _rolRepository;

    public RolService(string cadenaSql)
    {
        _rolRepository = new RolRepository(cadenaSql);
    }

    public async Task<List<Rol>> ListarRolesAsync()
    {
        return await _rolRepository.ListarAsync();
    }

    public async Task CrearRolAsync(Rol rol)
    {
        if (string.IsNullOrWhiteSpace(rol.Nombre_Rol))
            throw new ArgumentException("El nombre del rol es obligatorio.");

        rol.Estado = true;
        await _rolRepository.CrearAsync(rol);
    }

    public async Task ActualizarRolAsync(Rol rol)
    {
        if (rol.Cod_Rol <= 0 || string.IsNullOrWhiteSpace(rol.Nombre_Rol))
            throw new ArgumentException("Código y nombre del rol son obligatorios.");

        await _rolRepository.ActualizarAsync(rol);
    }

    public async Task CambiarEstadoRolAsync(int codRol, bool estado)
    {
        await _rolRepository.CambiarEstadoAsync(codRol, estado);
    }
}
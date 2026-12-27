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
}
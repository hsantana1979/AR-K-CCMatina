using AR_K.DAL.Data;
using AR_K.DAL.Models;

namespace AR_K.BLL.Services;

public class MiembroService
{
    private readonly MiembroRepository _miembroRepository;

    public MiembroService(MiembroRepository miembroRepository)
    {
        _miembroRepository = miembroRepository;
    }

    public Task<List<Miembro>> ObtenerMiembrosAsync() => _miembroRepository.ListarAsync();

    public Task<bool> CrearMiembroAsync(Miembro miembro) => _miembroRepository.InsertarAsync(miembro);

    public Task<bool> ActualizarMiembroAsync(Miembro miembro) => _miembroRepository.ActualizarAsync(miembro);

    public Task<bool> EliminarMiembroAsync(string cedula) => _miembroRepository.EliminarAsync(cedula);
}
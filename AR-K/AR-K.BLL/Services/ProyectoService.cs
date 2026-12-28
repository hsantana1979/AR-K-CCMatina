using AR_K.DAL.Data;
using AR_K.DAL.Models;

namespace AR_K.BLL.Services;

public class ProyectoService
{
    private readonly ProyectoRepository _proyectoRepository;

    public ProyectoService(ProyectoRepository proyectoRepository)
    {
        _proyectoRepository = proyectoRepository;
    }

    public Task<List<Proyecto>> ObtenerProyectosAsync() => _proyectoRepository.ListarAsync();

    public Task<bool> CrearProyectoAsync(Proyecto proyecto) => _proyectoRepository.InsertarAsync(proyecto);

    public Task<bool> ActualizarProyectoAsync(Proyecto proyecto) => _proyectoRepository.ActualizarAsync(proyecto);

    public Task<bool> EliminarProyectoAsync(int codProyecto) => _proyectoRepository.EliminarAsync(codProyecto);
}
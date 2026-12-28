using AR_K.DAL.Data;
using AR_K.DAL.Models;

namespace AR_K.BLL.Services;

public class TipoVentaService
{
    private readonly TipoVentaRepository _tipoVentaRepository;

    public TipoVentaService(TipoVentaRepository tipoVentaRepository)
    {
        _tipoVentaRepository = tipoVentaRepository;
    }

    public Task<List<TipoVenta>> ObtenerTiposVentaAsync() => _tipoVentaRepository.ListarAsync();
    public Task<bool> CrearTipoVentaAsync(TipoVenta tipoVenta) => _tipoVentaRepository.InsertarAsync(tipoVenta);
    public Task<bool> ActualizarTipoVentaAsync(TipoVenta tipoVenta) => _tipoVentaRepository.ActualizarAsync(tipoVenta);
    public Task<bool> EliminarTipoVentaAsync(int idTipoVenta) => _tipoVentaRepository.EliminarAsync(idTipoVenta);
}
using AR_K.DAL.Data;
using AR_K.DAL.Models;

namespace AR_K.BLL.Services;

public class BitacoraService
{
    private readonly BitacoraRepository _bitacoraRepository;

    public BitacoraService(BitacoraRepository bitacoraRepository)
    {
        _bitacoraRepository = bitacoraRepository;
    }

    public Task<List<Bitacora>> ObtenerBitacoraAsync(
        string? tipo = null,
        string? cedulaUsuario = null,
        string? tabla = null,
        string? accion = null,
        DateTime? fechaInicio = null,
        DateTime? fechaFin = null)
    {
        if (fechaInicio.HasValue && fechaFin.HasValue && fechaInicio.Value.Date > fechaFin.Value.Date)
            throw new ArgumentException("La fecha de inicio no puede ser mayor que la fecha fin.");

        return _bitacoraRepository.ListarAsync(tipo, cedulaUsuario, tabla, accion, fechaInicio, fechaFin);
    }
}
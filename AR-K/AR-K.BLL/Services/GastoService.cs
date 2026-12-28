using Microsoft.Data.SqlClient;
using AR_K.DAL.Data;
using AR_K.DAL.Models;

namespace AR_K.BLL.Services;

public class GastoService
{
    private readonly GastoRepository _gastoRepository;

    public GastoService(GastoRepository gastoRepository)
    {
        _gastoRepository = gastoRepository;
    }

    public Task<List<Gasto>> ObtenerGastosAsync(string? tipo = null)
        => _gastoRepository.ListarAsync(tipo);

    public async Task<(bool Ok, string Mensaje)> RegistrarGastoAsync(Gasto gasto)
    {
        if (gasto.Id_Categoria <= 0)
            return (false, "Debe seleccionar una categoría de gasto.");

        if (gasto.Monto <= 0)
            return (false, "El monto debe ser mayor a cero.");

        if (gasto.Fecha.Date > DateTime.Today)
            return (false, "No se permiten fechas futuras.");

        try
        {
            await _gastoRepository.RegistrarAsync(gasto);
            return (true, "Egreso registrado correctamente.");
        }
        catch (SqlException ex)
        {
            return (false, ex.Message);
        }
    }
}
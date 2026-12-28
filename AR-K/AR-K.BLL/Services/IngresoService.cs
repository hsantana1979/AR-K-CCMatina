using AR_K.DAL.Data;
using AR_K.DAL.Models;

namespace AR_K.BLL.Services;

public class IngresoService
{
    private readonly IngresoRepository _ingresoRepository;

    public IngresoService(IngresoRepository ingresoRepository)
    {
        _ingresoRepository = ingresoRepository;
    }

    public Task<List<Ingreso>> ObtenerIngresosAsync(string? tipoIngreso = null)
        => _ingresoRepository.ListarAsync(tipoIngreso);

    public async Task<(bool Ok, string Mensaje)> RegistrarIngresoAsync(Ingreso ingreso)
    {
        if (ingreso.Monto <= 0)
            return (false, "El monto debe ser mayor a cero.");

        if (ingreso.Fecha.Date > DateTime.Today)
            return (false, "No se permiten fechas futuras.");

        if (string.IsNullOrWhiteSpace(ingreso.Tipo_Ingreso))
            return (false, "Debe especificar el tipo de ingreso.");

        await _ingresoRepository.RegistrarAsync(ingreso);
        return (true, $"{ingreso.Tipo_Ingreso} registrado correctamente.");
    }
}
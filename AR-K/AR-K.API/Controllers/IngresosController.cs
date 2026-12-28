using Microsoft.AspNetCore.Mvc;
using AR_K.BLL.Services;
using AR_K.DAL.Models;

namespace AR_K.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class IngresosController : ControllerBase
{
    private readonly IngresoService _ingresoService;

    public IngresosController(IngresoService ingresoService)
    {
        _ingresoService = ingresoService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? tipo = null)
    {
        var lista = await _ingresoService.ObtenerIngresosAsync(tipo);
        return Ok(lista);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Ingreso ingreso)
    {
        // Toma la IP del cliente para la bitácora si no viene definida
        ingreso.Direccion_IP ??= HttpContext.Connection.RemoteIpAddress?.ToString();

        var resultado = await _ingresoService.RegistrarIngresoAsync(ingreso);
        if (!resultado.Ok)
            return BadRequest(new { mensaje = resultado.Mensaje });

        return Ok(new { mensaje = resultado.Mensaje });
    }
}
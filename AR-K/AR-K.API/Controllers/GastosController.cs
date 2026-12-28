using Microsoft.AspNetCore.Mvc;
using AR_K.BLL.Services;
using AR_K.DAL.Models;

namespace AR_K.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class GastosController : ControllerBase
{
    private readonly GastoService _gastoService;

    public GastosController(GastoService gastoService)
    {
        _gastoService = gastoService;
    }

    [HttpGet]
    public async Task<IActionResult> Get([FromQuery] string? tipo = null)
    {
        var lista = await _gastoService.ObtenerGastosAsync(tipo);
        return Ok(lista);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Gasto gasto)
    {
        gasto.Direccion_IP ??= HttpContext.Connection.RemoteIpAddress?.ToString();

        var resultado = await _gastoService.RegistrarGastoAsync(gasto);
        if (!resultado.Ok)
            return BadRequest(new { mensaje = resultado.Mensaje });

        return Ok(new { mensaje = resultado.Mensaje });
    }
}
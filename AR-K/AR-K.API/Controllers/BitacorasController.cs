using Microsoft.AspNetCore.Mvc;
using AR_K.BLL.Services;

namespace AR_K.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class BitacorasController : ControllerBase
{
    private readonly BitacoraService _bitacoraService;

    public BitacorasController(BitacoraService bitacoraService)
    {
        _bitacoraService = bitacoraService;
    }

    [HttpGet]
    public async Task<IActionResult> Get(
        [FromQuery] string? tipo = null,
        [FromQuery] string? cedulaUsuario = null,
        [FromQuery] string? tabla = null,
        [FromQuery] string? accion = null,
        [FromQuery] DateTime? fechaInicio = null,
        [FromQuery] DateTime? fechaFin = null)
    {
        try
        {
            var lista = await _bitacoraService.ObtenerBitacoraAsync(
                tipo, cedulaUsuario, tabla, accion, fechaInicio, fechaFin);
            return Ok(lista);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }
}
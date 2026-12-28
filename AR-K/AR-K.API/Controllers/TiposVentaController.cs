using Microsoft.AspNetCore.Mvc;
using AR_K.BLL.Services;
using AR_K.DAL.Models;

namespace AR_K.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TiposVentaController : ControllerBase
{
    private readonly TipoVentaService _tipoVentaService;

    public TiposVentaController(TipoVentaService tipoVentaService)
    {
        _tipoVentaService = tipoVentaService;
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _tipoVentaService.ObtenerTiposVentaAsync());

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] TipoVenta tipoVenta)
    {
        var creado = await _tipoVentaService.CrearTipoVentaAsync(tipoVenta);
        if (!creado) return BadRequest(new { mensaje = "No se pudo registrar el tipo de venta." });
        return Ok(new { mensaje = "Tipo de venta registrado correctamente." });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] TipoVenta tipoVenta)
    {
        tipoVenta.Id_TipoVenta = id;
        var actualizado = await _tipoVentaService.ActualizarTipoVentaAsync(tipoVenta);
        if (!actualizado) return NotFound(new { mensaje = "Tipo de venta no encontrado." });
        return Ok(new { mensaje = "Tipo de venta actualizado correctamente." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _tipoVentaService.EliminarTipoVentaAsync(id);
        if (!eliminado) return NotFound(new { mensaje = "Tipo de venta no encontrado." });
        return Ok(new { mensaje = "Tipo de venta eliminado correctamente." });
    }
}
using Microsoft.AspNetCore.Mvc;
using AR_K.BLL.Services;
using AR_K.DAL.Models;

namespace AR_K.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class MiembrosController : ControllerBase
{
    private readonly MiembroService _miembroService;

    public MiembrosController(MiembroService miembroService)
    {
        _miembroService = miembroService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var miembros = await _miembroService.ObtenerMiembrosAsync();
        return Ok(miembros);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Miembro miembro)
    {
        var creado = await _miembroService.CrearMiembroAsync(miembro);
        if (!creado) return BadRequest(new { mensaje = "No se pudo registrar el miembro." });
        return Ok(new { mensaje = "Miembro registrado correctamente." });
    }

    [HttpPut("{cedula}")]
    public async Task<IActionResult> Put(string cedula, [FromBody] Miembro miembro)
    {
        miembro.Cedula_Miembro = cedula;
        var actualizado = await _miembroService.ActualizarMiembroAsync(miembro);
        if (!actualizado) return NotFound(new { mensaje = "Miembro no encontrado." });
        return Ok(new { mensaje = "Miembro actualizado correctamente." });
    }

    [HttpDelete("{cedula}")]
    public async Task<IActionResult> Delete(string cedula)
    {
        var eliminado = await _miembroService.EliminarMiembroAsync(cedula);
        if (!eliminado) return NotFound(new { mensaje = "Miembro no encontrado." });
        return Ok(new { mensaje = "Miembro eliminado correctamente." });
    }
}
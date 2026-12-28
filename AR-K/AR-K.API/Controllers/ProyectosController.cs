using Microsoft.AspNetCore.Mvc;
using AR_K.BLL.Services;
using AR_K.DAL.Models;

namespace AR_K.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProyectosController : ControllerBase
{
    private readonly ProyectoService _proyectoService;

    public ProyectosController(ProyectoService proyectoService)
    {
        _proyectoService = proyectoService;
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var proyectos = await _proyectoService.ObtenerProyectosAsync();
        return Ok(proyectos);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Proyecto proyecto)
    {
        var creado = await _proyectoService.CrearProyectoAsync(proyecto);
        if (!creado) return BadRequest(new { mensaje = "No se pudo registrar el proyecto." });
        return Ok(new { mensaje = "Proyecto registrado correctamente." });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Proyecto proyecto)
    {
        proyecto.Cod_Proyecto = id;
        var actualizado = await _proyectoService.ActualizarProyectoAsync(proyecto);
        if (!actualizado) return NotFound(new { mensaje = "Proyecto no encontrado." });
        return Ok(new { mensaje = "Proyecto actualizado correctamente." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _proyectoService.EliminarProyectoAsync(id);
        if (!eliminado) return NotFound(new { mensaje = "Proyecto no encontrado." });
        return Ok(new { mensaje = "Proyecto eliminado correctamente." });
    }
}
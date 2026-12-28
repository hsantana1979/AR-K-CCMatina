using Microsoft.AspNetCore.Mvc;
using AR_K.BLL.Services;
using AR_K.DAL.Models;

namespace AR_K.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CategoriasController : ControllerBase
{
    private readonly CategoriaService _categoriaService;

    public CategoriasController(CategoriaService categoriaService)
    {
        _categoriaService = categoriaService;
    }

    [HttpGet]
    public async Task<IActionResult> Get() => Ok(await _categoriaService.ObtenerCategoriasAsync());

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Categoria categoria)
    {
        var creado = await _categoriaService.CrearCategoriaAsync(categoria);
        if (!creado) return BadRequest(new { mensaje = "No se pudo registrar la categoría." });
        return Ok(new { mensaje = "Categoría registrada correctamente." });
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> Put(int id, [FromBody] Categoria categoria)
    {
        categoria.Id_Categoria = id;
        var actualizado = await _categoriaService.ActualizarCategoriaAsync(categoria);
        if (!actualizado) return NotFound(new { mensaje = "Categoría no encontrada." });
        return Ok(new { mensaje = "Categoría actualizada correctamente." });
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> Delete(int id)
    {
        var eliminado = await _categoriaService.EliminarCategoriaAsync(id);
        if (!eliminado) return NotFound(new { mensaje = "Categoría no encontrada." });
        return Ok(new { mensaje = "Categoría eliminada correctamente." });
    }
}
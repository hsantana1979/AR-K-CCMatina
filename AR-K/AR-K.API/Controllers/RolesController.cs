using Microsoft.AspNetCore.Mvc;
using AR_K.BLL.Services;
using AR_K.DAL.Models;

namespace AR_K.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RolesController : ControllerBase
{
    private readonly RolService _rolService;

    public RolesController(IConfiguration configuration)
    {
        var cadenaSql = configuration.GetConnectionString("CadenaSQL")!;
        _rolService = new RolService(cadenaSql);
    }

    [HttpGet]
    public async Task<IActionResult> ObtenerRoles()
    {
        var roles = await _rolService.ListarRolesAsync();
        return Ok(roles);
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Rol rol)
    {
        try
        {
            await _rolService.CrearRolAsync(rol);
            return Ok(new { mensaje = "Rol creado correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{codRol:int}")]
    public async Task<IActionResult> Put(int codRol, [FromBody] Rol rol)
    {
        try
        {
            rol.Cod_Rol = codRol;
            await _rolService.ActualizarRolAsync(rol);
            return Ok(new { mensaje = "Rol actualizado correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{codRol:int}/estado")]
    public async Task<IActionResult> CambiarEstado(int codRol, [FromQuery] bool estado)
    {
        await _rolService.CambiarEstadoRolAsync(codRol, estado);
        return Ok(new { mensaje = estado ? "Rol activado." : "Rol deshabilitado." });
    }
}
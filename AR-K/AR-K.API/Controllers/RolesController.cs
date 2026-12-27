using Microsoft.AspNetCore.Mvc;
using AR_K.BLL.Services;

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
}
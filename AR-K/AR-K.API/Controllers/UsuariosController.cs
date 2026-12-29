using Microsoft.AspNetCore.Mvc;
using AR_K.BLL.Services;
using AR_K.DAL.Data;
using AR_K.DAL.Models;

namespace AR_K.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class UsuariosController : ControllerBase
{
    private readonly UsuarioService _usuarioService;

    public UsuariosController(UsuarioService usuarioService)
    {
        _usuarioService = usuarioService;
    }

    private string ObtenerIpCliente()
    {
        var forwardedFor = HttpContext.Request.Headers["X-Forwarded-For"].FirstOrDefault();
        return !string.IsNullOrWhiteSpace(forwardedFor)
            ? forwardedFor.Split(',')[0].Trim()
            : HttpContext.Connection.RemoteIpAddress?.ToString() ?? "Desconocida";
    }

    [HttpGet]
    public async Task<IActionResult> Get()
    {
        var usuarios = await _usuarioService.ObtenerUsuariosAsync();
        return Ok(usuarios);
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginRequest request, [FromServices] IConfiguration config)
    {
        var ip = ObtenerIpCliente();
        var bitacoraRepo = new BitacoraRepository(config.GetConnectionString("CadenaSQL")!);

        var usuario = await _usuarioService.IniciarSesionAsync(request.Login, request.Password);
        if (usuario == null)
        {
            await bitacoraRepo.RegistrarAsync(
                null,
                "LOGIN_FALLIDO",
                "TB_Usuarios",
                ip,
                $"Intento de inicio de sesión fallido para el usuario '{request.Login}'."
            );

            return Unauthorized(new { mensaje = "Usuario o contraseña incorrectos." });
        }

        await bitacoraRepo.RegistrarAsync(
            usuario.Cedula_Usuario,
            "LOGIN",
            "TB_Usuarios",
            ip,
            $"Inicio de sesión exitoso del usuario '{usuario.Login}' ({usuario.Nombre_Rol})."
        );

        return Ok(usuario);
    }

    [HttpPost("logout")]
    public async Task<IActionResult> Logout([FromBody] LogoutRequest request, [FromServices] IConfiguration config)
    {
        if (!string.IsNullOrWhiteSpace(request.Cedula_Usuario))
        {
            var ip = ObtenerIpCliente();
            var bitacoraRepo = new BitacoraRepository(config.GetConnectionString("CadenaSQL")!);

            await bitacoraRepo.RegistrarAsync(
                request.Cedula_Usuario,
                "LOGOUT",
                "TB_Usuarios",
                ip,
                $"Cierre de sesión del usuario '{request.Login}' ({request.Rol})."
            );
        }

        return Ok(new { mensaje = "Sesión cerrada correctamente." });
    }

    [HttpPost]
    public async Task<IActionResult> Post([FromBody] Usuario usuario)
    {
        try
        {
            await _usuarioService.CrearUsuarioAsync(usuario);
            return Ok(new { mensaje = "Usuario creado correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{cedula}")]
    public async Task<IActionResult> Put(string cedula, [FromBody] Usuario usuario)
    {
        try
        {
            usuario.Cedula_Usuario = cedula;
            await _usuarioService.ActualizarUsuarioAsync(usuario);
            return Ok(new { mensaje = "Usuario actualizado correctamente." });
        }
        catch (Exception ex)
        {
            return BadRequest(new { mensaje = ex.Message });
        }
    }

    [HttpPut("{cedula}/estado")]
    public async Task<IActionResult> CambiarEstado(string cedula, [FromQuery] bool estado)
    {
        await _usuarioService.CambiarEstadoUsuarioAsync(cedula, estado);
        return Ok(new { mensaje = estado ? "Usuario activado." : "Usuario deshabilitado." });
    }
}

public class LogoutRequest
{
    public string? Cedula_Usuario { get; set; }
    public string? Login { get; set; }
    public string? Rol { get; set; }
}
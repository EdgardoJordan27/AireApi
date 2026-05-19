using AireApi.Application.DTOs;
using AireApi.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace AireApi.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AuthController : ControllerBase
{
    private readonly IJwtService _jwtService;

    // En produccion las credenciales deben gestionarse con un sistema de identidad real.
    // Este controlador sirve como punto de entrada para obtener el token JWT.
    private static readonly Dictionary<string, (string Password, string Rol)> _usuarios = new()
    {
        ["admin"]  = ("Admin123!", "Administrador"),
        ["sensor"] = ("Sensor123!", "Operador")
    };

    public AuthController(IJwtService jwtService) => _jwtService = jwtService;

    /// <summary>
    /// Autentica un usuario y retorna un token JWT valido por 8 horas.
    /// </summary>
    [HttpPost("login")]
    [ProducesResponseType(typeof(TokenResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public IActionResult Login([FromBody] LoginDto dto)
    {
        if (!_usuarios.TryGetValue(dto.Usuario, out var datos) || datos.Password != dto.Password)
            return Unauthorized(new { mensaje = "Credenciales invalidas." });

        var token = _jwtService.GenerarToken(dto.Usuario, datos.Rol);
        return Ok(new TokenResponseDto(token, DateTime.UtcNow.AddHours(8)));
    }
}

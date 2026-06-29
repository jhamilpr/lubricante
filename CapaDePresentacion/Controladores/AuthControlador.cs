using BateriasLubricantesMartines.CapaDeNegocio.DTOs;
using BateriasLubricantesMartines.CapaDeNegocio.Servicios;
using Microsoft.AspNetCore.Mvc;

namespace BateriasLubricantesMartines.CapaDePresentacion.Controladores;

[ApiController]
[Route("api/Auth")]
public class AuthControlador : ControllerBase
{
    private readonly IAuthServicio _authServicio;

    public AuthControlador(IAuthServicio authServicio)
    {
        _authServicio = authServicio;
    }

    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginDto loginDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new AuthResponseDto { Exito = false, Mensaje = "Datos inválidos" });

        var resultado = await _authServicio.LoginAsync(loginDto);

        if (!resultado.Exito)
            return Unauthorized(resultado);

        return Ok(resultado);
    }

    [HttpPost("registro")]
    public async Task<IActionResult> Registro([FromBody] RegistroDto registroDto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new AuthResponseDto { Exito = false, Mensaje = "Datos inválidos" });

        var resultado = await _authServicio.RegistrarAsync(registroDto);

        if (!resultado.Exito)
            return Conflict(resultado);

        return Created(string.Empty, resultado);
    }
}

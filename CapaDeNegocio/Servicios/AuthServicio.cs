using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using BateriasLubricantesMartines.CapaDeDatos.Modelos;
using BateriasLubricantesMartines.CapaDeDatos.Repositorios;
using BateriasLubricantesMartines.CapaDeNegocio.DTOs;
using Microsoft.IdentityModel.Tokens;

namespace BateriasLubricantesMartines.CapaDeNegocio.Servicios;

public class AuthServicio : IAuthServicio
{
    private readonly IAuthRepositorio _authRepositorio;
    private readonly IConfiguration _config;

    public AuthServicio(IAuthRepositorio authRepositorio, IConfiguration config)
    {
        _authRepositorio = authRepositorio;
        _config = config;
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto loginDto)
    {
        var usuario = await _authRepositorio.ObtenerPorCorreoAsync(loginDto.Correo);

        if (usuario == null || !BCrypt.Net.BCrypt.Verify(loginDto.Clave, usuario.Clave))
        {
            return new AuthResponseDto
            {
                Exito = false,
                Mensaje = "Correo o contraseña incorrectos"
            };
        }

        return new AuthResponseDto
        {
            Exito = true,
            Mensaje = "Inicio de sesión exitoso",
            Token = GenerarToken(usuario),
            Usuario = MapearDto(usuario)
        };
    }

    public async Task<AuthResponseDto> RegistrarAsync(RegistroDto registroDto)
    {
        var existe = await _authRepositorio.ExisteCorreoAsync(registroDto.Correo);

        if (existe)
        {
            return new AuthResponseDto
            {
                Exito = false,
                Mensaje = "Ya existe una cuenta con ese correo"
            };
        }

        var nuevoUsuario = new Usuario
        {
            Nombres = registroDto.Nombres,
            Apellidos = registroDto.Apellidos,
            Correo = registroDto.Correo,
            Clave = BCrypt.Net.BCrypt.HashPassword(registroDto.Clave),
            Activo = true,
            FechaRegistro = DateTime.UtcNow
        };

        var usuarioCreado = await _authRepositorio.CrearUsuarioAsync(nuevoUsuario);

        return new AuthResponseDto
        {
            Exito = true,
            Mensaje = "Cuenta creada exitosamente",
            Token = GenerarToken(usuarioCreado),
            Usuario = MapearDto(usuarioCreado)
        };
    }

    private string GenerarToken(Usuario usuario)
    {
        var jwtKey = _config["Jwt:Key"] ?? throw new InvalidOperationException("Jwt:Key no configurada");
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
        var credenciales = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, usuario.IdUsuario.ToString()),
            new Claim(ClaimTypes.Email, usuario.Correo),
            new Claim(ClaimTypes.Name, $"{usuario.Nombres} {usuario.Apellidos}"),
            new Claim("idRol", usuario.IdRol?.ToString() ?? "")
        };

        var expiracion = int.Parse(_config["Jwt:ExpiresInHours"] ?? "24");

        var token = new JwtSecurityToken(
            issuer: _config["Jwt:Issuer"],
            audience: _config["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(expiracion),
            signingCredentials: credenciales
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }

    private static UsuarioDto MapearDto(Usuario u) => new()
    {
        IdUsuario = u.IdUsuario,
        IdRol = u.IdRol,
        Nombres = u.Nombres,
        Apellidos = u.Apellidos,
        Correo = u.Correo
    };
}

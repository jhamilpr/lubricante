using BateriasLubricantesMartines.CapaDeNegocio.DTOs;

namespace BateriasLubricantesMartines.CapaDeNegocio.Servicios;

public interface IAuthServicio
{
    Task<AuthResponseDto> LoginAsync(LoginDto loginDto);
    Task<AuthResponseDto> RegistrarAsync(RegistroDto registroDto);
}

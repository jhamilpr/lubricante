using BateriasLubricantesMartines.CapaDeDatos.Modelos;

namespace BateriasLubricantesMartines.CapaDeDatos.Repositorios;

public interface IAuthRepositorio
{
    Task<Usuario?> ObtenerPorCorreoAsync(string correo);
    Task<Usuario> CrearUsuarioAsync(Usuario usuario);
    Task<bool> ExisteCorreoAsync(string correo);
}

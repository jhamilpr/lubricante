using BateriasLubricantesMartines.CapaDeDatos.Modelos;

namespace BateriasLubricantesMartines.CapaDeDatos.Repositorios;

public class AuthRepositorio : IAuthRepositorio
{
    private readonly Supabase.Client _supabase;

    public AuthRepositorio(Supabase.Client supabase)
    {
        _supabase = supabase;
    }

    public async Task<Usuario?> ObtenerPorCorreoAsync(string correo)
    {
        var resultado = await _supabase
            .From<Usuario>()
            .Where(u => u.Correo == correo && u.Activo == true)
            .Single();

        return resultado;
    }

    public async Task<Usuario> CrearUsuarioAsync(Usuario usuario)
    {
        var resultado = await _supabase
            .From<Usuario>()
            .Insert(usuario);

        return resultado.Models.First();
    }

    public async Task<bool> ExisteCorreoAsync(string correo)
    {
        var resultado = await _supabase
            .From<Usuario>()
            .Where(u => u.Correo == correo)
            .Single();

        return resultado != null;
    }
}

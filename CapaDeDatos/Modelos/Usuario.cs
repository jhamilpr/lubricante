using Supabase.Postgrest.Attributes;
using Supabase.Postgrest.Models;

namespace BateriasLubricantesMartines.CapaDeDatos.Modelos;

// Tabla: USUARIO (PostgreSQL la almacena en minúsculas: "usuario")
[Table("usuario")]
public class Usuario : BaseModel
{
    [PrimaryKey("idusuario", false)]
    public int IdUsuario { get; set; }

    [Column("idrol")]
    public int? IdRol { get; set; }

    [Column("nombres")]
    public string Nombres { get; set; } = string.Empty;

    [Column("apellidos")]
    public string Apellidos { get; set; } = string.Empty;

    [Column("correo")]
    public string Correo { get; set; } = string.Empty;

    [Column("clave")]
    public string Clave { get; set; } = string.Empty;

    [Column("activo")]
    public bool Activo { get; set; } = true;

    [Column("fecharegistro")]
    public DateTime FechaRegistro { get; set; }
}

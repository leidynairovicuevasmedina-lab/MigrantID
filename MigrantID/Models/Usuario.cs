
using SQLite;

namespace MigrantID.Models;

[SQLite.Table("Usuarios")]
public class Usuario
{
    [PrimaryKey, AutoIncrement]
    public int IdUsuario { get; set; }

    public string Nombre { get; set; } = string.Empty;

    [Unique]
    public string Correo { get; set; } = string.Empty;

    public string Rol { get; set; } = "Usuario";

    public bool Activo { get; set; } = true;
}

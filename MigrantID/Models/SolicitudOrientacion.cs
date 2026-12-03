
using System;
using SQLite;

namespace MigrantID.Models;

[SQLite.Table("Solicitudes")]
public class SolicitudOrientacion
{
    [PrimaryKey, AutoIncrement]
    public int IdSolicitud { get; set; }

    public int IdUsuario { get; set; }

    public string Tema { get; set; } = string.Empty;

    public string Descripcion { get; set; } = string.Empty;

    public DateTime FechaSolicitud { get; set; }
        = DateTime.Now;

    public string Estado { get; set; } = "Pendiente";
}

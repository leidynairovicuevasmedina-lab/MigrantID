
using System;
using SQLite;

namespace MigrantID.Models;

[SQLite.Table("Verificaciones")]
public class Verificacion
{
    [PrimaryKey, AutoIncrement]
    public int IdVerificacion { get; set; }

    public int IdDocumento { get; set; }

    public DateTime FechaVerificacion { get; set; }
        = DateTime.Now;

    public string Resultado { get; set; } = "Pendiente";

    public string Observacion { get; set; } = string.Empty;
}

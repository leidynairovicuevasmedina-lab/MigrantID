
using System;
using SQLite;

namespace MigrantID.Models;

[SQLite.Table("Documentos")]
public class Documento
{
    [PrimaryKey, AutoIncrement]
    public int IdDocumento { get; set; }

    public string TipoDocumento { get; set; } = string.Empty;

    [Unique]
    public string NumeroDocumento { get; set; } = string.Empty;

    public string PaisEmision { get; set; } = string.Empty;

    public DateTime FechaEmision { get; set; }

    public DateTime FechaVencimiento { get; set; }

    public string Estado { get; set; } = "En revisión";

    [Ignore]
    public int DiasParaVencer =>
        (FechaVencimiento.Date - DateTime.Today).Days;

    [Ignore]
    public string AlertaVencimiento
    {
        get
        {
            if (DiasParaVencer < 0)
            {
                return "Documento vencido";
            }

            if (DiasParaVencer == 0)
            {
                return "Vence hoy";
            }

            if (DiasParaVencer <= 30)
            {
                return $"Próximo a vencer: {DiasParaVencer} días";
            }

            return $"Faltan {DiasParaVencer} días para vencer";
        }
    }
}

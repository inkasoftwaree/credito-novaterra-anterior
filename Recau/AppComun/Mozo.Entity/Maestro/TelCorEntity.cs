namespace Mozo.Entity.Maestro;

public class TelCorEntity : BaseEntity
{
    public int? CoTelCor { get; set; }
    public int? CoTipo { get; set; }
    public string NoTipo { get; set; }
    public int? CoClasificacion { get; set; }
    public string NoTelCor { get; set; }
    public int? CoPersona { get; set; }
    public int? FlWhatsapp { get; set; }
    public int? FlTelegram { get; set; }

    public int? CoOrigen { get; set; }
}
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/09/2021	Created
///</history>

namespace Mozo.Entity.Inventario;

public class LoteEntity : BaseEntity
{
    public int? CoLote { get; set; }
    public int? CoInventarioCab { get; set; }
    public string NoLote { get; set; }
    public string FeVencimiento { get; set; }
    public int? QtArticulo { get; set; }
}
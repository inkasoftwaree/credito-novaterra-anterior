///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10/04/2022	Created
///</history>

namespace Mozo.Entity.Empresa;

public class ImagenWebEntity : BaseEntity
{
    public int? CoImagenWeb { get; set; }
    public string NoImagenWeb { get; set; }
    public string TxDescripcion { get; set; }
    public int? NuAncho { get; set; }
    public int? NuLargo { get; set; }
}
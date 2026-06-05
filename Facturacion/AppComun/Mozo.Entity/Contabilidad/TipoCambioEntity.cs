///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15/10/2021	Created
///</history>

namespace Mozo.Entity.Contabilidad;

public partial class TipoCambioEntity : BaseEntity
{
    public int? CoTipoCambio { get; set; }
    public int? CoMoneda { get; set; }
    public string FeTipoCambio { get; set; }
    public string FeTipoCambioMes { get; set; }
    public decimal? SsTipoCambioCompra { get; set; }
    public decimal? SsTipoCambioVenta { get; set; }
    public int? FlAutomatico { get; set; }

}
public partial class TipoCambioEntity
{
    public string NoMoneda { get; set; }
    public string NoMonedaSigla { get; set; }
}
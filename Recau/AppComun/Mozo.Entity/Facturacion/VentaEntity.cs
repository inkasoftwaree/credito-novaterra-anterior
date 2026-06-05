
using Mozo.Entity.Contabilidad;
using Mozo.Entity.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/09/2021	Created
///</history>

namespace Mozo.Entity.Facturacion;

public partial class VentaEntity : BaseEntity
{
    public int? CoVenta { get; set; }
    public int? CoLocal { get; set; }
    public int? CoTipoDocumento { get; set; }
    public string NuSerie { get; set; }
    public int? NuDocumento { get; set; }
    public string FeVenta { get; set; }
    public string FeVencimiento { get; set; }
    public int? CoMoneda { get; set; }
    public int? CoTipoCambio { get; set; }
    public int? CoCliente { get; set; }
    public decimal? SsPrecio { get; set; }
    public decimal? SsImpuesto { get; set; }
    public decimal? SsDescuento { get; set; }
    public int? NuNotaSalida { get; set; }

    public int? CoModoPago { get; set; }
    public int? CoMedioPago { get; set; }

    public string TxDescripcion { get; set; }
    //public int? FlNotaSalida { get; set; }

}

public partial class VentaEntity
{
    public string NoModoPago { get; set; }
    public string NoMedioPago { get; set; }
    public string NoMoneda { get; set; }
    public string NoMonedaSigla { get; set; }

    public TipoCambioEntity TipoCambio { get; set; }
    public PersonaEntity Cliente { get; set; }
    public FilterEntity Filter { get; set; }



}
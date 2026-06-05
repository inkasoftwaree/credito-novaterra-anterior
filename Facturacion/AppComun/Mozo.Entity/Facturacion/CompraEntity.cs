
using Mozo.Entity.Contabilidad;
using Mozo.Entity.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	20/09/2021	Created
///</history>
namespace Mozo.Entity.Facturacion;

public partial class CompraEntity : BaseEntity
{
    public int? CoCompra { get; set; }
    public int? CoTipoDocumento { get; set; }
    public string NuSerie { get; set; }
    public string NuDocumento { get; set; }
    public string FeCompra { get; set; }
    public string FeVencimiento { get; set; }
    public int? CoMoneda { get; set; }
    public int? CoLocal { get; set; }
    public int? FlImpuestoIncluyePrecio { get; set; }
    public int? CoTipoCambio { get; set; }
    public int? CoProveedor { get; set; }
    public decimal? SsPrecio { get; set; }
    public decimal? SsImpuesto { get; set; }
    public decimal? SsDescuento { get; set; }
    public int? NuNotaEntrada { get; set; }
    public int? CoModoPago { get; set; }
    public int? CoMedioPago { get; set; }
    public string TxDescripcion { get; set; }


}
public partial class CompraEntity
{
    public string NoMoneda { get; set; }
    public string NoMonedaSigla { get; set; }
    public string NoModoPago { get; set; }
    public string NoMedioPago { get; set; }


    public TipoCambioEntity TipoCambio { get; set; }


    public PersonaEntity Proveedor { get; set; }
    public FilterEntity Filter { get; set; }






}
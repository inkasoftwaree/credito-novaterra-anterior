using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public partial class VentaBaseModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoProyecto")][Required(ErrorMessage = "Seleccione el Proyecto")] public int? CoProyecto { get; set; }
    [BasicAttr][JsonPropertyName("CoCredito")][Required(ErrorMessage = "Seleccione el Credito")] public int? CoCredito { get; set; }
    [BasicAttr][JsonPropertyName("CoVenta")] public int? CoVenta { get; set; }
    [BasicAttr][JsonPropertyName("CoCliente")] public int? CoCliente { get; set; }
    [JsonPropertyName("SsMonto")] public decimal? SsMonto { get; set; }
    [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }
    [JsonPropertyName("CoEtapa")] public int? CoEtapa { get; set; }
    [JsonPropertyName("CoNotaCredito")] public int? CoNotaCredito { get; set; }
    [BasicAttr][JsonPropertyName("CoTipoDocumentoTributario")] public int? CoTipoDocumentoTributario { get; set; }
    [JsonPropertyName("NuDocumento")][Required(ErrorMessage = "Ingrese número de Documento")] public int? NuDocumento { get; set; }
    [JsonPropertyName("CoCorrelativo")][Required(ErrorMessage = "Seleccione la Serie")] public int? CoCorrelativo { get; set; }
    [JsonPropertyName("FeDocumento")] public string? FeDocumento { get; set; }
}

/*Reporte*/
public partial class VentaBaseModel : BaseModel
{
    [JsonPropertyName("SsMontoDisponible")] public decimal? SsMontoDisponible { get; set; }
    [JsonPropertyName("NoTipoDocumentoTributario")] public string? NoTipoDocumentoTributario { get; set; }
    [JsonPropertyName("NoTipoDocumentoTributarioSigla")] public string? NoTipoDocumentoTributarioSigla { get; set; }

    [JsonPropertyName("NuSerie")] public string? NuSerie { get; set; }

    [JsonPropertyName("DocPago")] public DocPagoModel? DocPago { get; set; }
    [JsonPropertyName("Cliente")] public PersonaModel? Cliente { get; set; }
    [JsonPropertyName("CuotaVenta")] public CuotaVentaModel? CuotaVenta { get; set; }

    [JsonPropertyName("CoCuota")] public int? CoCuota { get; set; }
    [JsonPropertyName("CoCreditoRef")] public int? CoCreditoRef { get; set; }
    [JsonPropertyName("Filter")] public FilterModel? Filter { get; set; }

    [JsonPropertyName("CoVentaRef")] public int? CoVentaRef { get; set; }

    [JsonPropertyName("NoDocumento")]
    public string? NoDocumento
    {
        get
        {
            if (NuDocumento != null)
            {
                return NuSerie + "-" + NuDocumento.CerosIzquierda(8);
            }
            else { return null; }
        }
    }

    [JsonPropertyName("NoVenta")]
    public string? NoVenta
    {
        get
        {
            if (NuDocumento != null)
            {
                return NoDocumento.Text() + "_" + ("S/ " + SsMonto.NumFormatExcel(2)) + "_" + "F: " + FeDocumento.FechaHora();

            }
            else { return null; }

        }
    }
    [JsonPropertyName("NoVentaMonoSpace")]
    public string? NoVentaMonoSpace
    {
        get
        {
            if (NuDocumento != null)
            {
                return NoDocumento.Text(15, " ") + "_" + ("S/ " + SsMonto.NumFormatExcel(2)).TextDerecha(11, " ") + "_" + "F: " + FeDocumento.FechaHora();

            }
            else { return null; }

        }
    }
}

[Serializable]
public partial class VentaModel : VentaBaseModel
{
    [JsonPropertyName("NotaCredito")] public VentaModel? NotaCredito { get; set; }

    [JsonPropertyName("VentaReemplazo")] public VentaModel? VentaReemplazo { get; set; }

    [JsonPropertyName("VentaAnulada")] public VentaModel? VentaAnulada { get; set; }

    [JsonPropertyName("DocPagoLst")] public List<DocPagoModel> DocPagoLst { get; set; } = new();

    //private bool flNotaCredito;
    //[JsonPropertyName("FlNotaCredito")] public bool FlNotaCredito { get { return flNotaCredito; } 
    //    set { 
    //        flNotaCredito = value;
    //    } }
}






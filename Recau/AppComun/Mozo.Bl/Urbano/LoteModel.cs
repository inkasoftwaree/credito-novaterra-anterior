using System.Text.Json.Serialization;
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
public partial class LoteModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoProyecto")]
    public int? CoProyecto { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEtapa")]
    public int? CoEtapa { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCredito")]
    public int? CoCredito { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoLote")]
    public int? CoLote { get; set; }

    [JsonPropertyName("NoManzana")] public string? NoManzana { get; set; }
    [JsonPropertyName("NuLote")] public int? NuLote { get; set; }
    [JsonPropertyName("NuArea")] public decimal? NuArea { get; set; }
    [JsonPropertyName("NuAreaTechada")] public decimal? NuAreaTechada { get; set; }
    [JsonPropertyName("NuAreaLibre")] public decimal? NuAreaLibre { get; set; }
    [JsonPropertyName("SsCosto")] public decimal? SsCosto { get; set; }
    [JsonPropertyName("SsBono")] public decimal? SsBono { get; set; }
    [JsonPropertyName("NoProyecto")] public string? NoProyecto { get; set; }
    [JsonPropertyName("NoEtapa")] public string? NoEtapa { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuLoteIni")]
    public int? NuLoteIni { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuLoteFin")]
    public int? NuLoteFin { get; set; }

    [BasicAttr]
    [JsonPropertyName("FlRango")]
    public int? FlRango { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuMtFrente")]
    public decimal? NuMtFrente { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuMtDerecha")]
    public decimal? NuMtDerecha { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuMtIzquierda")]
    public decimal? NuMtIzquierda { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuMtFondo")]
    public decimal? NuMtFondo { get; set; }

    [BasicAttr]
    [JsonPropertyName("NuMtPerimetro")]
    public decimal? NuMtPerimetro { get; set; }


    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEtapaCosto")]
    public int? CoEtapaCosto { get; set; }

    [JsonPropertyName("FlCostoManual")] public int? FlCostoManual { get; set; }


}

public partial class LoteModel
{
    [JsonPropertyName("NoCaracteristica")] public string? NoCaracteristica { get; set; }
    [JsonPropertyName("NoColor")] public string? NoColor { get; set; }



    //[JsonPropertyName("DocBono")] public DocPagoModel DocBono { get; set; }
    //[JsonPropertyName("Bono")] public BonoModel Bono { get; set; }



    [JsonPropertyName("FlBono")] public int? FlBono { get; set; }
    [JsonPropertyName("FlVendido")] public int? FlVendido { get; set; }

}
using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	02/03/2022	Created
///</history>
namespace Mozo.Model.Urbano;

[Serializable]
public partial class DocPagoModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoProyecto")] public int? CoProyecto { get; set; }

    [BasicAttr][JsonPropertyName("CoDocPago")] public int? CoDocPago { get; set; }

    [BasicAttr][JsonPropertyName("CoTipoDocumento")] public int? CoTipoDocumento { get; set; }

    [JsonPropertyName("CoCredito")] public int? CoCredito { get; set; }
    [JsonPropertyName("FeOperacion")] public string? FeOperacion { get; set; }
    [JsonPropertyName("CoMedioPago")] public int? CoMedioPago { get; set; }

    [BasicAttr][JsonPropertyName("CoBanco")] public int? CoBanco { get; set; }
    [BasicAttr][JsonPropertyName("CoTipoPago")] public int? CoTipoPago { get; set; }

    [BasicAttr][JsonPropertyName("NuPagoInicial")] public int NuPagoInicial { get; set; }
    [BasicAttr][JsonPropertyName("NuPagoFinal")] public int NuPagoFinal { get; set; }

    [JsonPropertyName("NuOperacion")] public string? NuOperacion { get; set; }
    [JsonPropertyName("NuSubOperacion")] public string? NuSubOperacion { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoDocumentoTributario")]
    public int? CoDocumentoTributario { get; set; }

    [JsonPropertyName("FeDocumento")] public string? FeDocumento { get; set; }
    [JsonPropertyName("FeDocumentoCredito")] public string? FeDocumentoCredito { get; set; }

    
    [JsonPropertyName("NuDocumento")] public string? NuDocumento { get; set; }
    [JsonPropertyName("NuDocumentoCredito")] public string? NuDocumentoCredito { get; set; }

    
    [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }

    [JsonPropertyName("SsMonto")] public decimal? SsMonto { get; set; }

   
}

public partial class DocPagoModel
{
    [JsonPropertyName("NoMedioPago")] public string? NoMedioPago { get; set; }
    [JsonPropertyName("NoBanco")] public string? NoBanco { get; set; }
    [JsonPropertyName("NoTipoDocumentoTributario")] public string? NoTipoDocumentoTributario { get; set; }
    [JsonPropertyName("NoTipoPago")] public string? NoTipoPago { get; set; }
    public string? FeOperacion2 => FeOperacion.FechaHora();
     public string? FeDocumento2 => FeDocumento.FechaHora();
    public string? FeDocumentoCredito2 => FeDocumentoCredito.FechaHora();
    public string NoMensajePago
    {
        get
        {
            string tx = null;
            if (NuOperacion.NoNulo())
                tx = string.Concat(NoMedioPago, NoBanco.NoNulo() ? " del banco " + NoBanco + " operación " + NuOperacion : "", " de fecha ", FeOperacion.FechaHora(), ". ");

            if (NuDocumento.NoNulo())
                tx = string.Concat(tx, NoTipoDocumentoTributario, " ", NuDocumento, " de fecha ", FeDocumento.FechaHora(), ". ");

            if (TxDescripcion.NoNulo()) tx = string.Concat(tx, TxDescripcion);
            return tx;
        }
    }

    public string NoDocumento
    {
        get
        {
            string tx = null;
            if (NuDocumento.NoNulo())
                tx = string.Concat(NoTipoDocumentoTributario, " ", NuDocumento, " del ", FeDocumento.FechaHora());
            return tx;
        }
    }

    public string NoTipoPago2
    {
        get
        {
            string tx = null;
            if (NoTipoPago.NoNulo()) {

                if (NuPagoInicial > 0)
                {
                    if (NuPagoInicial != NuPagoFinal && NuPagoFinal > 0)
                    {
                        tx = string.Concat(NoTipoPago, " ", NuPagoInicial, " - ", NuPagoFinal);
                    }
                    else if (NuPagoFinal == 0)
                    {
                        tx = string.Concat(NoTipoPago, " ", NuPagoInicial);
                    }
                    else if (NuPagoInicial == NuPagoFinal  && NuPagoFinal > 0)
                    {
                        tx = string.Concat(NoTipoPago, " ", NuPagoInicial);
                    }
                    else 
                    {
                        tx = string.Concat(NoTipoPago);
                    }
                }
                else
                {
                    tx = string.Concat(NoTipoPago);
                } 

            }
            
            return tx;
        }
    }

}
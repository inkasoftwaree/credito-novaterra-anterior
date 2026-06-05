using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.Model.Condominio;

[Serializable]
public class PredioAlquilerModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoPredioAlquiler")]
    public int? CoPredioAlquiler { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEdificio")]
    public int? CoEdificio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPeriodo")]
    public int? CoPeriodo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoCondominio")]
    public int? CoCondominio { get; set; }

    [JsonPropertyName("NoCondominio")] public string NoCondominio { get; set; }
    [JsonPropertyName("NoEdificio")] public string NoEdificio { get; set; }

    [JsonPropertyName("NuPredio")] public string NuPredio { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoPredio")]
    public int? CoPredio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoInquilino")]
    public int? CoInquilino { get; set; }

    [JsonPropertyName("FeIniContrato")] public string FeIniContrato { get; set; }
    [JsonPropertyName("FeFinContrato")] public string FeFinContrato { get; set; }
    [JsonPropertyName("FeContrato")] public string FeContrato { get; set; }


    [JsonPropertyName("NoCompletoInquilino")]
    public string NoCompletoInquilino { get; set; }

    [JsonPropertyName("NoTipoDocumentoSiglaInquilino")]
    public string NoTipoDocumentoSiglaInquilino { get; set; }

    [JsonPropertyName("NuDocumentoInquilino")]
    public string NuDocumentoInquilino { get; set; }


    [JsonPropertyName("Archivo")] public ArchivoModel Archivo { get; set; }

    [JsonPropertyName("DeudaCol")] public List<DeudaModel> DeudaCol { get; set; }
}
using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	26/09/2022	Created
///</history>
namespace Mozo.Model.Empresa
{
    [Serializable()]
    public partial class ServicioCaracteristicaModel : BaseModel
    {

        [BasicAttr][JsonPropertyName("CoServicioCaracteristica")] public int? CoServicioCaracteristica { get; set; }
        [JsonPropertyName("CoServicio")] public int? CoServicio { get; set; }
        [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
        [JsonPropertyName("NoTitulo")] public string NoTitulo { get; set; }
        [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }

    }

    public partial class ServicioCaracteristicaModel
    {


    }
}
using System.Text.Json.Serialization;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2018	Created
///</history>
namespace Mozo.Model.ConfigModule;

[Serializable]
public class FacturacionConfigModel
{
    [JsonPropertyName("CoLocal")] public int? CoLocal { get; set; }
    [JsonPropertyName("NoLocal")] public string NoLocal { get; set; }
    // [JsonPropertyName("CoModuloUsuario")] public int? CoModuloUsuario { get; set; }
}
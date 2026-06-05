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
public class CreditoConfigModel
{
    [JsonPropertyName("CoProyecto")] public int? CoProyecto { get; set; }
}
using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Seguridad;

[Serializable]
public class ModuloModel : BaseModel
{
    public static readonly string ICON_DEFAULT_MODULO = "flaticon-layer";
    private string? _NoIcono;
    [JsonPropertyName("NoUrlWeb")] public string? NoUrlWeb { get; set; }
    [JsonPropertyName("NoUrlWebApi")] public string? NoUrlWebApi { get; set; }
    [JsonPropertyName("FlOnlyTypeMasterTable")] public int? FlOnlyTypeMasterTable { get; set; }

    [JsonPropertyName("NoIcono")]
    public string NoIcono
    {
        get => _NoIcono == null ? ICON_DEFAULT_MODULO : _NoIcono;
        set => _NoIcono = value;
    }

    //<img src="assets/media/svg/icons/Layout/Layout-4-blocks.svg"/>
    [JsonPropertyName("PerfilCol")] public IEnumerable<PerfilModel?>? PerfilCol { get; set; }
    [BasicAttr][JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
    [BasicAttr][JsonPropertyName("FlArea")] public int? FlArea { get; set; }
    [BasicAttr][JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
    [JsonPropertyName("NoArea")] public string? NoArea { get; set; }
    [JsonPropertyName("NoModuloDescripcion")] public string? NoModuloDescripcion { get; set; }
    [JsonPropertyName("CoEstReg2")] public bool CoEstReg2 { get; set; }
}
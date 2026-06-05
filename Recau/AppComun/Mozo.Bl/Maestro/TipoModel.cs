using Mozo.Comun.Helper.Enu;
using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

namespace Mozo.Model.Maestro;

[Serializable]
public partial class TipoModel : BaseModel
{
    public TipoModel(TipoSeleccionModel Tipo)
    {
        CoGrupo = Tipo.CoGrupo;
        CoModulo = Tipo.CoModulo;
        CoEmpresa = Tipo.CoEmpresa;
        Filter = new();
        Filter.CoGrupo = Tipo.CoGrupo;
        Filter.CoModulo = Tipo.CoModulo;
        Filter.CoEmpresa = Tipo.CoEmpresa;
        //CoEmpresa = Yo.CoEmpresa;
    }
    public TipoModel() { }

    [BasicAttr][JsonPropertyName("CoGrupo")] public int? CoGrupo { get; set; }
    [BasicAttr][JsonPropertyName("CoModulo")] public int? CoModulo { get; set; }
    [BasicAttr][JsonPropertyName("CoTipo")] public int? CoTipo { get; set; }
    [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }
    [BasicAttr][JsonPropertyName("NoTipo")] public string NoTipo { get; set; }
    [BasicAttr][JsonPropertyName("NoSigla")] public string NoSigla { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }
    [JsonPropertyName("NoValor")] public string NoValor { get; set; }
    [BasicAttr][JsonPropertyName("CoGrupoPadre")] public int? CoGrupoPadre { get; set; }

    [BasicAttr][JsonPropertyName("CoTipoPadre")] public int? CoTipoPadre { get; set; }
    [BasicAttr][JsonPropertyName("FlDefault")] public int? FlDefault { get; set; }
    [BasicAttr][JsonPropertyName("FlGeneral")] public int? FlGeneral { get; set; }
    [JsonPropertyName("NoIcono")] public string NoIcono { get; set; }
    [JsonPropertyName("NoColor")] public string NoColor { get; set; }
    [JsonPropertyName("NoComando")] public string NoComando { get; set; }


}

public partial class TipoModel : BaseModel
{
    [JsonPropertyName("NoGrupo")] public string NoGrupo { get; set; }
    [JsonPropertyName("NoGrupoPadre")] public string NoGrupoPadre { get; set; }
    [JsonPropertyName("NoTipoPadre")] public string NoTipoPadre { get; set; }
    [JsonPropertyName("NoModuloDescripcion")] public string NoModuloDescripcion { get; set; }
    [BasicAttr][JsonPropertyName("CoPersona")] public int? CoPersona { get; set; }
    [BasicAttr][JsonPropertyName("QtHijo")] public int? QtHijo { get; set; }

    [BasicAttr][JsonPropertyName("CoServicio")] public int? CoServicio { get; set; }
    [BasicAttr][JsonPropertyName("FlLoadChildren")] public bool FlLoadChildren { get; set; }
    [BasicAttr][JsonPropertyName("FlSiglaView")] public bool FlSiglaView { get; set; }

    [JsonPropertyName("Filter")] public FilterModel Filter { get; set; }

    /*Sub TIpo*/
    [BasicAttr][JsonPropertyName("CoSubGrupo")] public int? CoSubGrupo { get; set; }
    [BasicAttr][JsonPropertyName("CoSubTipo")] public int? CoSubTipo { get; set; }
    [JsonPropertyName("NoSubValor")] public string NoSubValor { get; set; }
    [JsonPropertyName("NoSubSigla")] public string NoSubSigla { get; set; }
    [JsonPropertyName("NuSubOrden")] public int? NuSubOrden { get; set; }
    [JsonPropertyName("NoSubTipo")] public string NoSubTipo { get; set; }

}

//
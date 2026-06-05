using Mozo.Comun.Helper.Enu;

namespace Mozo.Model.Maestro;

public class TipoSearchModel : ControlSearchBaseModel
{
    public TipoSearchModel(TipoSeleccionModel Tipo)
    {
        CoGrupo = Tipo.CoGrupo;
        CoModulo = Tipo.CoModulo;
        CoEmpresa = Tipo.CoEmpresa;
    }

    public TipoSearchModel()
    {
    }

    public bool FlLoadChildren { get; set; } = false;
    public bool FlSiglaView { get; set; } = false;


    public string Title { get; set; }
    public int? CoModulo { get; set; }
    public int? CoGrupo { get; set; }
}
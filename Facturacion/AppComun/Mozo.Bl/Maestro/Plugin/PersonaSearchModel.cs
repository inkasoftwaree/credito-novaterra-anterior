using Mozo.Comun.Helper.Enu;

namespace Mozo.Model.Maestro;

public class PersonaSearchModel : ControlSearchBaseModel
{
    public PersonaSearchModel(TipoSeleccionModel tipoPersona)
    {
        CoModulo = tipoPersona.CoModulo;
        CoTipoPersona = tipoPersona.CoTipoPersona;
        CoEmpresa = tipoPersona.CoEmpresa;
    }

    public PersonaSearchModel()
    {
    }


    public int? CoModulo { get; set; }
    public int? CoTipoPersona { get; set; }



    public int? CoTipoDocumento { get; set; } = EnuTipoGeneral.TipoDocumento.Ninguno;

    public string View { get; set; } = "GetById";
}
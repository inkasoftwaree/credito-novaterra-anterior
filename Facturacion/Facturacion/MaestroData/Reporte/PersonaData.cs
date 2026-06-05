using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.MaestroData.Reporte;
public class PersonaData : IDisposable
{
    BaseData access;
    public IEnumerable<PersonaModel> GetAll(PersonaModel c)
    {
        Parameter[] parm =  {
            new ("@CoEmpresa", c.Filter.CoEmpresa),
            new ("@CoModulo",  c.Filter.CoModulo),
            new ("@CoTipoPersona", c.Filter.CoTipoPersona),
            new ("@CoTipoDocumento", c.Filter.CoTipoDocumento),
            new ("@NoInputSearch", c.Filter.NoInputSearch),
            new ("@CoEstReg", c.Filter.CoEstReg)
        };

        IEnumerable<PersonaModel> r = access.ExecuteReader<PersonaModel>(
           "USP_PERSONA_RPT_SELALL"
        , ref parm
        );
        return r;


    }

    public PersonaData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Maestro);
    }
    public void Dispose() => access.Dispose();

}
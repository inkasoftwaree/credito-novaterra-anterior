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
namespace Mozo.MaestroData.Reporte
{
    public class AreaData : IDisposable
    {
        BaseData access;

        public IEnumerable<PersonaDescendienteModel> GetAll(PersonaDescendienteModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa ),
                  new Parameter("@CoPersonaPadre", c.CoPersonaPadre )
                };
            var result = access.ExecuteReader<PersonaDescendienteModel>(
            "USP_PERSONADESCENDIENTE_RPTALL"
            , ref parm
            );
            return result;
        }

        public AreaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Maestro);
        }
        public void Dispose() => access.Dispose();
    }
}
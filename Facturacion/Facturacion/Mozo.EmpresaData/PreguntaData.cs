using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.EmpresaData
{
    public class PreguntaData : IDisposable
    {
        BaseData access;
        public int Insert(PreguntaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoPregunta", c.CoPregunta ),
                 new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoPregunta", c.NoPregunta ),
                new Parameter("@NoRespuesta", c.NoRespuesta ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };

            var result = access.ExecuteScalar<int>(
            "USP_PREGUNTA_INSERT"
            , ref parm
            );
            return result;

        }

        public int Update(PreguntaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoPregunta", c.CoPregunta ),
                 new Parameter("@NuOrden", c.NuOrden ),
                new Parameter("@NoPregunta", c.NoPregunta ),
                new Parameter("@NoRespuesta", c.NoRespuesta ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
                };

            var result = access.ExecuteScalar<int>(
            "USP_PREGUNTA_UPDATE"
            , ref parm
            );
            return result;

        }

        public int UpdateState(PreguntaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoPregunta", c.CoPregunta ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
                };

            var result = access.ExecuteScalar<int>(
            "USP_PREGUNTA_UPDATESTATE"
            , ref parm
            );
            return result;
        }

        public int Delete(PreguntaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                    new Parameter("@CoPregunta", c.CoPregunta ),
                    new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                    };

            var result = access.ExecuteScalar<int>(
            "USP_PREGUNTA_DELETEBYID"
            , ref parm
            );
            return result;

        }

        public IEnumerable<PreguntaModel> GetAll(PreguntaModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa )
                };

            var result = access.ExecuteReader<PreguntaModel>(
            "USP_PREGUNTA_SELALL"
            , ref parm
            );
            return result;

        }

        public PreguntaModel GetById(PreguntaModel c)
        {
            var parm = new Parameter[] {
                    new Parameter("@CoEmpresa", c.CoEmpresa ),
                    new Parameter("@CoPregunta", c.CoPregunta )
                    };

            var result = access.ExecuteReader<PreguntaModel>(
            "USP_PREGUNTA_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return result;

        }

        public PreguntaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();

    }
}
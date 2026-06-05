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
    public class HorarioData : IDisposable
    {
        BaseData access;
        public int Insert(HorarioModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoHorario", c.CoHorario ),
                new Parameter("@CoDia", c.CoDia ),
                new Parameter("@HoInicio", c.HoInicio ),
                new Parameter("@HoFinal", c.HoFinal ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };

            var result = access.ExecuteScalar<int>(
            "USP_HORARIO_INSERT"
            , ref parm
            );
            return result;

        }

        public int Update(HorarioModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoHorario", c.CoHorario ),
                new Parameter("@CoDia", c.CoDia ),
                new Parameter("@HoInicio", c.HoInicio ),
                new Parameter("@HoFinal", c.HoFinal ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
                };

            var result = access.ExecuteScalar<int>(
            "USP_HORARIO_UPDATE"
            , ref parm
            );
            return result;

        }

        public int Delete(HorarioModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoHorario", c.CoHorario ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_HORARIO_DELETEBYID"
            , ref parm
            );
            return result;

        }

        public IEnumerable<HorarioModel> GetAll(HorarioModel c)
        {
            var parm = new Parameter[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa )
                };

            var result = access.ExecuteReader<HorarioModel>(
            "USP_HORARIO_SELALL"
            , ref parm
            );
            return result;

        }

        public HorarioModel GetById(HorarioModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoHorario", c.CoHorario )
            };

            var result = access.ExecuteReader<HorarioModel>(
            "USP_HORARIO_SELBYID"
            , ref parm
            ).FirstOrDefault();
            return result;

        }
        public HorarioData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Empresa);
        }
        public void Dispose() => access.Dispose();
    }
}
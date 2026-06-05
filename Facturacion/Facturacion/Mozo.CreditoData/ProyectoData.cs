using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.CreditoData
{

    public class ProyectoData : IDisposable
    {
        BaseData access;
        public int Insert(ProyectoModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoProyecto", c.CoProyecto ),
            new Parameter("@NoProyecto", c.NoProyecto ),
            new Parameter("@NoDireccion", c.NoDireccion ),
            new Parameter("@CoUbigeo", c.CoUbigeo ),
            new Parameter("@NuPartida", c.NuPartida ),
            new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_PROYECTO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ProyectoModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoProyecto", c.CoProyecto ),
            new Parameter("@NoProyecto", c.NoProyecto ),
            new Parameter("@NoDireccion", c.NoDireccion ),
            new Parameter("@CoUbigeo", c.CoUbigeo ),
            new Parameter("@NuPartida", c.NuPartida ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_PROYECTO_UPDATE"
            , ref parm
            );
            return result;
        }


        public int UpdateState(ProyectoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_PROYECTO_UPDATESTATE"
            , ref parm
            );
            return result;
        }

        public int UpdateFile(ProyectoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@NoArchivo", c.NoArchivo ),
                new Parameter("@NoExtension", c.NoExtension ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_PROYECTO_UPDATEFILE"
            , ref parm
            );
            return result;
        }

        public int Delete(ProyectoModel? c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_PROYECTO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ProyectoModel> GetAll(ProyectoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex)
            };
            var result = access.ExecuteReader<ProyectoModel>(
            "USP_PROYECTO_SELALL"
            , ref parm
            );
            return result;
        }


        public IEnumerable<ProyectoModel> GetAllActive(ProyectoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            var result = access.ExecuteReader<ProyectoModel>(
            "USP_PROYECTO_SELALLACTIVE"
            , ref parm
            );
            return result;
        }

        public ProyectoModel GetById(ProyectoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto )
            };
            try
            {
                var result = access.ExecuteReader<ProyectoModel>(
                "USP_PROYECTO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public ProyectoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();

    }
}
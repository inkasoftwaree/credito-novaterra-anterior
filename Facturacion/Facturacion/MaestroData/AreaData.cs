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
namespace Mozo.MaestroData
{
    public class AreaData : IDisposable
    {
        BaseData access;
        public int Insert(AreaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoArea", c.CoArea ),
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEntidad", c.CoEntidad ),
                new Parameter("@CoAreaPadre", c.CoAreaPadre ),
                new Parameter("@NoArea", c.NoArea ),
                new Parameter("@NoSigla", c.NoSigla ),
                new Parameter("@NoDireccion", c.NoDireccion ),
                new Parameter("@CoUbigeo", c.CoUbigeo ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_AREA_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(AreaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoArea", c.CoArea ),
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEntidad", c.CoEntidad ),
                new Parameter("@CoAreaPadre", c.CoAreaPadre ),
                new Parameter("@NoArea", c.NoArea ),
                new Parameter("@NoSigla", c.NoSigla ),
                 new Parameter("@NoDireccion", c.NoDireccion ),
                new Parameter("@CoUbigeo", c.CoUbigeo ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_AREA_UPDATE"
            , ref parm
            );
            return result;
        }


        public int UpdateState(AreaModel c)
        {
            Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoArea", c.CoArea),
                new ("@CoEstReg", c.CoEstReg ),
                new ("@CoUsuMod", c.CoUsuarioLogin )
            };


            int result = access.ExecuteScalar<int>(
            "USP_AREA_UPDATESTATE"
            , ref parm
            );
            return result;


        }
        public int Delete(AreaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArea", c.CoArea ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_AREA_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<AreaModel> GetAll(AreaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                 new ("@CoEntidad", c.CoEntidad),
                  new ("@NoArea", c.NoArea),
                new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex)
            };
            var result = access.ExecuteReader<AreaModel>(
            "USP_AREA_SELALL"
            , ref parm
            );
            return result;
        }

        public IEnumerable<AreaModel> GetAllActive(AreaModel c)
        {
            Parameter[] parm =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                   new ("@CoEntidad", c.CoEntidad),
                      new ("@NoArea", c.NoArea)
             };
            IEnumerable<AreaModel> r = access.ExecuteReader<AreaModel>(
            "USP_AREA_SELALLACTIVE"
            , ref parm
            );
            return r;


        }

        public AreaModel GetById(AreaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoArea", c.CoArea )
            };
            try
            {
                var result = access.ExecuteReader<AreaModel>(
                "USP_AREA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public AreaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Maestro);
        }
        public void Dispose() => access.Dispose();


    }
}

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
    public class CargoData : IDisposable
    {
        BaseData access;
        public int Insert(CargoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoCargo", c.CoCargo ),
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoEntidad", c.CoEntidad ),
                new Parameter("@NoCargo", c.NoCargo ),
                 new Parameter("@NoSigla", c.NoSigla ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
                };
            var result = access.ExecuteScalar<int>(
            "USP_CARGO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(CargoModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoCargo", c.CoCargo ),
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoEntidad", c.CoEntidad ),
            new Parameter("@NoCargo", c.NoCargo ),
               new Parameter("@NoSigla", c.NoSigla ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CARGO_UPDATE"
            , ref parm
            );
            return result;
        }
        public int UpdateState(CargoModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoCargo", c.CoCargo ),
            new Parameter("@CoEstReg", c.CoEstReg ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_CARGO_UPDATESTATE"
            , ref parm
            );
            return result;
        }

        public int Delete(CargoModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCargo", c.CoCargo ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
            var result = access.ExecuteScalar<int>(
            "USP_CARGO_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<CargoModel> GetAll(CargoModel c)
        {
            var parm = new Parameter[] {
                                   new Parameter("@CoEmpresa", c.CoEmpresa ),
                                   new Parameter("@CoEntidad", c.CoEntidad ),
new Parameter("@PageSize", c.PageSize),
new Parameter("@PageIndex", c.PageIndex)
};
            var result = access.ExecuteReader<CargoModel>(
            "USP_CARGO_SELALL"
            , ref parm
            );
            return result;
        }

        public IEnumerable<CargoModel> GetAllActive(CargoModel c)
        {
            var parm = new Parameter[] {
                                   new Parameter("@CoEmpresa", c.CoEmpresa ),
                                   new Parameter("@CoEntidad", c.CoEntidad ),
                                    new Parameter("@NoCargo", c.NoCargo )
            };
            var result = access.ExecuteReader<CargoModel>(
            "USP_CARGO_SELALLACTIVE"
            , ref parm
            );
            return result;
        }

        public CargoModel GetById(CargoModel c)
        {
            var parm = new Parameter[] {
                  new Parameter("@CoEmpresa", c.CoEmpresa ),
new Parameter("@CoCargo", c.CoCargo ),

};
            try
            {
                var result = access.ExecuteReader<CargoModel>(
                "USP_CARGO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public CargoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Maestro);
        }
        public void Dispose() => access.Dispose();

    }
}
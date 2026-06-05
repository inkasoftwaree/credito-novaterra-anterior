using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/12/2021	Created
///</history>
namespace Mozo.CreditoData
{
    public partial class ManzanaData : IDisposable
    {
        BaseData access;
        public int Insert(ManzanaModel c)
        {
            Parameter[] parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoProyecto", c.CoProyecto ),
            new Parameter("@CoEtapa", c.CoEtapa ),
            new Parameter("@CoManzana", c.CoManzana ),
            new Parameter("@CoTipoManzana", c.CoTipoManzana),
            new Parameter("@NoManzana", c.NoManzana ),
            new Parameter("@BlPlano", c.BlPlano ),
            new Parameter("@CoUsuCre", c.CoUsuarioLogin )
         };
            var result = access.ExecuteScalar<int>(
            "USP_MANZANA_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(ManzanaModel c)
        {
            Parameter[] parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoProyecto", c.CoProyecto ),
            new Parameter("@CoEtapa", c.CoEtapa ),
            new Parameter("@CoManzana", c.CoManzana),
            new Parameter("@CoTipoManzana", c.CoTipoManzana),
            new Parameter("@NoManzana", c.NoManzana ),
            new Parameter("@BlPlano", c.BlPlano ),
            new Parameter("@CoUsuMod", c.CoUsuarioLogin )
        };
            var result = access.ExecuteScalar<int>(
            "USP_MANZANA_UPDATE"
            , ref parm
            );
            return result;
        }


        public int UpdateState(ManzanaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoManzana", c.CoManzana ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_MANZANA_UPDATESTATE"
            , ref parm
            );
            return result;
        }
        public int Delete(ManzanaModel c)
        {
            Parameter[] parm = new Parameter[] {
               new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoManzana", c.CoManzana ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
                };
            var result = access.ExecuteScalar<int>(
            "USP_MANZANA_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ManzanaModel> GetAll(ManzanaModel c)
        {
            Parameter[] parm = new Parameter[] {
                    new Parameter("@CoEmpresa", c.CoEmpresa ),
                     new Parameter("@CoEtapa", c.CoEtapa )
            };
            var result = access.ExecuteReader<ManzanaModel>(
            "USP_MANZANA_SELALL"
            , ref parm
            );
            return result;
        }

        public IEnumerable<ManzanaModel> GetAllActive(ManzanaModel c)
        {
            Parameter[] parm = new Parameter[] {
                    new Parameter("@CoEmpresa", c.CoEmpresa ),
                     new Parameter("@CoEtapa", c.CoEtapa )
            };
            var result = access.ExecuteReader<ManzanaModel>(
            "USP_MANZANA_SELACTIVEALL"
            , ref parm
            );
            return result;
        }

        public ManzanaModel GetById(ManzanaModel c)
        {
            Parameter[] parm = new Parameter[] {
                    new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoManzana", c.CoManzana ),
            };
            try
            {
                var result = access.ExecuteReader<ManzanaModel>(
                "USP_MANZANA_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //      @CoEmpresa INT,
        //  @CoProyecto Int,
        //@CoEtapa INT,
        //  @NoManzana  VARCHAR(3)
        public ManzanaModel Exist(ManzanaModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa),
                new Parameter("@NoManzana", c.NoManzana)
            };
            try
            {
                var result = access.ExecuteReader<ManzanaModel>(
                "USP_MANZANA_EXIST"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public ManzanaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();
    }
}
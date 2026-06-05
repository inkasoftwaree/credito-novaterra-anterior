using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Inventario;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.InventarioData
{
    public class DescripcionData : IDisposable
    {
        BaseData access;
        public int Insert(DescripcionModel c)
        {
            var parm = new Parameter[] {
            new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoDescripcion", c.CoDescripcion ),
            new Parameter("@NuOrden", c.NuOrden ),
            new Parameter("@NoDescripcion", c.NoDescripcion ),
            new Parameter("@CoDescripcionGrupo", c.CoDescripcionGrupo ),
            new Parameter("@CoTipoDato", c.CoTipoDato ),
            new Parameter("@FlMostrar", c.FlMostrar ),
            new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_DESCRIPCION_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(DescripcionModel c)
        {
            var parm = new Parameter[] {
new Parameter("@CoEmpresa", c.CoEmpresa ),
new Parameter("@CoDescripcion", c.CoDescripcion ),
new Parameter("@NuOrden", c.NuOrden ),
new Parameter("@NoDescripcion", c.NoDescripcion ),
new Parameter("@CoDescripcionGrupo", c.CoDescripcionGrupo ),
new Parameter("@CoTipoDato", c.CoTipoDato ),
new Parameter("@FlMostrar", c.FlMostrar ),

new Parameter("@CoUsuMod", c.CoUsuarioLogin )
};
            var result = access.ExecuteScalar<int>(
            "USP_DESCRIPCION_UPDATE"
            , ref parm
            );
            return result;
        }

        public int Delete(DescripcionModel c)
        {
            var parm = new Parameter[] {
                    new Parameter("@CoEmpresa", c.CoEmpresa ),
            new Parameter("@CoDescripcion", c.CoDescripcion ),
            new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_DESCRIPCION_DELETEBYID"
            , ref parm
            );
            return result;
        }

        public IEnumerable<DescripcionModel> GetAll(DescripcionModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoFamilia", c.CoFamilia )
            };
            var result = access.ExecuteReader<DescripcionModel>(
            "USP_DESCRIPCION_SELALL"
            , ref parm
            );
            return result;
        }

        public DescripcionModel GetById(DescripcionModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
new Parameter("@CoDescripcion", c.CoDescripcion ),

};
            try
            {
                var result = access.ExecuteReader<DescripcionModel>(
                "USP_DESCRIPCION_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public DescripcionModel GetOrdenNext(DescripcionModel c)
        {
            Parameter[] pr =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@CoFamilia", c.CoFamilia),
                 new ("@CoDescripcionGrupo", c.CoDescripcionGrupo )
                };
            try
            {
                DescripcionModel i = access.ExecuteReader<DescripcionModel>(
                "USP_DESCRIPCION_SELORDENNEXT"
                , ref pr
                ).FirstOrDefault();
                return i;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int UpdateState(DescripcionModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoDescripcion", c.CoDescripcion),
                new Parameter("@CoEstReg", c.CoEstReg),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };

            var result = access.ExecuteScalar<int>(
            "USP_DESCRIPCION_UPDATESTATE"
            , ref parm
            );
            return result;

        }

        public IEnumerable<DescripcionModel> GetAllActive(DescripcionModel c)
        {
            Parameter[] parm = new[] {
                 new Parameter("@CoEmpresa", c.CoEmpresa )
            };
            try
            {
                var result = access.ExecuteReader<DescripcionModel>(
                "USP_DESCRIPCION_SELALLACTIVE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DescripcionData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}
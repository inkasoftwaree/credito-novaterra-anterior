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
    public class LoteData : IDisposable
    {
        BaseData access;
        public int Insert(LoteModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoLote", c.CoLote ),
                new Parameter("@CoInventarioCab", c.CoInventarioCab ),
                new Parameter("@NoLote", c.NoLote ),
                new Parameter("@FeVencimiento", c.FeVencimiento ),
                new Parameter("@QtArticulo", c.QtArticulo )
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_LOTE_INSERT"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Update(LoteModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoLote", c.CoLote ),
                new Parameter("@CoInventarioCab", c.CoInventarioCab ),
                new Parameter("@NoLote", c.NoLote ),
                new Parameter("@FeVencimiento", c.FeVencimiento )
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_LOTE_UPDATE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public int Delete(LoteModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLote", c.CoLote )
            };
            try
            {
                var result = access.ExecuteScalar<int>(
                "USP_LOTE_DELETEBYID"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<LoteModel> GetAllByInventarioCab(LoteModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoInventarioCab", c.CoInventarioCab)
            };
            try
            {
                var result = access.ExecuteReader<LoteModel>(
                "USP_LOTE_SELALLBYINVENTARIOCAB"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public LoteModel GetById(LoteModel c)
        {
            var parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLote", c.CoLote ),
            };
            try
            {
                var result = access.ExecuteReader<LoteModel>(
                "USP_LOTE_SELBYID"
                , ref parm
                ).First();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public LoteData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Inventario);
        }
        public void Dispose() => access.Dispose();
    }
}
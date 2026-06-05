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
    public partial class LoteData : IDisposable
    {
        BaseData access;
        public int Insert(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoLote", c.CoLote ),
                new Parameter("@CoManzana", c.CoManzana ),
                new Parameter("@NuLote", c.NuLote ),
                new Parameter("@NuAreaTechada", c.NuAreaTechada ),

                new Parameter("@CoEtapaCosto", c.CoEtapaCosto ),
                new Parameter("@FlCostoManual", c.FlCostoManual ),
                new Parameter("@SsCosto", c.SsCosto ),

                new Parameter("@BlPlano", c.BlPlano ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_LOTE_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoLote", c.CoLote ),
                new Parameter("@CoManzana", c.CoManzana ),
                new Parameter("@NuLote", c.NuLote ),
                new Parameter("@NuAreaTechada", c.NuAreaTechada ),

                new Parameter("@CoEtapaCosto", c.CoEtapaCosto ),
                new Parameter("@FlCostoManual", c.FlCostoManual ),
                new Parameter("@SsCosto", c.SsCosto ),
                new Parameter("@BlPlano", c.BlPlano ),

                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_LOTE_UPDATE"
            , ref parm
            );
            return result;
        }

        public int UpdateBloquea(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoLote", c.CoLote ),
                new Parameter("@FlBloqueado", c.FlBloqueado ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_LOTE_UPDATEBLOQUEA"
            , ref parm
            );
            return result;
        }
        public int UpdateImport(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoLote", c.CoLote),
                new Parameter("@NuLote", c.NuLote),
                new Parameter("@NuAreaTechada", c.NuAreaTechada),
                new Parameter("@FlCostoManual", c.FlCostoManual),
                new Parameter("@SsCosto", c.SsCosto),
                new Parameter("@TxDescripcion", c.TxDescripcion),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_LOTE_UPDATEIMPORT"
            , ref parm
            );
            return result;
        }

        public int UpdateState(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoLote", c.CoLote ),
                new Parameter("@CoEstReg", c.CoEstReg ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_LOTE_UPDATESTATE"
            , ref parm
            );
            return result;
        }

        public int Delete(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoLote", c.CoLote ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_LOTE_DELETEBYID"
            , ref parm
            );
            return result;
        }

        //       @CoEmpresa INT,
        //   @CoProyecto INT,
        //@CoEtapa INT,
        //   @NoManzana         varchar(2),
        //@PageSize INT,
        //   @PageIndex INT

        public IEnumerable<LoteModel> GetAll(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoManzana", c.CoManzana ),
                new Parameter("@CoEtapaCosto", c.CoEtapaCosto ),
                new Parameter("@PageSize", c.PageSize),
                new Parameter("@PageIndex", c.PageIndex)
                };
            var result = access.ExecuteReader<LoteModel>(
            "USP_LOTE_SELALL"
            , ref parm
            );
            return result;
        }

        public IEnumerable<LoteModel> GetAllActive(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoManzana", c.CoManzana )
                };
            var result = access.ExecuteReader<LoteModel>(
            "USP_LOTE_SELALLACTIVE"
            , ref parm
            );
            return result;
        }

        public IEnumerable<LoteModel> GetAllByManzanaActive(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa),
                new Parameter("@CoManzana", c.CoManzana)
                };
            var result = access.ExecuteReader<LoteModel>(
            "USP_LOTE_SELALLBYMANZANAACTIVE"
            , ref parm
            );
            return result;
        }

        public IEnumerable<LoteModel> GetAllByManzanaActiveUnUse(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoEtapa", c.CoEtapa),
                new Parameter("@CoManzana", c.CoManzana)
                };
            var result = access.ExecuteReader<LoteModel>(
            "USP_LOTE_SELALLBYMANZANAACTIVEUNUSE"
            , ref parm
            );
            return result;
        }

        public LoteModel GetById(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoLote", c.CoLote )
            };
            try
            {
                var result = access.ExecuteReader<LoteModel>(
                "USP_LOTE_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        //       @CoEmpresa INT,
        //   @CoProyecto Int,
        //	@CoEtapa INT,
        //   @CoManzana Int,
        //@NuLote Int

        public LoteModel Exist(LoteModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoEtapa", c.CoEtapa ),
                new Parameter("@CoManzana", c.CoManzana ),
                new Parameter("@NuLote", c.NuLote )
            };
            try
            {
                var result = access.ExecuteReader<LoteModel>(
                "USP_LOTE_EXIST"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        public LoteData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();
    }
}
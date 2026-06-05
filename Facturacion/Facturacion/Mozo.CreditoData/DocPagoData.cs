using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Urbano;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	02/03/2022	Created
///</history>
namespace Mozo.CreditoData
{
    public partial class DocPagoData : IDisposable
    {
        BaseData access;
        public int Insert(DocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoProyecto", c.CoProyecto ),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoDocPago", c.CoDocPago ),
                new Parameter("@CoMedioPago", c.CoMedioPago ),
                new Parameter("@CoBanco", c.CoBanco ),
                new Parameter("@FeOperacion", c.FeOperacion.FechaBd() ),
                new Parameter("@NuOperacion", c.NuOperacion ),
                new Parameter("@NuOperacion2", c.NuOperacion2 ),
                new Parameter("@SsMonto", c.SsMonto ),
                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuCre", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_DOCPAGO_INSERT"
            , ref parm
            );
            return result;
        }

        public int Update(DocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa),
                new Parameter("@CoProyecto", c.CoProyecto),
                new Parameter("@CoCredito", c.CoCredito),
                new Parameter("@CoDocPago", c.CoDocPago),
                new Parameter("@CoMedioPago", c.CoMedioPago),
                new Parameter("@CoBanco", c.CoBanco),
                new Parameter("@FeOperacion", c.FeOperacion.FechaBd()),
                new Parameter("@NuOperacion", c.NuOperacion),
                  new Parameter("@NuOperacion2", c.NuOperacion2 ),
                new Parameter("@SsMonto", c.SsMonto ),

                new Parameter("@TxDescripcion", c.TxDescripcion ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_DOCPAGO_UPDATE"
            , ref parm
            );
            return result;
        }

        //public int Update2(DocPagoModel c)
        //{
        //    Parameter[] parm = new Parameter[] {
        //        new Parameter("@CoEmpresa", c.CoEmpresa),
        //        new Parameter("@CoProyecto", c.CoProyecto),
        //        new Parameter("@CoCredito", c.CoCredito),
        //        new Parameter("@CoDocPago", c.CoDocPago),
        //        new Parameter("@CoMedioPago", c.CoMedioPago),
        //        new Parameter("@CoBanco", c.CoBanco),
        //        new Parameter("@FeOperacion", c.FeOperacion.FechaBd()),
        //        new Parameter("@NuOperacion", c.NuOperacion),
        //        new Parameter("@NuOperacion2", c.NuOperacion2 ),
        //        new Parameter("@SsMonto", c.SsMonto ),
        //        new Parameter("@TxDescripcion", c.TxDescripcion ),
        //        new Parameter("@CoUsuMod", c.CoUsuarioLogin )
        //    };
        //    var result = access.ExecuteScalar<int>(
        //    "USP_DOCPAGO_UPDATE2"
        //    , ref parm
        //    );
        //    return result;
        //}

        public int UpdateFile(DocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoDocPago", c.CoDocPago ),
                new Parameter("@NoArchivo", c.NoArchivo ),
                new Parameter("@NoExtension", c.NoExtension ),
                new Parameter("@CoUsuMod", c.CoUsuarioLogin )
            };
            var result = access.ExecuteScalar<int>(
            "USP_DOCPAGO_UPDATEFILE"
            , ref parm
            );
            return result;
        }

        public int Delete(DocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoDocPago", c.CoDocPago ),
                new Parameter("@CoUsuEli", c.CoUsuarioLogin)
            };
            var result = access.ExecuteScalar<int>(
            "USP_DOCPAGO_DELETEBYID"
            , ref parm
            );
            return result;
        }



        //        public IEnumerable<DocPagoModel> GetAll(DocPagoModel c)
        //        {
        //            var parm = new Parameter[] {
        //new Parameter("@PageSize", c.PageSize),
        //new Parameter("@PageIndex", c.PageIndex)
        //};
        //            var result = access.ExecuteReader<DocPagoModel>(
        //            "USP_DOCPAGO_SELALL"
        //            , ref parm
        //            );
        //            return result;
        //        }

        public DocPagoModel GetById(DocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoDocPago", c.CoDocPago ),
            };
            try
            {
                var result = access.ExecuteReader<DocPagoModel>(
                "USP_DOCPAGO_SELBYID"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public CreditoModel GetByUnique(DocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoBanco", c.CoBanco ),

                new Parameter("@FeOperacion", c.FeOperacion.FechaBd() ),
                new Parameter("@NuOperacion", c.NuOperacion ),
                new Parameter("@NuOperacion2", c.NuOperacion2 ),
            };
            try
            {
                var result = access.ExecuteReader<CreditoModel>(
                "USP_DOCPAGO_BYUNIQUE"
                , ref parm
                ).FirstOrDefault();
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }


        //public DocPagoModel GetByOperacion(DocPagoModel c)
        //{
        //    Parameter[] parm = new Parameter[] {
        //        new Parameter("@CoEmpresa", c.CoEmpresa ),
        //        new Parameter("@CoBanco", c.CoBanco ),
        //        new Parameter("@FeOperacion", c.FeOperacion.FechaBd() ),
        //        new Parameter("@NuOperacion", c.NuOperacion )
        //    };
        //    try
        //    {
        //        var result = access.ExecuteReader<DocPagoModel>(
        //        "USP_DOCPAGO_SELBYOPERACION"
        //        , ref parm
        //        ).FirstOrDefault();
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}




        //public IEnumerable<DocPagoModel> GetAllByCuota(DocPagoModel c)
        //{
        //    Parameter[] parm = new Parameter[] {
        //        new Parameter("@CoEmpresa", c.CoEmpresa ),
        //        new Parameter("@CoCuota", c.CoCuota )
        //    };
        //    try
        //    {
        //        var result = access.ExecuteReader<DocPagoModel>(
        //        "USP_DOCPAGO_SELBYCUOTA"
        //        , ref parm
        //        );
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public IEnumerable<DocPagoModel> GetAllByCredito(DocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                 new Parameter("@CoCreditoRef", c.CoCreditoRef )
            };
            try
            {
                var result = access.ExecuteReader<DocPagoModel>(
                "USP_DOCPAGO_SELBYCREDITO"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        public IEnumerable<DocPagoModel> GetAllByCreditoSinUso(DocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                new Parameter("@CoCredito", c.CoCredito ),
                 new Parameter("@CoCreditoRef", c.CoCreditoRef )
            };
            try
            {
                var result = access.ExecuteReader<DocPagoModel>(
                "USP_DOCPAGO_SELBYCREDITOUNUSE"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }

        //public IEnumerable<DocPagoModel> GetActiveAllByCredito(DocPagoModel c)
        //{
        //    Parameter[] parm = new Parameter[] {
        //        new Parameter("@CoEmpresa", c.CoEmpresa ),
        //        new Parameter("@CoCredito", c.CoCredito )
        //    };
        //    try
        //    {
        //        var result = access.ExecuteReader<DocPagoModel>(
        //        "USP_DOCPAGO_SELACTIVEBYCREDITO"
        //        , ref parm
        //        );
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public IEnumerable<DocPagoModel> GetAllByVenta(DocPagoModel c)
        {
            Parameter[] parm = new Parameter[] {
                new Parameter("@CoEmpresa", c.CoEmpresa ),
                  new Parameter("@CoCredito", c.CoCredito ),
                new Parameter("@CoVenta", c.CoVenta )
            };
            try
            {
                var result = access.ExecuteReader<DocPagoModel>(
                "USP_DOCPAGO_SELBYVENTA"
                , ref parm
                );
                return result;
            }
            catch (Exception ex)
            {
                throw ex;
            }
        }
        public DocPagoData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Urbano);
        }
        public void Dispose() => access.Dispose();

    }
}
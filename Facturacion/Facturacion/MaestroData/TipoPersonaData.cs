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
    public class TipoPersonaData : IDisposable
    {
        BaseData access;


        public int InsertAndUpdate(TipoPersonaModel c)
        {
            Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa ),
                new ("@CoModulo", c.CoModulo ),
                new ("@CoPersona", c.CoPersona ),
                new ("@CoTipoPersona", c.CoTipoPersona ),
                new ("@CoEstReg", c.CoEstReg ),
                new ("@CoUsuMod", c.CoUsuarioLogin )
                };

            var result = access.ExecuteScalar<int>(
            "USP_TIPOPERSONA_INSERTANDUPDATE"
            , ref parm
            );
            return result;

        }




        public IEnumerable<TipoPersonaModel> GetAllActiveByEmpresaAndPersona(TipoPersonaModel c)
        {
            Parameter[] parm =  {
                   new ("@CoEmpresa", c.CoEmpresa ),
                      new ("@CoPersona", c.CoPersona )

                    };

            var result = access.ExecuteReader<TipoPersonaModel>(
            "USP_TIPOPERSONA_SELALLACTIVEBYEMPREAANDPERSONA"
            , ref parm
            );
            return result;

        }

        //USP_TIPOPERSONA_SELALLACTIVEBYMODULO
        public IEnumerable<TipoPersonaModel> GetAllActiveByModulo(TipoPersonaModel c)
        {
            Parameter[] parm =  {
                   new ("@CoEmpresa", c.CoEmpresa ),
                    new ("@CoModulo", c.CoModulo ),
                      new ("@CoPersona", c.CoPersona )

                    };

            var result = access.ExecuteReader<TipoPersonaModel>(
            "USP_TIPOPERSONA_SELALLACTIVEBYMODULO"
            , ref parm
            );
            return result;

        }

        public IEnumerable<TipoPersonaModel> GetAllActiveByEmpresa(TipoPersonaModel c)
        {
            Parameter[] parm =  {
                   new ("@CoEmpresa", c.CoEmpresa )
            };
            var result = access.ExecuteReader<TipoPersonaModel>(
            "USP_TIPOPERSONA_SELALLACTIVEBYEMPRESA"
            , ref parm
            );
            return result;
        }

        //public TipoPersonaModel GetById(TipoPersonaModel c)
        //{
        //    var parm =  {
        //        new ("@CoPersona", c.CoPersona ),
        //        new ("@CoTIpoPersona", c.CoTipoPersona ),
        //        new ("@CoEmpresa", c.CoEmpresa ),
        //        };

        //        var result = access.ExecuteReaderOne<TipoPersonaModel>(
        //        "USP_TIPOPERSONA_SELBYID_faltaimplementar"
        //        , ref parm
        //        );
        //        return result;

        //}


        //public IEnumerable<TipoPersonaModel> GetAllEmpresaTipoPersona(TipoPersonaModel c)
        //{
        //    var parm =  {
        //           new ("@CoEmpresa", c.CoEmpresa )
        //    };
        //    try
        //    {
        //        var result = access.ExecuteReader<TipoPersonaModel>(
        //        "USP_EMPRESA_TIPOPERSONA_SELALL"
        //        , ref parm
        //        );
        //        return result;
        //    }
        //    catch (Exception ex)
        //    {
        //        throw ex;
        //    }
        //}

        public TipoPersonaData()
        {
            access = new BaseData(EnuCommon.Bd.Schema.Maestro);
        }
        public void Dispose() => access.Dispose();


    }
}
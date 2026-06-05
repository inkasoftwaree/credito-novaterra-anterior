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
namespace Mozo.MaestroData;
public class TipoData : IDisposable
{
    BaseData access;
    public int Insert(TipoModel c)
    {
        Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoModulo", c.CoModulo),
                new ("@CoTipo", c.CoTipo),
                new ("@CoGrupo", c.CoGrupo ),
                new ("@NoTipo", c.NoTipo ),
                new ("@NoSigla", c.NoSigla ),
                new ("@TxDescripcion", c.TxDescripcion ),
                new ("@CoTipoPadre", c.CoTipoPadre ),
                new ("@CoGrupoPadre", c.CoGrupoPadre ),
                new ("@NoIcono", c.NoIcono ),
                new ("@NuOrden", c.NuOrden ),
                 new ("@FlDefault", c.FlDefault ),
                new ("@NoComando", c.NoComando),
                new ("@NoValor", c.NoValor),
                 new ("@NoColor", c.NoColor),
                 new ("@CoUsuCre", c.CoUsuarioLogin),
            };
        int result = access.ExecuteScalar<int>(
        "USP_TIPO_INSERT"
        , ref parm
        );
        return result;

    }


    public int Update(TipoModel c)
    {
        Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoTipo", c.CoTipo),
                new ("@CoGrupo", c.CoGrupo ),
                new ("@NoTipo", c.NoTipo ),
                new ("@NoSigla", c.NoSigla ),
                new ("@TxDescripcion", c.TxDescripcion ),
                new ("@NoIcono", c.NoIcono ),
                new ("@NuOrden", c.NuOrden ),
                  new ("@FlDefault", c.FlDefault ),
                new ("@NoComando", c.NoComando),
                new ("@NoValor", c.NoValor),
                new ("@NoColor", c.NoColor),
                 new ("@CoUsuMod", c.CoUsuarioLogin),
            };


        int result = access.ExecuteScalar<int>(
        "USP_TIPO_UPDATE"
        , ref parm
        );
        return result;

    }


    public int UpdateCommand(TipoModel c)
    {
        Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoTipo", c.CoTipo),
                new ("@CoGrupo", c.CoGrupo ),
                new ("@NoIcono", c.NoIcono ),
                new ("@NoComando", c.NoComando ),
                new ("@CoUsuMod", c.CoUsuarioLogin)
            };


        int result = access.ExecuteScalar<int>(
        "USP_TIPO_UPDATECOMMAND"
        , ref parm
        );
        return result;

    }

    public int UpdateState(TipoModel c)
    {
        Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoTipo", c.CoTipo),
                new ("@CoGrupo", c.CoGrupo ),
                new ("@CoEstReg", c.CoEstReg ),
                new ("@CoUsuMod", c.CoUsuarioLogin )
            };


        int result = access.ExecuteScalar<int>(
        "USP_TIPO_UPDATESTATE"
        , ref parm
        );
        return result;

    }


    public int Delete(TipoModel c)
    {
        Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoTipo", c.CoTipo),
                new ("@CoGrupo", c.CoGrupo ),
                new ("@CoUsuEli", c.CoUsuarioLogin )
            };


        int result = access.ExecuteScalar<int>(
        "USP_TIPO_DELETEBYID"
        , ref parm
        );
        return result;

    }


    public IEnumerable<TipoModel> GetAll(TipoModel c)
    {
        Parameter[] parm =  {
                   new ("@PageSize", c.Filter.PageSize),
                new ("@PageIndex", c.Filter.PageIndex),
                 new ("@CoEmpresa", c.Filter.CoEmpresa),
                 new ("@CoGrupo", c.Filter.CoGrupo),
                 new ("@NoInputSearch", c.Filter.NoInputSearch),
                 new ("@CoEstReg", c.Filter.CoEstReg)
                };

        IEnumerable<TipoModel> r = access.ExecuteReader<TipoModel>(
        "USP_TIPO_SELALL"
        , ref parm
        );
        return r;

    }


    public IEnumerable<TipoModel> GetAllHijo(TipoModel c)
    {
        Parameter[] parm =  {
                new ("@PageSize", c.Filter.PageSize),
                new ("@PageIndex", c.Filter.PageIndex),
                 new ("@CoEmpresa", c.Filter.CoEmpresa),
                 new ("@CoGrupoPadre", c.Filter.CoGrupoPadre),
                 new ("@CoTipoPadre", c.Filter.CoTipoPadre),
                    new ("@NoInputSearch", c.Filter.NoInputSearch),
                 new ("@CoEstReg", c.Filter.CoEstReg)
                };

        IEnumerable<TipoModel> r = access.ExecuteReader<TipoModel>(
             "USP_TIPO_SELALLHIJO"
             , ref parm
             );
        return r;
    }

    public TipoModel? GetById(TipoModel? c)
    {
        Parameter[] parm =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@CoGrupo", c.CoGrupo),
                 new ("@CoTipo", c.CoTipo)
                };
        TipoModel? i = access.ExecuteReader<TipoModel>(
          "USP_TIPO_SELBYID"
          , ref parm
          ).FirstOrDefault();
        return i;
    }

    public TipoModel? GetOrdenNext(TipoModel? c)
    {
        Parameter[] pr =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@CoGrupo", c.CoGrupo),
                 new ("@CoTipoPadre", c.CoTipoPadre)
                };
        TipoModel? i = access.ExecuteReader<TipoModel>(
           "USP_TIPO_SELORDENNEXT"
           , ref pr
           ).FirstOrDefault();
        return i;
    }


    public TipoModel? GetByIdGrupo(TipoModel? c)
    {
        Parameter[] parm =  {
                 new ("@CoModulo", c.CoModulo),
                 new ("@CoGrupo", c.CoGrupo)
                };
        TipoModel? i = access.ExecuteReader<TipoModel>(
            "USP_TIPO_SELBYIDGRUPO"
            , ref parm
            ).FirstOrDefault();
        return i;
    }


    public IEnumerable<TipoModel> GetAllActivo(TipoModel c)
    {
        Parameter[] parm =  {
                 new ("@CoEmpresa", c.Filter.CoEmpresa),
                 new ("@CoGrupo", c.Filter.CoGrupo),
                 new ("@NoInputSearch", c.Filter.NoInputSearch)
                };

        IEnumerable<TipoModel> r = access.ExecuteReader<TipoModel>(
            "USP_TIPO_SELALLACTIVO"
            , ref parm
            );
        return r;
    }

    public IEnumerable<TipoModel> GetAllHijoActivo(TipoModel c)
    {
        Parameter[] parm =  {
                 new ("@CoEmpresa", c.Filter.CoEmpresa),
                 new ("@CoGrupo", c.Filter.CoGrupo),
                 new ("@CoTipoPadre", c.Filter.CoTipoPadre),
                  new ("@NoInputSearch", c.Filter.NoInputSearch)
                };

        IEnumerable<TipoModel> r = access.ExecuteReader<TipoModel>(
            "USP_TIPO_SELALLHIJOACTIVO"
            , ref parm
            );
        return r;
    }


    public IEnumerable<TipoModel> GetAllHijoActivoXGrupo(TipoModel c)
    {
        Parameter[] parm =  {
                 new ("@CoEmpresa", c.Filter.CoEmpresa),
                 new ("@CoGrupo", c.Filter.CoGrupo),
                   new ("@NoInputSearch", c.Filter.NoInputSearch)
                };

        IEnumerable<TipoModel> r = access.ExecuteReader<TipoModel>(
            "USP_TIPO_SELALLHIJOACTIVOXGRUPO"
            , ref parm
            );
        return r;
    }

    public IEnumerable<TipoModel> GetAllGrupo(TipoModel c)
    {
        Parameter[] parm =  {
              new ("@CoEmpresa", c.CoEmpresa),
            new ("@CoModulo", c.CoModulo)
        };

        IEnumerable<TipoModel> r = access.ExecuteReader<TipoModel>(
              "USP_TIPO_SELALLGRUPO"
              , ref parm
              );
        return r;
    }

    public int UpdateDefault(TipoModel c)
    {
        Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoTipo", c.CoTipo),
                new ("@CoGrupo", c.CoGrupo ),
                new ("@FlDefault", c.FlDefault ),
                new ("@CoUsuMod", c.CoUsuarioLogin )
            };

        int result = access.ExecuteScalar<int>(
              "USP_TIPO_SETDEFAULT"
              , ref parm
              );
        return result;
    }


    public TipoModel GetDefault(TipoModel c)
    {
        Parameter[] parm =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@CoGrupo", c.CoGrupo)
                };

        TipoModel i = access.ExecuteReader<TipoModel>(
             "USP_TIPO_GETDEFAULT"
             , ref parm
             ).FirstOrDefault();
        return i;
    }

    public TipoData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Maestro);
    }
    public void Dispose() => access.Dispose();

}
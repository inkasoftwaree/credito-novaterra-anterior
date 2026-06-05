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
public class TipoGeneralData : IDisposable
{
    BaseData access;
    public IEnumerable<TipoGeneralModel> GetAllActivo(TipoGeneralModel c)
    {
        Parameter[] parm =  {
                 new ("@CoGrupo", c.CoGrupo)
                };

        IEnumerable<TipoGeneralModel> r = access.ExecuteReader<TipoGeneralModel>(
        "USP_TIPOGENERAL_SELALLACTIVO"
        , ref parm
        );
        return r;

    }
    public IEnumerable<TipoGeneralModel> GetAllActivoByModulo(TipoGeneralModel c)
    {
        Parameter[] parm =  {
                 new ("@CoModulo", c.CoModulo),
                 new ("@CoGrupo", c.CoGrupo)
                };

        IEnumerable<TipoGeneralModel> r = access.ExecuteReader<TipoGeneralModel>(
        "USP_TIPOGENERAL_SELALLACTIVOBYMODULO"
        , ref parm
        );
        return r;

    }

    public TipoGeneralModel GetById(TipoGeneralModel c)
    {
        Parameter[] parm =  {
                 new ("@CoGrupo", c.CoGrupo),
                 new ("@CoTipo", c.CoTipo)
                };

        TipoGeneralModel i = access.ExecuteReader<TipoGeneralModel>(
        "USP_TIPOGENERAL_SELBYID"
        , ref parm
        ).FirstOrDefault();
        return i;

    }

    public TipoGeneralModel GetByIdModulo(TipoGeneralModel c)
    {
        Parameter[] param =  {
                 new ("@CoModulo", c.CoModulo),
                 new ("@CoGrupo", c.CoGrupo),
                 new ("@CoTipo", c.CoTipo)
                };

        TipoGeneralModel i = access.ExecuteReader<TipoGeneralModel>(
        "USP_TIPOGENERAL_SELBYIDMODULO"
        , ref param
        ).FirstOrDefault();
        return i;

    }
    public TipoGeneralData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Maestro);
    }
    public void Dispose() => access.Dispose();

}
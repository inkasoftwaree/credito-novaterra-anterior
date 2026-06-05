using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Model.Seguridad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	14/11/2022	Created
///</history>
namespace Mozo.SeguridadData;

public partial class ModuloData : IDisposable
{
    BaseData access;
    public ModuloData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Seguridad);
    }
    public void Dispose() => access.Dispose();

    public int Insert(ModuloModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@NoModulo", c.NoModulo),
            new("@NoArea", c.NoArea),
            new("@NoModuloDescripcion", c.NoModuloDescripcion),
            new("@NoUrlWeb", c.NoUrlWeb),
            new("@NoUrlWebApi", c.NoUrlWebApi),
            new("@NuOrden", c.NuOrden),
            new("@NoIcono", c.NoIcono),
            new("@FlArea", c.FlArea),
            new("@CoUsuCre", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "MODULO_ADD"
            , ref parm
        );
        return result;
    }


    public int Update(ModuloModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@NoModulo", c.NoModulo),
            new("@NoArea", c.NoArea),
            new("@NoModuloDescripcion", c.NoModuloDescripcion),
            new("@NoUrlWeb", c.NoUrlWeb),
            new("@NoUrlWebApi", c.NoUrlWebApi),
            new("@NuOrden", c.NuOrden),
            new("@NoIcono", c.NoIcono),
            new("@FlArea", c.FlArea),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "MODULO_EDIT"
            , ref parm
        );
        return result;
    }


    public int UpdateState(ModuloModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo),
            new("@CoEstReg", c.CoEstReg),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "ModuloEditEst"
            , ref parm
        );
        return result;
    }


    public int Delete(ModuloModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo)
        };


        var result = access.ExecuteScalar<int>(
            "MODULO_DEL"
            , ref parm
        );
        return result;
    }


    public IEnumerable<ModuloModel> GetAll()
    {
        Parameter[] parm =
        {
        };


        var r = access.ExecuteReader<ModuloModel>(
            "MODULO_LST"
            , ref parm
        );
        return r;
    }

    public IEnumerable<ModuloModel> GetAllActivo()
    {
        Parameter[] parm =
        {
        };


        var r = access.ExecuteReader<ModuloModel>(
            "ModuloGetsActivo"
            , ref parm
        );
        return r;
    }

    public IEnumerable<ModuloModel> GetAllActivoSinArea()
    {
        Parameter[] parm =
        {
        };


        var r = access.ExecuteReader<ModuloModel>(
            "ModuloGetsActivoSinArea"
            , ref parm
        );
        return r;
    }

    public ModuloModel GetById(ModuloModel c)
    {
        Parameter[] parm =
        {
            new("@CoModulo", c.CoModulo)
        };


        var r = access.ExecuteReader<ModuloModel>(
            "MODULO_ID"
            , ref parm
        ).FirstOrDefault();
        return r;
    }
}
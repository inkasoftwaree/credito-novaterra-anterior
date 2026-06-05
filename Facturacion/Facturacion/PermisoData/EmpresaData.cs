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

public partial class EmpresaData : IDisposable
{
    BaseData access;
    public EmpresaData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Seguridad);
    }
    public void Dispose() => access.Dispose();
    public int Insert(EmpresaModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@NoEmpresa", c.NoEmpresa),
            new("@NoEmpresaCorto", c.NoEmpresaCorto),
            new("@NuDocumento", c.NuDocumento),
            new("@NoVision", c.NoVision),
            new("@NoMision", c.NoMision),
            new("@TxQuienSoy", c.TxQuienSoy),
            new("@NoDireccion", c.NoDireccion),
            new("@CoUbigeo", c.CoUbigeo),
            new("@CoUsuCre", c.CoUsuarioLogin) //this.Context.UserId
        };

        var result = access.ExecuteScalar<int>(
            "USP_EMPRESA_INSERT"
            , ref parm
        );
        return result;
    }

    public int Update(EmpresaModel c)
    {
        Parameter[] parm =
        {
             new("@CoEmpresa", c.CoEmpresa),
            new("@NoEmpresa", c.NoEmpresa),
            new("@NoEmpresaCorto", c.NoEmpresaCorto),
            new("@NuDocumento", c.NuDocumento),
            new("@NoVision", c.NoVision),
            new("@NoMision", c.NoMision),
            new("@TxQuienSoy", c.TxQuienSoy),
            new("@NoDireccion", c.NoDireccion),
            new("@CoUbigeo", c.CoUbigeo),
            new("@CoUsuMod", c.CoUsuarioLogin) //this.Context.UserId
        };

        var result = access.ExecuteScalar<int>(
            "USP_EMPRESA_UPDATE"
            , ref parm
        );
        return result;
    }


    public int UpdateState(EmpresaModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoEstReg", c.CoEstReg),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "USP_EMPRESA_UPDATESTATE"
            , ref parm
        );
        return result;
    }

    public int Delete(EmpresaModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoUsuEli ", c.CoUsuarioLogin)
        };


        var result = access.ExecuteScalar<int>(
            "USP_EMPRESA_DELETEBYID"
            , ref parm
        );
        return result;
    }

    public IEnumerable<EmpresaModel> GetAll(EmpresaModel c)
    {
        Parameter[] parm =
        {
            new("@NoInputSearch", c.NoInputSearch)
        };

        var r = access.ExecuteReader<EmpresaModel>(
            "USP_EMPRESA_SELALL"
            , ref parm
        );
        return r;
    }

    public IEnumerable<EmpresaModel> GetAllActivo(EmpresaModel c)
    {
        Parameter[] parm =
        {
        };

        var r = access.ExecuteReader<EmpresaModel>(
            "USP_EMPRESA_SELALLACTIVO"
            , ref parm
        );
        return r;
    }


    public EmpresaModel GetById(EmpresaModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa)
        };

        var i = access.ExecuteReader<EmpresaModel>(
            "USP_EMPRESA_SELBYID"
            , ref parm
        ).FirstOrDefault();
        return i;
    }

    public int UpdateFile(EmpresaModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@NoArchivo", c.NoArchivo),
            new("@NoExtension", c.NoExtension),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };

        var result = access.ExecuteScalar<int>(
            "USP_EMPRESA_UPDATEFILE"
            , ref parm
        );
        return result;
    }

    public int UpdateFileLogoLight(EmpresaModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@NoLogoLigthArchivo", c.NoLogoLigthArchivo),
            new("@NoLogoLigthExtension", c.NoLogoLigthExtension),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };

        var result = access.ExecuteScalar<int>(
            "USP_EMPRESA_UPDATEFILELOGOLIGHT"
            , ref parm
        );
        return result;
    }


}
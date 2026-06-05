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

public partial class EmpresaModuloData : IDisposable
{
    BaseData access;
    public EmpresaModuloData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Seguridad);
    }
    public void Dispose() => access.Dispose();
    public int Update(EmpresaModuloModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModulo", c.CoModulo),
            new("@CoEstReg", c.CoEstReg),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };

        var result = access.ExecuteScalar<int>(
            "USP_EMPRESAMODULO_UPDATE"
            , ref parm
        );
        return result;
    }

    //USP_EMPRESAMODULO_UPDATEOnlyTypeMasterTable
    public int UpdateOnlyTypeMasterTable(EmpresaModuloModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa),
            new("@CoModulo", c.CoModulo),
            new("@FlOnlyTypeMasterTable", c.FlOnlyTypeMasterTable),
            new("@CoUsuMod", c.CoUsuarioLogin)
        };

        var result = access.ExecuteScalar<int>(
            "USP_EMPRESAMODULO_UPDATEOnlyTypeMasterTable"
            , ref parm
        );
        return result;
    }


    public IEnumerable<EmpresaModuloModel> GetAll(EmpresaModuloModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa)
        };


        var r = access.ExecuteReader<EmpresaModuloModel>(
            "USP_EMPRESAMODULO_SELALL"
            , ref parm
        );
        return r;
    }

    public IEnumerable<EmpresaModuloModel> GetAllActivo(EmpresaModuloModel c)
    {
        Parameter[] parm =
        {
            new("@CoEmpresa", c.CoEmpresa)
            //  new Parameter("@CoPersona", c.CoUsuarioLogin)
        };


        var r = access.ExecuteReader<EmpresaModuloModel>(
            "USP_EMPRESAMODULO_SELALLACTIVO"
            , ref parm
        );
        return r;
    }
}
using Mozo.Comun.Data;
using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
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
public class PersonaData : IDisposable
{
    BaseData access;

    public int Insert(PersonaModel c)
    {
        Parameter[] parm =  {
                new ("@CoEmpresa",  c.CoEmpresa),
                new ("@CoPersona",  c.CoPersona),
                new ("@CoTipoDocumento", c.CoTipoDocumento),
                new ("@NuDocumento", c.NuDocumento),
                new ("@NoPersona", c.NoPersona),
                new ("@NoApellidoP", c.NoApellidoP),
                new ("@NoApellidoM", c.NoApellidoM),
                new ("@FeNacimiento", c.FeNacimiento.FechaBd()),
                new ("@NoDireccion", c.NoDireccion),
                new ("@NoReferencia", c.NoReferencia),
                new ("@NoCodigoPostal", c.NoCodigoPostal),
                new ("@CoRubro", c.CoRubro),
                new ("@CoSexo", c.CoSexo),
                new ("@CoEstadoCivil", c.CoEstadoCivil),
                new ("@CoPersonaPadre", c.CoPersonaPadre),
                new ("@FeAlta", c.FeAlta.FechaBd()),
                new ("@CoUbigeo", c.CoUbigeo),
                 new ("@CoEntidad", c.CoEntidad),
                new ("@CoArea", c.CoArea),
                new ("@CoCargo", c.CoCargo),
                 new ("@SsIngresoMensual", c.SsIngresoMensual),
                new ("@CoProfesion", c.CoProfesion),
                new ("@CoUsuCre", c.CoUsuarioLogin)
            };


        int result = access.ExecuteScalar<int>(
        "USP_PERSONA_INSERT"
        , ref parm
        );
        return result;


    }


    public int Update(PersonaModel c)
    {
        Parameter[] parm =  {
            new ("@CoEmpresa",  c.CoEmpresa),
            new ("@CoPersona",   c.CoPersona),
            new ("@CoTipoDocumento",   c.CoTipoDocumento),
            new ("@NuDocumento",   c.NuDocumento),
            new ("@NoPersona",   c.NoPersona),
            new ("@NoApellidoP",   c.NoApellidoP),
            new ("@NoApellidoM",   c.NoApellidoM),
            new ("@FeNacimiento",   c.FeNacimiento.FechaBd()),
            new ("@NoDireccion",   c.NoDireccion),
             new ("@NoReferencia", c.NoReferencia),
            new ("@NoCodigoPostal",   c.NoCodigoPostal),
            new ("@CoRubro",   c.CoRubro),
            new ("@CoSexo",   c.CoSexo),
            new ("@CoEstadoCivil",   c.CoEstadoCivil),
            new ("@FeAlta",   c.FeAlta.FechaBd()),
            new ("@CoUbigeo",   c.CoUbigeo),
             new ("@CoEntidad", c.CoEntidad),
            new ("@CoArea",   c.CoArea),
            new ("@CoCargo", c.CoCargo),
              new ("@SsIngresoMensual", c.SsIngresoMensual),
            new ("@CoProfesion", c.CoProfesion),
            new ("CoUsuMod",  c.CoUsuarioLogin),
            };


        int result = access.ExecuteScalar<int>(
       "USP_PERSONA_UPDATE"
        , ref parm
        );
        return result;


    }


    public int UpdateState(PersonaModel c)
    {
        Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoPersona", c.CoPersona),
                new ("@CoEstReg", c.CoEstReg ),
                new ("@CoUsuMod", c.CoUsuarioLogin )
            };
        int result = access.ExecuteScalar<int>(
        "USP_PERSONA_UPDATESTATE"
        , ref parm
        );
        return result;
    }


    public int Delete(PersonaModel c)
    {
        Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoPersona", c.CoPersona),
                new ("@CoUsuEli", c.CoUsuarioLogin )
            };


        int result = access.ExecuteScalar<int>(
        "USP_PERSONA_DELETE"
        , ref parm
        );
        return result;


    }


    public IEnumerable<PersonaModel> GetAll(PersonaModel c)
    {
        Parameter[] parm =  {
                 new ("@CoEmpresa", c.Filter.CoEmpresa),
                new ("@PageSize", c.Filter.PageSize),
                new ("@PageIndex", c.Filter.PageIndex),
                new ("@CoModulo",  c.Filter.CoModulo),
                new ("@CoTipoPersona", c.Filter.CoTipoPersona),
                  new ("@CoTipoDocumento", c.Filter.CoTipoDocumento),
                new ("@NoInputSearch", c.Filter.NoInputSearch),
                new ("@CoEstReg", c.Filter.CoEstReg)
            };

        IEnumerable<PersonaModel> r = access.ExecuteReader<PersonaModel>(
           "USP_PERSONA_SELALL"
        , ref parm
        );
        return r;


    }




    public PersonaModel? GetById(PersonaModel c)
    {
        Parameter[] parm =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@CoPersona", c.CoPersona)
                };

        PersonaModel? i = access.ExecuteReader<PersonaModel>(
       "USP_PERSONA_SELBYID"
        , ref parm
        ).FirstOrDefault();
        return i;


    }

    public PersonaModel GetRepeat(PersonaModel c)
    {
        Parameter[] pr =  {
                 new ("@CoEmpresa", c.CoEmpresa),
                 new ("@CoPersona", c.CoPersona),
                 new ("@CoTipoDocumento", c.CoTipoDocumento),
                 new ("@NuDocumento", c.NuDocumento)
             };

        PersonaModel i = access.ExecuteReader<PersonaModel>(
        "USP_PERSONA_SELREPEAT"
        , ref pr
        ).FirstOrDefault();
        return i;


    }
    public IEnumerable<PersonaModel> GetAllActivo(PersonaModel c)
    {
        Parameter[] pr =  {
            new ("@CoEmpresa", c.Filter.CoEmpresa),
            new ("@CoModulo",  c.Filter.CoModulo),
            new ("@CoTipoPersona", c.Filter.CoTipoPersona),
            new ("@NoInputSearch", c.Filter.NoInputSearch)
        };
        IEnumerable<PersonaModel> r = access.ExecuteReader<PersonaModel>("USP_PERSONA_SELALLACTIVO", ref pr);
        return r;
    }




    public int UpdateArchivo(PersonaModel c)
    {
        Parameter[] parm =  {
                new ("@CoEmpresa", c.CoEmpresa),
                new ("@CoPersona", c.CoPersona),
                new ("@NoArchivo", c.NoArchivo ),
                new ("@NoExtension", c.NoExtension),
                new ("@CoUsuMod", c.CoUsuarioLogin)
            };

        int result = access.ExecuteScalar<int>(
         "USP_PERSONA_UPDATEARCHIVO"
        , ref parm
        );
        return result;

    }



    public PersonaData()
    {
        access = new BaseData(EnuCommon.Bd.Schema.Maestro);
    }
    public void Dispose() => access.Dispose();

}
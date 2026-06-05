using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.Mappers.Seguridad;

public static class RedirectMapper
{
    //        @CoEmpresa INT,
    //@CoRedirect        INT,
    //	@CoPermiso INT,
    //    @CoPersona        INT,
    //	@CoModulo INT,
    //    @FeRedirect char (14)
    public static RedirectEntity Map(RedirectModel dto)
    {
        return dto == null ? null : new RedirectEntity
        {
            CoEmpresa = dto.CoEmpresa,
            CoRedirect = dto.CoRedirect,
            CoPersona = dto.CoPersona,
            CoPermiso = dto.CoPermiso,
            CoModulo = dto.CoModulo,
            FeRedirect = dto.FeRedirect,

            NoUsuario = dto.NoUsuario,
            NoClave = dto.NoClave
        }.SetValueDefault(dto);
    }

    public static RedirectModel Map(RedirectEntity dto)
    {
        return dto == null
            ? null
            : new RedirectModel
            {
                CoEmpresa = dto.CoEmpresa,
                CoRedirect = dto.CoRedirect,
                CoPersona = dto.CoPersona,
                CoPermiso = dto.CoPermiso,
                CoModulo = dto.CoModulo,
                FeRedirect = dto.FeRedirect,

                NoUsuario = dto.NoUsuario,
                NoClave = dto.NoClave
            }.SetValueDefault(dto);
    }
}
using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.Mappers.Seguridad;

public static class PermisoMapper
{
    public static PermisoEntity? Map(PermisoModel dto)
    {
        return dto == null ? null : new PermisoEntity
        {
            CoPermiso = dto.CoPermiso,
            CoPersona = dto.CoPersona,
            NoUsuario = dto.NoUsuario,
            NoClave = dto.NoClave,
            CoLang = dto.CoLang,

            NuDocumento = dto.NuDocumento,
            FeExpiracion = dto.FeExpiracion,

            ModuloUsuario = ModuloUsuarioMapper.Map(dto.ModuloUsuario),


            Filter = FilterMapper.Map(dto.Filter)
        }.SetValueDefault(dto);
    }

    public static PermisoModel? Map(PermisoEntity dto)
    {
        return dto == null ? null : new PermisoModel
        {
            CoPermiso = dto.CoPermiso,
            CoPersona = dto.CoPersona,
            NoUsuario = dto.NoUsuario,
            NoClave = dto.NoClave,
            CoLang = dto.CoLang,

            NuDocumento = dto.NuDocumento,
            FeExpiracion = dto.FeExpiracion,

            ModuloUsuario = ModuloUsuarioMapper.Map(dto.ModuloUsuario),

        }.SetValueDefault(dto);
    }
}
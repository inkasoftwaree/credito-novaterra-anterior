using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;

namespace Mozo.Mappers.Seguridad;

public static class ModuloMapper
{
    public static ModuloEntity? Map(ModuloModel dto)
    {
        return dto == null ? null : new ModuloEntity
        {
            CoModulo = dto.CoModulo,
            NoModulo = dto.NoModulo,
            NoModuloDescripcion = dto.NoModuloDescripcion,
            NoArea = dto.NoArea,

            NoUrlWeb = dto.NoUrlWeb,
            NoUrlWebApi = dto.NoUrlWebApi,
            NuOrden = dto.NuOrden,
            NoIcono = dto.NoIcono,
            FlArea = dto.FlArea
        }.SetValueDefault(dto);
    }

    public static ModuloModel? Map(ModuloEntity dto)
    {
        return dto == null
            ? null
            : new ModuloModel
            {
                CoModulo = dto.CoModulo,
                NoModulo = dto.NoModulo,
                NoArea = dto.NoArea,
                NoIcono = dto.NoIcono,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NoUrlWeb = dto.NoUrlWeb,
                NoUrlWebApi = dto.NoUrlWebApi,
                NuOrden = dto.NuOrden,

                FlArea = dto.FlArea
            }.SetValueDefault(dto);
    }
}
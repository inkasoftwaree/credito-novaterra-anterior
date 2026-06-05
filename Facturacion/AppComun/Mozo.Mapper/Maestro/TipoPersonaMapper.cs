using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;
namespace Mozo.Mappers.Maestro
{
    public static class TipoPersonaMapper
    {
        public static TipoPersonaEntity? Map(TipoPersonaModel dto)
        {
            return dto == null ? null : new TipoPersonaEntity()
            {
                CoPersona = dto.CoPersona,
                CoTipoPersona = dto.CoTipoPersona,
                CoModulo = dto.CoModulo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NoTipoPersona = dto.NoTipoPersona,


            }.SetValueDefault(dto);
        }

        public static TipoPersonaModel? Map(TipoPersonaEntity dto)
        {
            return dto == null ? null : new TipoPersonaModel()
            {
                CoPersona = dto.CoPersona,
                CoTipoPersona = dto.CoTipoPersona,
                CoModulo = dto.CoModulo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,
                NoTipoPersona = dto.NoTipoPersona,



            }.SetValueDefault(dto);
        }


    }
}
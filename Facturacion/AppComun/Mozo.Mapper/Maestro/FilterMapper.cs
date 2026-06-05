using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	30/06/2022	Created
///</history>
namespace Mozo.Mappers.Maestro
{
    public static class FilterMapper
    {
        public static FilterEntity? Map(FilterModel dto)
        {
            return dto == null ? null : new FilterEntity()
            {
                CoTipoPersona = dto.CoTipoPersona,
                CoModulo = dto.CoModulo,
                CoTipoDocumento = dto.CoTipoDocumento,


                CoGrupoPadre = dto.CoGrupoPadre,
                CoTipoPadre = dto.CoTipoPadre,
                FlGeneral = dto.FlGeneral,
                CoGrupo = dto.CoGrupo

            }.SetValueFilterDefault(dto);
        }
    }
}
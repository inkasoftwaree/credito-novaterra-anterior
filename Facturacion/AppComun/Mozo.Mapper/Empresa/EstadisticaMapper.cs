using Mozo.Comun.Helper.Global;
using Mozo.Entity.Empresa;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	31/03/2022	Created
///</history>
namespace Mozo.Mappers.Empresa
{
    public static class EstadisticaMapper
    {
        public static EstadisticaEntity? Map(EstadisticaModel dto)
        {
            return dto == null ? null : new EstadisticaEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoEstadistica = dto.CoEstadistica,
                CoGrupo = dto.CoGrupo,
                NoVariable = dto.NoVariable,
                NuValor = dto.NuValor,
                NoGrupo = dto.NoGrupo

            }.SetValueDefault(dto);
        }

        public static EstadisticaModel? Map(EstadisticaEntity dto)
        {
            return dto == null ? null : new EstadisticaModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoEstadistica = dto.CoEstadistica,
                CoGrupo = dto.CoGrupo,
                NoVariable = dto.NoVariable,
                NuValor = dto.NuValor,
                NoGrupo = dto.NoGrupo

            }.SetValueDefault(dto);
        }


    }
}
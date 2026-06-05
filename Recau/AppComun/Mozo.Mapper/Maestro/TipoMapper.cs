using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;

namespace Mozo.Mappers.Maestro
{
    public static class TipoMapper
    {

        public static TipoEntity? Map(TipoModel dto)
        {
            return dto == null ? null : new TipoEntity()
            {
                CoModulo = dto.CoModulo,
                CoGrupo = dto.CoGrupo,
                CoTipo = dto.CoTipo,
                NoTipo = dto.NoTipo,
                NoSigla = dto.NoSigla,
                NoIcono = dto.NoIcono,
                TxDescripcion = dto.TxDescripcion,
                FlDefault = dto.FlDefault,
                FlGeneral = dto.FlGeneral,
                NuOrden = dto.NuOrden,
                NoValor = dto.NoValor,
                NoColor = dto.NoColor,
                CoGrupoPadre = dto.CoGrupoPadre,
                CoTipoPadre = dto.CoTipoPadre,
                NoComando = dto.NoComando,

                QtHijo = dto.QtHijo,
                NoGrupo = dto.NoGrupo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,

                CoSubGrupo = dto.CoSubGrupo,
                NuSubOrden = dto.NuSubOrden,
                CoSubTipo = dto.CoSubTipo,
                NoSubTipo = dto.NoSubTipo,
                NoSubValor = dto.NoSubValor,
                NoSubSigla = dto.NoSubSigla,

                Filter = FilterMapper.Map(dto.Filter)


            }.SetValueDefault(dto);
        }

        public static TipoModel? Map(TipoEntity dto)
        {
            return dto == null ? null : new TipoModel()
            {
                CoModulo = dto.CoModulo,
                CoGrupo = dto.CoGrupo,
                CoTipo = dto.CoTipo,
                NoTipo = dto.NoTipo,
                NoSigla = dto.NoSigla,
                NoIcono = dto.NoIcono,
                TxDescripcion = dto.TxDescripcion,
                FlDefault = dto.FlDefault,
                FlGeneral = dto.FlGeneral,
                NuOrden = dto.NuOrden,
                NoValor = dto.NoValor,
                NoColor = dto.NoColor,
                CoGrupoPadre = dto.CoGrupoPadre,
                CoTipoPadre = dto.CoTipoPadre,
                NoComando = dto.NoComando,

                QtHijo = dto.QtHijo,
                NoGrupo = dto.NoGrupo,
                NoModulo = dto.NoModulo,
                NoModuloDescripcion = dto.NoModuloDescripcion,

                CoSubGrupo = dto.CoSubGrupo,
                NuSubOrden = dto.NuSubOrden,
                CoSubTipo = dto.CoSubTipo,
                NoSubTipo = dto.NoSubTipo,
                NoSubValor = dto.NoSubValor,
                NoSubSigla = dto.NoSubSigla,
            }.SetValueDefault(dto);
        }

    }
}

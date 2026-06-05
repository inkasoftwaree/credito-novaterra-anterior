using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;

namespace Mozo.Mappers.Maestro
{
    public static class ParametroMapper
    {

        public static ParametroEntity? Map(ParametroModel dto)
        {
            return dto == null ? null : new ParametroEntity()
            {
                CoModuloParametro = dto.CoModuloParametro,
                CoParametro = dto.CoParametro,
                NoCampo = dto.NoCampo,
                NuOrden = dto.NuOrden,
                NoValor = dto.NoValor,
                TxDescripcion = dto.TxDescripcion,
                NoSigla = dto.NoSigla,
                CoModulo = dto.CoModulo

            }.SetValueDefault(dto);
        }

        public static ParametroModel? Map(ParametroEntity dto)
        {
            return dto == null ? null : new ParametroModel()
            {
                CoModuloParametro = dto.CoModuloParametro,
                CoParametro = dto.CoParametro,
                NoCampo = dto.NoCampo,
                NuOrden = dto.NuOrden,
                NoValor = dto.NoValor,
                TxDescripcion = dto.TxDescripcion,
                NoSigla = dto.NoSigla,
                CoModulo = dto.CoModulo

            }.SetValueDefault(dto);
        }

    }
}

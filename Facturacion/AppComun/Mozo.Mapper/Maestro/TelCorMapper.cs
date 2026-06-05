using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model;

namespace Mozo.Mappers.Maestro
{
    public static class TelCorMapper
    {

        public static TelCorEntity? Map(TelCorModel dto)
        {
            return dto == null ? null : new TelCorEntity()
            {
                CoTelCor = dto.CoTelCor,
                CoOrigen = dto.CoOrigen,
                CoPersona = dto.CoPersona,
                CoTipo = dto.CoTipo,
                NoTipo = dto.NoTipo,
                CoClasificacion = dto.CoClasificacion,
                NoTelCor = dto.NoTelCor,

                FlWhatsapp = dto.FlWhatsapp,
                FlTelegram = dto.FlTelegram,



            }.SetValueDefault(dto);
        }

        public static TelCorModel? Map(TelCorEntity dto)
        {
            return dto == null ? null : new TelCorModel()
            {
                CoTelCor = dto.CoTelCor,
                CoOrigen = dto.CoOrigen,
                CoPersona = dto.CoPersona,
                CoTipo = dto.CoTipo,

                NoTipo = dto.NoTipo,
                CoClasificacion = dto.CoClasificacion,
                NoTelCor = dto.NoTelCor,

                FlWhatsapp = dto.FlWhatsapp,
                FlTelegram = dto.FlTelegram,

            }.SetValueDefault(dto);
        }

    }
}

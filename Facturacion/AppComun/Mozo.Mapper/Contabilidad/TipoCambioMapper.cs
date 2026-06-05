using Mozo.Comun.Helper.Global;
using Mozo.Entity.Contabilidad;
using Mozo.Model.Contabilidad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	15/10/2021	Created
///</history>
namespace Mozo.Mappers.Contabilidad
{
    public static class TipoCambioMapper
    {
        public static TipoCambioEntity? Map(TipoCambioModel dto)
        {
            return dto == null ? null : new TipoCambioEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoTipoCambio = dto.CoTipoCambio,
                CoMoneda = dto.CoMoneda,
                FeTipoCambio = dto.FeTipoCambio.FechaBd(),
                SsTipoCambioCompra = dto.SsTipoCambioCompra,
                SsTipoCambioVenta = dto.SsTipoCambioVenta,
                NoMoneda = dto.NoMoneda,
                NoMonedaSigla = dto.NoMonedaSigla,
                FeTipoCambioMes = dto.FeTipoCambioMes.FechaBd(),
                FlAutomatico = dto.FlAutomatico
            }.SetValueDefault(dto);
        }

        public static TipoCambioModel? Map(TipoCambioEntity dto)
        {
            return dto == null ? null : new TipoCambioModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoTipoCambio = dto.CoTipoCambio,
                CoMoneda = dto.CoMoneda,
                FeTipoCambio = dto.FeTipoCambio,
                SsTipoCambioCompra = dto.SsTipoCambioCompra,
                SsTipoCambioVenta = dto.SsTipoCambioVenta,
                NoMoneda = dto.NoMoneda,
                NoMonedaSigla = dto.NoMonedaSigla,
                FeTipoCambioMes = dto.FeTipoCambioMes,
                FlAutomatico = dto.FlAutomatico

            }.SetValueDefault(dto);
        }


    }
}
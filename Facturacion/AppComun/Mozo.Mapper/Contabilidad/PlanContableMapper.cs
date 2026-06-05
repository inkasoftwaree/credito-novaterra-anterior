using Mozo.Comun.Helper.Global;
using Mozo.Entity.Contabilidad;
using Mozo.Model.Contabilidad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	01/10/2021	Created
///</history>
namespace Mozo.Mappers.Contabilidad
{
    public static class PlanContableMapper
    {
        public static PlanContableEntity? Map(PlanContableModel dto)
        {
            return dto == null ? null : new PlanContableEntity()
            {
                CoPlanContable = dto.CoPlanContable,
                CoElemento = dto.CoElemento,
                CoCuenta = dto.CoCuenta,
                NoCuenta = dto.NoCuenta,
                CoTipoCuenta = dto.CoTipoCuenta,

            }.SetValueDefault(dto);
        }

        public static PlanContableModel? Map(PlanContableEntity dto)
        {
            return dto == null ? null : new PlanContableModel()
            {
                CoPlanContable = dto.CoPlanContable,
                CoElemento = dto.CoElemento,
                CoCuenta = dto.CoCuenta,
                NoCuenta = dto.NoCuenta,
                CoTipoCuenta = dto.CoTipoCuenta,

            }.SetValueDefault(dto);
        }


    }
}
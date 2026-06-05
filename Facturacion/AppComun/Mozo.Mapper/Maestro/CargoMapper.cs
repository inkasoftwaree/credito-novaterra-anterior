using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	27/04/2022	Created
///</history>
namespace Mozo.Mappers.Maestro
{
    public static class CargoMapper
    {
        public static CargoEntity? Map(CargoModel dto)
        {
            return dto == null ? null : new CargoEntity()
            {
                CoCargo = dto.CoCargo,
                CoEmpresa = dto.CoEmpresa,
                CoEntidad = dto.CoEntidad,
                NoCargo = dto.NoCargo,
                NoSigla = dto.NoSigla,

            }.SetValueDefault(dto);
        }

        public static CargoModel? Map(CargoEntity dto)
        {
            return dto == null ? null : new CargoModel()
            {
                CoCargo = dto.CoCargo,
                CoEmpresa = dto.CoEmpresa,
                CoEntidad = dto.CoEntidad,
                NoCargo = dto.NoCargo,
                NoSigla = dto.NoSigla,

            }.SetValueDefault(dto);
        }


    }
}
using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model.Maestro;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	26/04/2022	Created
///</history>
namespace Mozo.Mappers.Maestro
{
    public static class AreaMapper
    {
        public static AreaEntity? Map(AreaModel dto)
        {
            return dto == null ? null : new AreaEntity()
            {
                CoArea = dto.CoArea,
                CoEmpresa = dto.CoEmpresa,
                CoEntidad = dto.CoEntidad,
                CoAreaPadre = dto.CoAreaPadre,
                NoArea = dto.NoArea,
                NoSigla = dto.NoSigla,
                NoDireccion = dto.NoDireccion,
                CoUbigeo = dto.CoUbigeo,
                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,
                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,



            }.SetValueDefault(dto);
        }

        public static AreaModel? Map(AreaEntity dto)
        {
            return dto == null ? null : new AreaModel()
            {
                CoArea = dto.CoArea,
                CoEmpresa = dto.CoEmpresa,
                CoEntidad = dto.CoEntidad,
                CoAreaPadre = dto.CoAreaPadre,
                NoArea = dto.NoArea,
                NoSigla = dto.NoSigla,
                NoDireccion = dto.NoDireccion,
                CoUbigeo = dto.CoUbigeo,
                CoDepartamento = dto.CoDepartamento,
                CoProvincia = dto.CoProvincia,
                CoDistrito = dto.CoDistrito,
                NoDepartamento = dto.NoDepartamento,
                NoProvincia = dto.NoProvincia,
                NoDistrito = dto.NoDistrito,

            }.SetValueDefault(dto);
        }


    }
}
using Mozo.Comun.Helper.Global;
using Mozo.Entity.Empresa;
using Mozo.Model.Empresa;

namespace Mozo.Mappers.Empresa
{
    public static class LocalMapper
    {

        public static LocalEntity? Map(LocalModel dto)
        {
            return dto == null ? null : new LocalEntity()
            {
                CoLocal = dto.CoLocal,
                NoLocal = dto.NoLocal,
                NoCodigoPostal = dto.NoCodigoPostal,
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

        public static LocalModel? Map(LocalEntity dto)
        {
            return dto == null ? null : new LocalModel()
            {
                CoLocal = dto.CoLocal,
                NoLocal = dto.NoLocal,
                NoCodigoPostal = dto.NoCodigoPostal,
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

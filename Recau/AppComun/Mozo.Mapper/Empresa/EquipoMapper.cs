using Mozo.Comun.Helper.Global;
using Mozo.Entity.Empresa;
using Mozo.Mappers.Maestro;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/03/2022	Created
///</history>
namespace Mozo.Mappers.Empresa
{
    public static class EquipoMapper
    {
        public static EquipoEntity? Map(EquipoModel dto)
        {
            return dto == null ? null : new EquipoEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoEquipo = dto.CoEquipo,
                CoPersona = dto.CoPersona,
                NoExtracto = dto.NoExtracto,



            }.SetValueDefault(dto);
        }

        public static EquipoModel? Map(EquipoEntity dto)
        {
            return dto == null ? null : new EquipoModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoEquipo = dto.CoEquipo,
                CoPersona = dto.CoPersona,
                NoExtracto = dto.NoExtracto,


                Persona = PersonaMapper.Map(dto.Persona)



            }.SetValueDefault(dto);
        }


    }
}
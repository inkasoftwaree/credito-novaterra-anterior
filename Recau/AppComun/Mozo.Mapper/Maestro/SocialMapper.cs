using Mozo.Comun.Helper.Global;
using Mozo.Entity.Maestro;
using Mozo.Model;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	06/10/2022	Created
///</history>
namespace Mozo.Mappers.Maestro
{
    public static class SocialMapper
    {
        public static SocialEntity? Map(SocialModel dto)
        {
            return new SocialEntity()
            {
                CoSocial = dto.CoSocial,
                CoEmpresa = dto.CoEmpresa,
                CoPersona = dto.CoPersona,
                CoOrigen = dto.CoOrigen,
                CoTipo = dto.CoTipo,
                NoUrl = dto.NoUrl,

                NoTipo = dto.NoTipo,
                NoIcono = dto.NoIcono,


            }.SetValueDefault(dto);
        }

        public static SocialModel? Map(SocialEntity dto)
        {
            return dto == null ? null : new SocialModel()
            {
                CoSocial = dto.CoSocial,
                CoEmpresa = dto.CoEmpresa,
                CoPersona = dto.CoPersona,
                CoOrigen = dto.CoOrigen,
                CoTipo = dto.CoTipo,
                NoUrl = dto.NoUrl,

                NoTipo = dto.NoTipo,
                NoIcono = dto.NoIcono,

            }.SetValueDefault(dto);
        }


    }
}
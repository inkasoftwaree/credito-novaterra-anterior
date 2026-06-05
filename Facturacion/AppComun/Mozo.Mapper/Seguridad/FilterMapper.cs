using Mozo.Comun.Helper.Global;
using Mozo.Entity.Seguridad;
using Mozo.Model.Seguridad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	30/06/2022	Created
///</history>
namespace Mozo.Mappers.Seguridad
{
    public static class FilterMapper
    {
        public static FilterEntity? Map(FilterModel dto)
        {
            return dto == null ? null : new FilterEntity()
            {



            }.SetValueFilterDefault(dto);
        }
    }
}
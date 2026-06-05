using Mozo.Comun.Helper.Global;
using Mozo.Entity.Empresa;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	26/09/2022	Created
///</history>
namespace Mozo.Mappers.Empresa
{
    public static class ServicioCaracteristicaMapper
    {
        public static ServicioCaracteristicaEntity? Map(ServicioCaracteristicaModel dto)
        {
            return new ServicioCaracteristicaEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoServicioCaracteristica = dto.CoServicioCaracteristica,
                CoServicio = dto.CoServicio,
                NuOrden = dto.NuOrden,
                NoTitulo = dto.NoTitulo,
                TxDescripcion = dto.TxDescripcion,
                NoExtension = dto.NoExtension,
                NoArchivo = dto.NoArchivo,

            }.SetValueDefault(dto);
        }

        public static ServicioCaracteristicaModel? Map(ServicioCaracteristicaEntity dto)
        {
            return dto == null ? null : new ServicioCaracteristicaModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoServicioCaracteristica = dto.CoServicioCaracteristica,
                CoServicio = dto.CoServicio,
                NuOrden = dto.NuOrden,
                NoTitulo = dto.NoTitulo,
                TxDescripcion = dto.TxDescripcion,
                NoExtension = dto.NoExtension,
                NoArchivo = dto.NoArchivo,

            }.SetValueDefault(dto);
        }


    }
}
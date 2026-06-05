using Mozo.Comun.Helper.Global;
using Mozo.Entity.Empresa;
using Mozo.Model.Empresa;
namespace Mozo.Mappers.Empresa
{
    public static class ServicioMapper
    {
        public static ServicioEntity? Map(ServicioModel dto)
        {
            return dto == null ? null : new ServicioEntity()
            {
                CoServicio = dto.CoServicio,
                CoTipo = dto.CoTipo,
                CoSubTipo = dto.CoSubTipo,
                NoTipo = dto.NoTipo,
                NoSubTipo = dto.NoSubTipo,
                TxDescripcion = dto.TxDescripcion,
                TxDescripcionCorta = dto.TxDescripcionCorta,
                FlMuestraImagen = dto.FlMuestraImagen,
                NoTitulo = dto.NoTitulo,

                NoDescripcionTipo = dto.NoDescripcionTipo,
                NoDescripcionSubTipo = dto.NoDescripcionSubTipo,


                //Archivo = dto.Archivo == null ? null : new ArchivoEntity()
                //{
                //    BlArchivo = dto.Archivo.BlArchivo,
                //    NoArchivo = dto.Archivo.NoArchivo,
                //    NoExtension = dto.Archivo.NoExtension,
                //},
            }.SetValueDefault(dto);
        }

        public static ServicioModel? Map(ServicioEntity dto)
        {
            return dto == null ? null : new ServicioModel()
            {
                CoServicio = dto.CoServicio,
                CoTipo = dto.CoTipo,
                CoSubTipo = dto.CoSubTipo,
                NoTipo = dto.NoTipo,
                NoSubTipo = dto.NoSubTipo,
                TxDescripcion = dto.TxDescripcion,
                TxDescripcionCorta = dto.TxDescripcionCorta,
                FlMuestraImagen = dto.FlMuestraImagen,
                NoTitulo = dto.NoTitulo,

                NoDescripcionTipo = dto.NoDescripcionTipo,
                NoDescripcionSubTipo = dto.NoDescripcionSubTipo,
                //Archivo = dto.Archivo == null ? null : new ArchivoModel()
                //{
                //    BlArchivo = dto.Archivo.BlArchivo,
                //    NoArchivo = dto.Archivo.NoArchivo,
                //    NoExtension = dto.Archivo.NoExtension,
                //},
            }.SetValueDefault(dto);
        }


    }
}
using Mozo.Comun.Helper.Global;
using Mozo.Entity.Empresa;
using Mozo.Model.Empresa;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10/04/2022	Created
///</history>
namespace Mozo.Mappers.Empresa
{
    public static class ImagenWebMapper
    {
        public static ImagenWebEntity? Map(ImagenWebModel dto)
        {
            return dto == null ? null : new ImagenWebEntity()
            {
                CoEmpresa = dto.CoEmpresa,
                CoImagenWeb = dto.CoImagenWeb,
                NoImagenWeb = dto.NoImagenWeb,
                TxDescripcion = dto.TxDescripcion,


                NuAncho = dto.NuAncho,
                NuLargo = dto.NuLargo,
                NoExtension = dto.NoExtension,
                NoArchivo = dto.NoArchivo,

            }.SetValueDefault(dto);
        }

        public static ImagenWebModel? Map(ImagenWebEntity dto)
        {
            return dto == null ? null : new ImagenWebModel()
            {
                CoEmpresa = dto.CoEmpresa,
                CoImagenWeb = dto.CoImagenWeb,
                NoImagenWeb = dto.NoImagenWeb,
                TxDescripcion = dto.TxDescripcion,
                NuAncho = dto.NuAncho,
                NuLargo = dto.NuLargo,
                NoExtension = dto.NoExtension,
                NoArchivo = dto.NoArchivo,

            }.SetValueDefault(dto);
        }


    }
}
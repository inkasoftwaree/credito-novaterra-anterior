///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Entity.Inventario
{
    public class FilterEntity : BaseFilterEntity
    {
        public int? CoArticulo { get; set; }
        public int? CoFamilia { get; set; }
        public int? CoClase { get; set; }
        public int? CoArticuloNorma { get; set; }
        public int? CoMarca { get; set; }
        public int? CoProveedor { get; set; }

        public int? CoLocal { get; set; }
        public int? CoAlmacen { get; set; }

        public int? CoSegmentoGrupo { get; set; }
        public int? CoSegmento { get; set; }


        public int? CoCompra { get; set; }
        public int? CoVenta { get; set; }


    }

}


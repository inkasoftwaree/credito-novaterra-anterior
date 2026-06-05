///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	18/09/2022	Created
///</history>
namespace Mozo.Entity.Inventario
{
    public partial class ArticuloPrecioEntity : BaseEntity
    {
        public int? CoArticuloPrecio { get; set; }
        public int? CoTipoPrecio { get; set; }
        public int? CoArticulo { get; set; }
        public decimal? PqMargen { get; set; }
    }

    public partial class ArticuloPrecioEntity
    {
        public string NoTipoPrecio { get; set; }
        public decimal? SsPrecio { get; set; }
        public int? FlDefault { get; set; }

    }
}
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	12/08/2022	Created
///</history>
namespace Mozo.Entity.Inventario
{
    public class ArticuloRevisionLikeEntity : BaseEntity
    {
        public int? CoArticuloRevisionLike { get; set; }
        public int? CoArticuloRevision { get; set; }
        public int? NuYes { get; set; }
        public int? NuNot { get; set; }
    }
}
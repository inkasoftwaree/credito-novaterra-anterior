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
    public class ArticuloRevisionEntity : BaseEntity
    {
        public int? CoArticulo { get; set; }
        public int? CoArticuloRevision { get; set; }
        public int? CoCliente { get; set; }
        public string TxRevision { get; set; }
        public string NoPros { get; set; }
        public string NoCons { get; set; }
        public int? NuEstrella { get; set; }
    }
}
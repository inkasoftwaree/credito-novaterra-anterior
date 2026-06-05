///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	09/08/2022	Created
///</history>
namespace Mozo.Entity.Inventario
{
    public class MarcaEntity : BaseEntity
    {
        public int? CoMarca { get; set; }
        public int? NuOrden { get; set; }
        public string NoMarca { get; set; }
        public string TxDescripcion { get; set; }

    }
}
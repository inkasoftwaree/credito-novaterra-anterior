///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Entity.Facturacion
{
    public class FilterEntity : BaseFilterEntity
    {
        public int? CoTipoDocumento { get; set; }
        public int? CoCliente { get; set; }
        public int? NuNotaSalida { get; set; }

        public int? CoProveedor { get; set; }
        public int? CoModoPago { get; set; }

    }

}


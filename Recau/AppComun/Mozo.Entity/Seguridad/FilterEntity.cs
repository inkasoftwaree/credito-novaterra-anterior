///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Entity.Seguridad
{
    public class FilterEntity : BaseFilterEntity
    {
        public int? FlVencio { get; set; }
        public int? CoEtapa { get; set; }
        public string NoManzana { get; set; }
        public int? CoModoPago { get; set; }
        public int? FlBono { get; set; }
        public int? CoProyecto { get; set; }
    }

}


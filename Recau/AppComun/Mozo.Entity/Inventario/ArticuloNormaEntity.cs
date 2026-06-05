///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	09/09/2022	Created
///</history>
namespace Mozo.Entity.Inventario
{
    public partial class ArticuloNormaEntity : BaseEntity
    {
        public int? CoSegmentoGrupo { get; set; }
        public int? CoSegmento { get; set; }
        public int? CoFamilia { get; set; }
        public int? CoClase { get; set; }
        public int? CoArticuloNorma { get; set; }
        public string NoArticuloNorma { get; set; }
        public string NoArticuloNormaSimple { get; set; }
        public string CoSunat { get; set; }
        public int? FlGeneral { get; set; }
    }
    public partial class ArticuloNormaEntity
    {
        public string NoSegmentoGrupo { get; set; }
        public string NoSegmento { get; set; }
        public string NoFamilia { get; set; }
        public string NoClase { get; set; }
        public FilterEntity Filter { get; set; }
    }
}
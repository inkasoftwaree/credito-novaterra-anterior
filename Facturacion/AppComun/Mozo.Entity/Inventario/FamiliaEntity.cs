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
    public partial class FamiliaEntity : BaseEntity
    {
        public int? CoSegmentoGrupo { get; set; }
        public int? CoSegmento { get; set; }
        public int? CoFamilia { get; set; }
        public string NoFamilia { get; set; }
        public string CoSunat { get; set; }
        public int? FlGeneral { get; set; }
        public string NoFamiliaSimple { get; set; }
    }
    public partial class FamiliaEntity
    {
        public string NoSegmentoGrupo { get; set; }
        public string NoSegmento { get; set; }

        public FilterEntity Filter { get; set; }

    }
}
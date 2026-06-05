///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	06/10/2022	Created
///</history>
namespace Mozo.Entity.Maestro
{
    public partial class SocialEntity : BaseEntity
    {
        public int? CoSocial { get; set; }
        public int? CoPersona { get; set; }
        public int? CoOrigen { get; set; }
        public int? CoTipo { get; set; }
        public string NoUrl { get; set; }
    }
    public partial class SocialEntity
    {
        public string NoTipo { get; set; }
        public string NoIcono { get; set; }
    }
}
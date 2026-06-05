///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Entity.Maestro
{

    public class FilterEntity : BaseFilterEntity
    {
        public int? CoTipoPersona { get; set; }
        public int? CoModulo { get; set; }
        public int? CoTipoDocumento { get; set; }

        /*Tipo*/
        public int? CoGrupoPadre { get; set; }
        public int? CoTipoPadre { get; set; }
        public int? FlGeneral { get; set; }
        public int? CoGrupo { get; set; }


    }

}


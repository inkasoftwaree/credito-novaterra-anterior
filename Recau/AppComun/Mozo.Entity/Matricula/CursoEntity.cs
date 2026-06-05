///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[-]	18/03/2021	Created
///</history>

namespace Mozo.Entity.Matricula;

public class CursoEntity : BaseEntity
{
    public int? CoCurso { get; set; }
    public string NoCurso { get; set; }
    public int? QtHora { get; set; }
    public string TxDescripcion { get; set; }
    public int? CoCategoria { get; set; }
    public string NoCategoria { get; set; }
}
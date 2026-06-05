///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[-]	10/04/2021	Created
///</history>

namespace Mozo.Entity.Matricula;

public class MatriculaProgramaEntity : BaseEntity
{
    public int? CoMatriculaPrograma { get; set; }
    public int? CoMatricula { get; set; }
    public int? CoPrograma { get; set; }
    public int? CoCurso { get; set; }


    public string NuAula { get; set; }
    public int? QtHora { get; set; }
    public int? QtMaxAlumno { get; set; }

    public string TxDescripcionPrograma { get; set; }
    public string NoCurso { get; set; }
    public string TxDescripcionCurso { get; set; }
    public string NoProfesor { get; set; }

    public string NoSede { get; set; }
}
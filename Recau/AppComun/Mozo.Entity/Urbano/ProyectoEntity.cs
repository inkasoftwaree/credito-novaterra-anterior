///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>

namespace Mozo.Entity.Urbano;

public class ProyectoEntity : BaseEntity
{
    public int? CoProyecto { get; set; }
    public string NoProyecto { get; set; }
    public string NoDireccion { get; set; }

    public string NuPartida { get; set; }
    //public string CoUbigeo { get; set; }
}
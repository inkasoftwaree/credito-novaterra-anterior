///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Entity;

public partial class BaseFilterEntity
{
    public int? CoEmpresa { get; set; }
    public string FeInicio { get; set; }
    public string FeFinal { get; set; }
    public int? CoEstReg { get; set; }
    public string NoInputSearch { get; set; }
    public int? PageSize { get; set; }
    public int? PageIndex { get; set; }
}
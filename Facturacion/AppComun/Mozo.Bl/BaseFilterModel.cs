using System.Text.Json.Serialization;

using Mozo.Model.Seguridad;
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Model;

[Serializable]
public partial class BaseFilterModel
{
    private int? _CoEmpresa;
    [JsonPropertyName("CoEmpresa")]
    public int? CoEmpresa
    {
        get
        {
            if (_CoEmpresa != null)
            {
                return _CoEmpresa;
            }
            else
            {
                return GlobalWin.Credential.CoEmpresa;
            }
        }
        set
        {

            _CoEmpresa = value;
        }
    }
    [JsonPropertyName("FeInicio")] public string FeInicio { get; set; }
    [JsonPropertyName("FeFinal")] public string FeFinal { get; set; }
    [JsonPropertyName("CoEstReg ")] public int? CoEstReg { get; set; }
    [JsonPropertyName("NoInputSearch")] public string NoInputSearch { get; set; }


    private int? _pageSize;
    [JsonPropertyName("PageSize")]
    public int? PageSize
    {
        get
        {
            if (_pageSize == null)
                return 20;
            return _pageSize;
        }
        set => _pageSize = value;
    }

    private int? _pageIndex;
    [JsonPropertyName("PageIndex")]
    public int? PageIndex
    {
        get
        {
            if (_pageIndex == null)
                return 0;
            return _pageIndex;
        }
        set => _pageIndex = value;
    }
}
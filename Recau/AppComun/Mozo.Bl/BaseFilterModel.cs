using System.Text.Json.Serialization;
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
    [JsonPropertyName("CoEmpresa")] public int? CoEmpresa { get; set; }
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
                return 10;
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
///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	21/09/2021	Created
///</history>

namespace Mozo.Entity.Facturacion;

public partial class CorrelativoEntity : BaseEntity
{
    public int? CoCorrelativo { get; set; }
    public int? CoLocal { get; set; }
    public int? CoTipoDocumento { get; set; }
    public string NuSerie { get; set; }
    public int? NuDocumento { get; set; }
    public int? FlDefecto { get; set; }
}

public partial class CorrelativoEntity
{
    public string NoLocal { get; set; }
    public string TipoDocumentoTributario { get; set; }
    public string TipoDocumentoTributarioSigla { get; set; }
}
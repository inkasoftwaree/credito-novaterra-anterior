using Mozo.Model.Maestro;
using System.Text.Json.Serialization;
using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	16/11/2021	Created
///</history>
namespace Mozo.Model.Urbano
{

    [Serializable]
    public partial class CreditoModel : BaseModel
    {
        [BasicAttr][JsonPropertyName("CoProyecto")] public int? CoProyecto { get; set; }
        [BasicAttr][JsonPropertyName("CoCredito")] public int? CoCredito { get; set; }
        [BasicAttr][JsonPropertyName("CoCliente")] public int? CoCliente { get; set; }
        [BasicAttr][JsonPropertyName("CoEtapa")] public int? CoEtapa { get; set; }
        [BasicAttr][JsonPropertyName("CoLote")] public int? CoLote { get; set; }
        [JsonPropertyName("FeCredito")] public string? FeCredito { get; set; }
        [BasicAttr][JsonPropertyName("CoModoPago")] public int? CoModoPago { get; set; }
        [JsonPropertyName("SsMonto")] public decimal? SsMonto { get; set; }       
        [JsonPropertyName("CoVendedor")] public int? CoVendedor { get; set; }
        [JsonPropertyName("NoManzana")] public string? NoManzana { get; set; }
    }

    public partial class CreditoModel
    {
        [JsonPropertyName("Lote")] public LoteModel? Lote { get; set; }
        [JsonPropertyName("Cliente")] public PersonaModel? Cliente { get; set; }
        [JsonPropertyName("Vendedor")] public PersonaModel? Vendedor { get; set; }

        [JsonPropertyName("Pago")] public DocPagoModel? Pago { get; set; }


        #region Property Query Fields Join

        [JsonPropertyName("NoModoPago")] public string? NoModoPago { get; set; }

        [JsonPropertyName("SsTotalPago")] public decimal? SsTotalPago { get; set; }

        #endregion



        #region Property Fields Title
        [JsonPropertyName("NoProyecto")] public string? NoProyecto { get; set; }
        [JsonPropertyName("NoEtapa")] public string? NoEtapa { get; set; }

        #endregion

        public string? Cliente_NoDocumento => Cliente.NuDocumento != null ? string.Concat(Cliente.NoTipoDocumentoSigla, " ", Cliente.NuDocumento) : null;

        public string? Cliente_NoNombreCompleto => Cliente.NoPersona != null ? string.Concat(Cliente.NoPersona, " ", Cliente.NoApellidoP, " ", Cliente.NoApellidoM) : null;

        public string? Vendedor_NoNombreCompleto => Vendedor.NoPersona != null ? string.Concat(Vendedor.NoPersona, " ", Vendedor.NoApellidoP, " ", Vendedor.NoApellidoM) : null;


        public string? Cliente_NoNombreCompletoAndNoDocumento => Cliente.NoPersona != null ? string.Concat(Cliente.NoPersona, " ", Cliente.NoApellidoP, " ", Cliente.NoApellidoM," - ", Cliente.NoTipoDocumentoSigla, " ", Cliente.NuDocumento) : null;
        public string? Lote_NoManzana => Lote.NoManzana;

        public int? Lote_NuLote => Lote.NuLote;


        public string? Pago_NuDocumento => Pago.NuDocumento;
        public string? Pago_FeDocumento => Pago.FeDocumento.FechaHora();

        public string? Pago_NuDocumentoCredito => Pago.NuDocumentoCredito;
        public string? Pago_FeDocumentoCredito => Pago.FeDocumentoCredito.FechaHora();

        public string? Pago_NoBanco => Pago.NoBanco;
        public string? Pago_FeOperacion => Pago.FeOperacion.FechaHora();
        public string? Pago_NuOperacion => Pago.NuOperacion;
        public string? Pago_NuSubOperacion => Pago.NuSubOperacion;
        public decimal? Pago_SsMonto => Pago.SsMonto;

        public string? Pago_NoEstReg => Pago.NoEstReg;

        public string? Pago_NoTipoPago => Pago.NoTipoPago;


        public string? Pago_NoTipoPago2 => Pago.NoTipoPago2;



    }
}
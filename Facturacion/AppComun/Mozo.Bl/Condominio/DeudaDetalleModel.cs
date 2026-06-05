using System.Text.Json.Serialization;

using static Mozo.Comun.Helper.Global.Glo;

///<summary>
///
///</summary>
///<remarks>
///</remarks>
///<history>
/// t[Jonatan Abregu]	10-04-2020	Created
///</history>
namespace Mozo.Model.Condominio;

[Serializable]
public class DeudaDetalleModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoDeudaDetalle")]
    public int? CoDeudaDetalle { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoDeuda")]
    public int? CoDeuda { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoBanco")]
    public int? CoBanco { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoPago")]
    public int? CoTipoPago { get; set; }

    [JsonPropertyName("FlIngreso")] public int? FlIngreso { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoPeriodo")]
    public int? CoPeriodo { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoConsumo")]
    public int? CoConsumo { get; set; }

    [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }


    [JsonPropertyName("SsMontoConsumoAcordado")]
    public decimal? SsMontoConsumoAcordado { get; set; }

    [JsonPropertyName("SsMontoConsumoSinAcordar")]
    public decimal? SsMontoConsumoSinAcordar { get; set; }

    [JsonPropertyName("SsMontoConsumoPagoAcordado")]
    public decimal? SsMontoConsumoPagoAcordado { get; set; }

    [JsonPropertyName("SsMontoConsumoPagoSinAcordar")]
    public decimal? SsMontoConsumoPagoSinAcordar { get; set; }

    [JsonPropertyName("SsMontoConsumoPago")]
    public decimal? SsMontoConsumoPago { get; set; }

    [JsonPropertyName("SsMontoConsumo")] public decimal? SsMontoConsumo { get; set; }
    [JsonPropertyName("FePago")] public string FePago { get; set; }

    [JsonPropertyName("NoCuentaBancaria")] public string NoCuentaBancaria { get; set; }

    [JsonPropertyName("NoCuentaContable")] public string NoCuentaContable { get; set; }
    [JsonPropertyName("NoBanco")] public string NoBanco { get; set; }
    [JsonPropertyName("NoTipoPago")] public string NoTipoPago { get; set; }

    [JsonPropertyName("NoTipoServicio")] public string NoTipoServicio { get; set; }


    //[JsonPropertyName("NoCategoria")] public string NoCategoria { get; set; }
    //[JsonPropertyName("NoSubCategoria")] public string NoSubCategoria { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoPredio")]
    public int? CoPredio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoServicio")]
    public int? CoTipoServicio { get; set; }

    [JsonPropertyName("FlAcordadoInquilino")]
    public int? FlAcordadoInquilino { get; set; }


    [BasicAttr]
    [JsonPropertyName("CoCuenta")]
    public int? CoCuenta { get; set; }

    //Sistema de gastos
    [BasicAttr]
    [JsonPropertyName("CoMovimiento")]
    public int? CoMovimiento { get; set; }


    [JsonPropertyName("CoCondominio")] public int? CoCondominio { get; set; }
    [JsonPropertyName("NoCondominio")] public string NoCondominio { get; set; }

    [JsonPropertyName("NoDireccion")] public string NoDireccion { get; set; }

    //[JsonPropertyName("CoUbigeo")] public string CoUbigeo { get; set; }
    //[JsonPropertyName("CoDepartamento")] public string CoDepartamento { get; set; }
    //[JsonPropertyName("CoProvincia")] public string CoProvincia { get; set; }
    //[JsonPropertyName("CoDistrito")] public string CoDistrito { get; set; }
    //[JsonPropertyName("NoDepartamento")] public string NoDepartamento { get; set; }
    //[JsonPropertyName("NoProvincia")] public string NoProvincia { get; set; }
    //[JsonPropertyName("NoDistrito")] public string NoDistrito { get; set; }
    [JsonPropertyName("CoTipoPredio")] public int? CoTipoPredio { get; set; }

    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }


    [JsonPropertyName("Consumo")] public ConsumoModel Consumo { get; set; }
}
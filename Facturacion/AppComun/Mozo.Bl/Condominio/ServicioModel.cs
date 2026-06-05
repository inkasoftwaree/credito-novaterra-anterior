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
public class ServicioModel : BaseModel
{
    [BasicAttr]
    [JsonPropertyName("CoCondominio")]
    public int? CoCondominio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoServicio")]
    public int? CoServicio { get; set; }


    [JsonPropertyName("FlAcordadoInquilino")]
    public int? FlAcordadoInquilino { get; set; }

    [JsonPropertyName("NoCondominio")] public string NoCondominio { get; set; }

    [JsonPropertyName("CoCategoriaSubCategoria")]
    public string CoCategoriaSubCategoria { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoEdificio")]
    public int? CoEdificio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoPredio")]
    public int? CoPredio { get; set; }

    [BasicAttr]
    [JsonPropertyName("CoTipoServicio")]
    public int? CoTipoServicio { get; set; }

    [JsonPropertyName("NuLecturaInicial")] public decimal? NuLecturaInicial { get; set; }

    [JsonPropertyName("FeLecturaInicial")] public string FeLecturaInicial { get; set; }
    [JsonPropertyName("NuOrden")] public int? NuOrden { get; set; }

    [JsonPropertyName("NoCalculo")] public string NoCalculo { get; set; }

    //[JsonPropertyName("NoTipoPredioIncluye")] public string NoTipoPredioIncluye { get; set; }

    [JsonPropertyName("CoCuenta")] public int? CoCuenta { get; set; }

    [JsonPropertyName("NoCuenta")] public string NoCuenta { get; set; }

    [JsonPropertyName("NoTipoServicio")] public string NoTipoServicio { get; set; }

    [JsonPropertyName("NoTipoServicioPadre")]
    public string NoTipoServicioPadre { get; set; }


    [JsonPropertyName("NoEdificio")] public string NoEdificio { get; set; }

    //[JsonPropertyName("ServicioCalculoCol")] public List<BeServicioCalculo> ServicioCalculoCol { get; set; }

    [JsonPropertyName("NuMedidorElectrico")]
    public string NuMedidorElectrico { get; set; }

    [JsonPropertyName("NuArea")] public decimal? NuArea { get; set; }


    [JsonPropertyName("NuMedidorAgua")] public string NuMedidorAgua { get; set; }

    [JsonPropertyName("NuEdificio")] public string NuEdificio { get; set; }


    [JsonPropertyName("NuPiso")] public int? NuPiso { get; set; }

    [JsonPropertyName("NuPredio")] public string NuPredio { get; set; }

    [JsonPropertyName("NuLecturaAnterior")]
    public decimal? NuLecturaAnterior { get; set; }


    [JsonPropertyName("SsMontoConsumo")] public decimal? SsMontoConsumo { get; set; }

    [JsonPropertyName("NuLecturaConsumo")] public decimal? NuLecturaConsumo { get; set; }


    [JsonPropertyName("CoPeriodo")] public int? CoPeriodo { get; set; }

    [JsonPropertyName("CoTipoServicioPadre")]
    public int? CoTipoServicioPadre { get; set; }
    // TrfServicio.CoTipoServicioPadre,


    [JsonPropertyName("NuLecturaConsumoEdificio")]
    public decimal? NuLecturaConsumoEdificio { get; set; }
    //Flags

    [JsonPropertyName("EdificioVista")] public EdificioVistaModel EdificioVista { get; set; }
    [JsonPropertyName("PredioVista")] public PredioVistaModel PredioVista { get; set; }
    [JsonPropertyName("EdificioProceso")] public EdificioProcesoModel EdificioProceso { get; set; }
    [JsonPropertyName("PredioProceso")] public PredioProcesoModel PredioProceso { get; set; }

    //[JsonPropertyName("GastoCoPlantilla")] public int? GastoCoPlantilla { get; set; }
    //[JsonPropertyName("GastoNoPlantilla")] public string GastoNoPlantilla { get; set; }


    [JsonPropertyName("CoTipoPredio")] public int? CoTipoPredio { get; set; }
    [JsonPropertyName("CoCalculo")] public int? CoCalculo { get; set; }
    [JsonPropertyName("TxDescripcion")] public string TxDescripcion { get; set; }


    [JsonPropertyName("QtArea")] public int? QtArea { get; set; }

    [JsonPropertyName("FlAlquilado")] public int? FlAlquilado { get; set; }

    [JsonPropertyName("FlComprobantePago")]
    public int? FlComprobantePago { get; set; }

    [JsonPropertyName("CoPredioAlquiler")] public int? CoPredioAlquiler { get; set; }

    [JsonPropertyName("NuDocumentoInquilino")]
    public string NuDocumentoInquilino { get; set; }

    [JsonPropertyName("NoCompletoInquilino")]
    public string NoCompletoInquilino { get; set; }

    [JsonPropertyName("NoTipoDocumentoSiglaInquilino")]
    public string NoTipoDocumentoSiglaInquilino { get; set; }

    [JsonPropertyName("NoTipoPredio")] public string NoTipoPredio { get; set; }


    [JsonPropertyName("FlOpciones")] public int? FlOpciones { get; set; } // VErficar despues borrar
}

//public interface IVista
//{
//    int? TieneMontoPorDefecto { get; set; }
//    int? TieneLecturaInicial { get; set; }
//    int? TieneServicioPadre { get; set; }
//}

//[Serializable()]
//public class Predio
//{

//    [JsonPropertyName("CoTipoPredio")] public int? CoTipoPredio { get; set; } = null;// Para edificio y predio

//    [JsonPropertyName("MedidorInicialEdificio")] public int? MedidorInicialEdificio { get; set; } = null; // Solo para edificio
//    //[JsonPropertyName("MontoIngresoEdificio")] public int? MontoIngresoEdificio { get; set; } = null;  // Solo para edificio

//    [JsonPropertyName("MedidorPredio")] public int? MedidorPredio { get; set; } = null; // Solo para predio
//    [JsonPropertyName("MontoPredio")] public int? MontoPredio { get; set; } = null;  // Solo para predio
//    [JsonPropertyName("ServicioPadre")] public int? ServicioPadre { get; set; } = null;// Solo para predio
//}

//[Serializable()]
//public class Edificio
//{      
//    [JsonPropertyName("MedidorInicial")] public int? MedidorInicial { get; set; } = EnuCondominio.Calculo.MedidorInicial.Undefined;
//    [JsonPropertyName("MontoIngreso")] public int? MontoIngreso { get; set; } = EnuCondominio.Calculo.MontoIngreso.Undefined;
//}

//[Serializable()]
//public class FlagModel
//{
//    [JsonPropertyName("CoCalculo")] public int? CoCalculo { get; set; }
//    [JsonPropertyName("PredioList")] public List<Predio> PredioList { get; set; }
//    //[JsonPropertyName("Predio")] public Predio Predio { get; set; }

//}

//public partial class BeServicioEdificio
//{
//    public BeServicioEdificio(int? _CoTipoPredio)
//    {
//        CoTipoPredio = _CoTipoPredio;
//    }

//    public BeServicioEdificio()
//    {
//        CoTipoPredio = Enu.CoTipoPredio.Apartamento;
//    }


//public class EdificioMedidorIndependiete
//{

//}


//public interface IServicioCalculo
//{

//    int? QtPredio { get; set; }

//    decimal? SsCostoConsumo { get; set; }

//    int? Calcular();

//}
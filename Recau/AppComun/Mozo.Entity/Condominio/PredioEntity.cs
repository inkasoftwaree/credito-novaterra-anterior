namespace Mozo.Entity.Condominio;

public class PredioEntity : BaseEntity
{
    public int? CoVistaPredio { get; set; }
    public int? CoPredio { get; set; }
    public int? CoCondominio { get; set; }
    public int? CoDeuda { get; set; }

    public int? CoDeudaDetalle { get; set; }


    public string NoCondominio { get; set; }
    public int? CoEdificio { get; set; }
    public int? CoDueno { get; set; }

    public int? NuPiso { get; set; }
    public string NuPredio { get; set; }
    public decimal? NuArea { get; set; }
    public string NuPartida { get; set; }
    public string NuMedidorElectrico { get; set; }
    public string NuMedidorAgua { get; set; }

    public ArchivoEntity Archivo { get; set; }

    public ArchivoEntity ArchivoPredioAlquiler { get; set; }


    public string NoEdificio { get; set; }


    public int? CoPeriodo { get; set; }

    //[JsonPropertyName("ConsumoInicialCol")] public List<BeConsumoInicial> ConsumoInicialCol { get; set; }

    //public List<ConsumoEntity> ConsumoCol { get; set; }

    public DeudaEntity Deuda { get; set; }

    public int? CoCuenta { get; set; }

    //public List<ServicioEntity> ServicioCol { get; set; }

    //  public List<PredioAlquilerEntity> PredioAlquilerCol { get; set; }
    public int? CoTipoServicio { get; set; }

    public int? CoPredioAlquiler { get; set; }
    public int? CoTipoPredio { get; set; }
    public string NuDocumentoInquilino { get; set; }
    public string NoCompletoInquilino { get; set; }
    public string NoTipoDocumentoSiglaInquilino { get; set; }
    public string NuDocumentoDueno { get; set; }
    public string NoCompletoDueno { get; set; }
    public string NoTipoDocumentoSiglaDueno { get; set; }
    public int? FlAlquilado { get; set; }
    public string TxDescripcion { get; set; }


    public string NoTipoPredio { get; set; }

    public string NoExtensionPredioAlquiler { get; set; }
}
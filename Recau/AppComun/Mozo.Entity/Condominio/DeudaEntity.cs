namespace Mozo.Entity.Condominio;

public class DeudaEntity : BaseEntity
{
    public int? CoDeuda { get; set; }
    public int? NuAnno { get; set; }
    public int? CoTipoServicio { get; set; }


    public int? CoPeriodo { get; set; }
    public int? CoCondominio { get; set; }
    public string NoCondominio { get; set; }
    public int? CoEdificio { get; set; }
    public int? CoPredio { get; set; }


    public decimal? SsMontoConsumoAcordado { get; set; }
    public decimal? SsMontoConsumoSinAcordar { get; set; }
    public decimal? SsMontoConsumoPagoAcordado { get; set; }
    public decimal? SsMontoConsumoPagoSinAcordar { get; set; }


    //[JsonPropertyName("DetalleDeudaCol")] public List<DeudaDetalleEntity> DetalleDeudaCol { get; set; }


    public decimal? NuArea { get; set; }

    public int? NuPiso { get; set; }
    public string NuPredio { get; set; }
    public string NuMedidorAgua { get; set; }
    public string NuMedidorElectrico { get; set; }

    //public decimal? SsMontoAlquiler { get; set; }


    public string NoEdificio { get; set; }

    public string FeInicial { get; set; }
    public string FeFinal { get; set; }

    public string FeContrato { get; set; }
    public string FeIniContrato { get; set; }
    public string FeFinContrato { get; set; }

    public string NoCompletoInquilino { get; set; }
    public string NoTipoDocumentoSiglaInquilino { get; set; }
    public string NuDocumentoInquilino { get; set; }


    public int? CoTipoPredio { get; set; }

    public int? CoPredioAlquiler { get; set; }
    public int? FlAlquilado { get; set; }


    public List<DeudaDetalleEntity> DetalleDeudaList { get; set; }

    public int? CoInquilino { get; set; }
}
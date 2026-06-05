namespace Mozo.Entity.Condominio;

public class PredioAlquilerEntity : BaseEntity
{
    public int? CoEdificio { get; set; }
    public int? CoPeriodo { get; set; }
    public int? CoCondominio { get; set; }
    public string NoCondominio { get; set; }
    public string NoEdificio { get; set; }
    public string NuPredio { get; set; }
    public int? CoPredio { get; set; }
    public int? CoInquilino { get; set; }
    public string FeIniContrato { get; set; }
    public string FeFinContrato { get; set; }
    public string FeContrato { get; set; }
    public ArchivoEntity Archivo { get; set; }

    public string NoCompletoInquilino { get; set; }
    public string NoTipoDocumentoSiglaInquilino { get; set; }
    public string NuDocumentoInquilino { get; set; }
    public int? CoPredioAlquiler { get; set; }

    //[JsonPropertyName("DeudaCol")] public List<DeudaEntity> DeudaCol { get; set; }
}
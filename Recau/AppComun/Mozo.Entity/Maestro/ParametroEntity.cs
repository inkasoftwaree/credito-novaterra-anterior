namespace Mozo.Entity.Maestro;

public class ParametroEntity : BaseEntity
{
    public int? CoModuloParametro { get; set; }
    public int? CoParametro { get; set; }
    public string NoCampo { get; set; }
    public int? NuOrden { get; set; }
    public string NoValor { get; set; }
    public string TxDescripcion { get; set; }
    public string NoSigla { get; set; }
    public int? CoModulo { get; set; }
}
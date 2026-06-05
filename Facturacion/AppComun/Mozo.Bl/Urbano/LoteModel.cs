using System.ComponentModel.DataAnnotations;
using System.Drawing;
using System.Drawing.Drawing2D;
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
namespace Mozo.Model.Urbano;

[Serializable]
public partial class LoteModel : BaseModel
{
    [BasicAttr][JsonPropertyName("CoProyecto")][Required(ErrorMessage = "Seleccione el Proyecto")] public int? CoProyecto { get; set; }
    [BasicAttr][JsonPropertyName("CoEtapa")][Required(ErrorMessage = "Seleccione la Etapa")] public int? CoEtapa { get; set; }
    [BasicAttr][JsonPropertyName("CoCredito")] public int? CoCredito { get; set; }
    [BasicAttr][JsonPropertyName("CoLote")] public int? CoLote { get; set; }
    [JsonPropertyName("CoManzana")][Required(ErrorMessage = "Seleccione la Manzana")] public int? CoManzana { get; set; }
    [JsonPropertyName("NuLote")][Required(ErrorMessage = "Ingrese el Número del Lote")] public int? NuLote { get; set; }


    [JsonPropertyName("SsCosto")][Required(ErrorMessage = "Ingrese el Costo")] public decimal? SsCosto { get; set; }
    [JsonPropertyName("SsBono")] public decimal? SsBono { get; set; }
    [JsonPropertyName("NoProyecto")] public string? NoProyecto { get; set; }
    [JsonPropertyName("NoEtapa")] public string? NoEtapa { get; set; }

    [BasicAttr][JsonPropertyName("NuLoteIni")] public int? NuLoteIni { get; set; }

    [BasicAttr][JsonPropertyName("NuLoteFin")] public int? NuLoteFin { get; set; }

    [BasicAttr][JsonPropertyName("FlRango")] public int? FlRango { get; set; }

    [JsonPropertyName("NuAreaTechada")] public decimal? NuAreaTechada { get; set; }
    [JsonPropertyName("TxDescripcion")] public string? TxDescripcion { get; set; }
    [BasicAttr][JsonPropertyName("CoEtapaCosto")] public int? CoEtapaCosto { get; set; }
    [JsonPropertyName("FlCostoManual")][Required(ErrorMessage = "Ingrese si es costo Manual")] public int? FlCostoManual { get; set; }
    [JsonPropertyName("BlPlano")] public string? BlPlano { get; set; }

    [JsonPropertyName("FlBloqueado")] public int? FlBloqueado { get; set; }


}

public partial class LoteModel
{
    [JsonPropertyName("NoManzana")] public string? NoManzana { get; set; }
    [JsonPropertyName("NoCaracteristica")] public string? NoCaracteristica { get; set; }
    [JsonPropertyName("NoColor")] public string? NoColor { get; set; }

    [JsonPropertyName("FlBono")] public int? FlBono { get; set; }
    [JsonPropertyName("FlVendido")] public int? FlVendido { get; set; }
    [JsonPropertyName("Gp")] public GraphicsPath? Gp { get; set; }
    [JsonPropertyName("Plano")] public PlanoModel? Plano { get; set; }

    public string? TxDescripcionPlano
    {
        get
        {
            if (BlPlano.NoNulo())
            {
                PlanoModel p = BlPlano.Deserializa<PlanoModel>();
                string LoteDescripcion = "Área: " + p.SsArea.NumFormatExcel(2) + Environment.NewLine + "Perimetro: " + p.SsPerimeter.NumFormatExcel(2);
                return LoteDescripcion;
            }
            else
            {
                return string.Empty;
            }
        }
    }

}


[Serializable]
public class PlanoModel
{
    [JsonPropertyName("PointStart")] public PointF PointStart { get; set; }
    [JsonPropertyName("PointLst")] public PointF[]? PointLst { get; set; }
    private float[]? DistanceLst
    {
        get
        {
            if (PointLst == null) return null;

            PointF[]? pointFs = PointLst;
            int length = pointFs.Length;
            float[] distanceLineLst = new float[length];
            distanceLineLst[0] = 0;

            for (int i = 0; i < length - 1; i++)
            {
                double lenX = Math.Pow(pointFs[i + 1].X - pointFs[i].X, 2);
                double lenY = Math.Pow(pointFs[i + 1].Y - pointFs[i].Y, 2);
                double ssDistanceLine = Math.Sqrt(lenX + lenY);
                distanceLineLst[i + 1] = (float)ssDistanceLine;
            }

            return distanceLineLst;
        }
    }

    public float? SsPerimeter
    {
        get
        {

            float[] distanceLineLst = DistanceLst;
            if (distanceLineLst == null) return 0;
            float ssPerimeter = 0;
            foreach (float n in distanceLineLst)
            {
                ssPerimeter = ssPerimeter + n;
            }
            return ssPerimeter;
        }
    }
    public float? SsArea
    {
        get
        {
            if (PointLst == null) return 0;
            PointF[]? pointFs = PointLst;

            float XY = 0; float YX = 0; int length = pointFs.Length;
            for (int i = 0; i < length - 1; i++)
            {
                XY = XY + pointFs[i].X * pointFs[i + 1].Y;
                YX = YX + pointFs[i].Y * pointFs[i + 1].X;
            }
            return Math.Abs((XY - YX) / 2);

        }
    }


}




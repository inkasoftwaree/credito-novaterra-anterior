using iText.Layout.Element;

using Mozo.Comun.Helper.Global;

namespace Mozo.Comun.Helper.Util.Pdf;

public static class UtilPdf
{
    public static Text Tx(this string value)
    {
        if (value.EsNulo())
            return new Text("");


        return new Text(value);
    }
}
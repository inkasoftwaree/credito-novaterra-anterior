using iText.IO.Font.Constants;
using iText.Kernel.Colors;
using iText.Kernel.Events;
using iText.Kernel.Font;
using iText.Kernel.Geom;
using iText.Kernel.Pdf.Canvas;
using iText.Kernel.Pdf.Canvas.Draw;
using iText.Layout;
using iText.Layout.Borders;
using iText.Layout.Element;
using iText.Layout.Layout;
using iText.Layout.Properties;
using iText.Layout.Renderer;

using Mozo.Comun.Helper.Global;

namespace Mozo.Comun.Helper.Util.Pdf;

public class FooterEventHandler : IEventHandler
{
    private readonly Document Doc;
    private float? tableHeight;
    private readonly string TxDate;

    public FooterEventHandler(Document doc)
    {
        TxDate = DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");

        tableHeight = null;

        Doc = doc;

        //placeholder = new PdfFormXObject(new Rectangle(0, 0, side, side));
        //PopulateTable();

        //TableRenderer renderer = (TableRenderer)table.CreateRendererSubTree();
        //renderer.SetParent(new DocumentRenderer(doc));

        //// Simulate the positioning of the renderer to find out how much space the header table will occupy.
        //LayoutResult result = renderer.Layout(new LayoutContext(new LayoutArea(0, PageSize.A4)));
        //tableHeight = result.GetOccupiedArea().GetBBox().GetHeight();
    }

    public void HandleEvent(Event e)
    {
        var docEvent = (PdfDocumentEvent)e;
        var pdfDoc = docEvent.GetDocument();
        var page = docEvent.GetPage();

        var pageNumber = pdfDoc.GetPageNumber(page);
        var pageNumberTotal = pdfDoc.GetNumberOfPages();


        var canvas = new PdfCanvas(page.NewContentStreamBefore(), page.GetResources(), pdfDoc);

        var table = PopulateTable(pageNumber, pageNumberTotal);
        //.SetBackgroundColor(iText.Kernel.Colors.ColorConstants.DARK_GRAY).SetStrokeColor(iText.Kernel.Colors.ColorConstants.DARK_GRAY)
        var Line = new SolidLine(0.5f);
        Line.SetColor(ColorConstants.DARK_GRAY);

        new Canvas(canvas, new Rectangle(60, 20, page.GetPageSize().GetWidth() - 80, tableHeight ?? 0))
            .Add(new LineSeparator(Line).SetMarginTop(0))
            .Add(table)
            .Close();
    }


    private Table PopulateTable(int pageNumber, int pageNumberTotal)
    {
        var table = new Table(UnitValue.CreatePercentArray(new[] { 2f, 3f, 2f }));
        table.SetMarginBottom(5);
        table.UseAllAvailableWidth();

        var Normal = new Style();
        Normal.SetFont(PdfFontFactory.CreateFont(StandardFonts.HELVETICA)).SetFontSize(9);

        var cell1 = new Cell().SetBorder(Border.NO_BORDER);
        cell1.SetPadding(0).SetMargin(0);
        table.AddCell(cell1);


        var cell2 = new Cell().SetTextAlignment(TextAlignment.CENTER).SetVerticalAlignment(VerticalAlignment.BOTTOM)
            .Add(new Paragraph(("Página " + pageNumber.Text() + " de " + pageNumberTotal.Text()).Tx()
                .AddStyle(Normal)));
        cell2.SetBorder(Border.NO_BORDER);
        cell2.SetFontColor(ColorConstants.DARK_GRAY);
        cell2.SetPadding(0).SetMargin(0);
        table.AddCell(cell2);

        var cell3 = new Cell().SetTextAlignment(TextAlignment.RIGHT).SetVerticalAlignment(VerticalAlignment.BOTTOM)
            .Add(new Paragraph(TxDate.Tx().AddStyle(Normal)));
        cell3.SetBorder(Border.NO_BORDER);
        cell3.SetFontColor(ColorConstants.DARK_GRAY);
        cell3.SetPadding(0).SetMargin(0);
        table.AddCell(cell3);

        if (tableHeight == null)
        {
            var renderer = (TableRenderer)table.CreateRendererSubTree();
            renderer.SetParent(new DocumentRenderer(Doc));

            // Simulate the positioning of the renderer to find out how much space the header table will occupy.
            var result = renderer.Layout(new LayoutContext(new LayoutArea(0, PageSize.A4)));
            tableHeight = result.GetOccupiedArea().GetBBox().GetHeight();
        }


        return table;
    }
}
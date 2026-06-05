using iText.IO.Font.Constants;
using iText.IO.Image;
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

namespace Mozo.Comun.Helper.Util.Pdf;

public class HeaderEventHandler : IEventHandler
{
    private readonly Document doc;
    private Table table;
    private readonly float tableHeight;

    public HeaderEventHandler(Document doc, string logo = null, string title = null, string subTitle = null)
    {
        this.doc = doc;
        Logo = logo;
        Title = title;
        SubTitle = subTitle;


        PopulateTable();

        var renderer = (TableRenderer)table.CreateRendererSubTree();
        renderer.SetParent(new DocumentRenderer(doc));

        // Simulate the positioning of the renderer to find out how much space the header table will occupy.
        var result = renderer.Layout(new LayoutContext(new LayoutArea(0, PageSize.A4)));
        tableHeight = result.GetOccupiedArea().GetBBox().GetHeight();
    }

    public string Logo { get; set; }
    public string Title { get; set; }
    public string SubTitle { get; set; }

    public void HandleEvent(Event e)
    {
        var docEvent = (PdfDocumentEvent)e;
        var pdfDoc = docEvent.GetDocument();
        var page = docEvent.GetPage();
        var canvas = new PdfCanvas(page.NewContentStreamBefore(), page.GetResources(), pdfDoc);

        var pageSize = pdfDoc.GetDefaultPageSize();
        var coordX = pageSize.GetX() + doc.GetLeftMargin();
        var coordY = pageSize.GetTop() - doc.GetTopMargin();
        var width = pageSize.GetWidth() - doc.GetRightMargin() - doc.GetLeftMargin();
        var height = GetTableHeight();
        var rect = new Rectangle(coordX, coordY + 5, width, height);

        //doc.add(new LineSeparator(new DottedLine(1, 2)).SetMarginTop(-4));

        //PdfCanvas canvas = writer.getDirectContent();
        //canvas.moveTo(36, 36);
        //canvas.lineTo(559, 36);
        //canvas.Stroke();
        // table.SetMarginBottom(5);
        new Canvas(canvas, rect)
            .Add(table)
            .Add(new LineSeparator(new SolidLine()).SetMarginTop(-3))
            .Close();
    }

    public float GetTableHeight()
    {
        return tableHeight;
    }

    private void PopulateTable()
    {
        table = new Table(UnitValue.CreatePercentArray(new[] { 5f, 1f }));
        table.SetMarginBottom(5);
        table.UseAllAvailableWidth();
        //table = new Table(2).UseAllAvailableWidth();

        var TitleBold = new Style();
        TitleBold.SetFont(PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD)).SetFontSize(12);
        var SubTitleBold = new Style();
        SubTitleBold.SetFont(PdfFontFactory.CreateFont(StandardFonts.HELVETICA_BOLD)).SetFontSize(11);

        var rowSpan = 1;
        if (Title != null)
        {
            var cellTitle = new Cell().SetTextAlignment(TextAlignment.LEFT)
                .SetVerticalAlignment(VerticalAlignment.BOTTOM)
                .Add(new Paragraph(Title.Tx().AddStyle(TitleBold)));
            cellTitle.SetBorder(Border.NO_BORDER);
            cellTitle.SetPadding(0).SetMargin(0);
            table.AddCell(cellTitle);
        }
        else
        {
            table.AddCell(new Cell().SetBorder(Border.NO_BORDER));
        }


        if (Logo != null)
        {
            var data = ImageDataFactory.Create(Logo);
            var image = new Image(data);
            image.SetHorizontalAlignment(HorizontalAlignment.RIGHT);
            //image.ScaleAbsolute(25f, 25f);

            //image.SetPadding(5);
            //image.SetMarginTop(5);
            //image.SetWidth(200);
            image.SetHeight(30);
            //image.SetAutoScale(true);
            //Document.add(image);

            //.AddCell(new Cell().SetTextAlignment(TextAlignment.LEFT).Add(new Paragraph("Fecha credito:".Tx().AddStyle(NormalBold))))
            var cellLogo = new Cell(2, 1).SetTextAlignment(TextAlignment.RIGHT);
            cellLogo.SetPadding(0).SetMargin(0);
            cellLogo.Add(image);
            cellLogo.SetBorder(Border.NO_BORDER);
            table.AddCell(cellLogo);
        }
        else
        {
            var cellLogo = new Cell(rowSpan, 1);
            cellLogo.SetBorder(Border.NO_BORDER);
            table.AddCell(cellLogo);
        }

        if (SubTitle != null)
        {
            var cellSubTitle = new Cell().SetTextAlignment(TextAlignment.LEFT)
                .SetVerticalAlignment(VerticalAlignment.BOTTOM)
                .Add(new Paragraph(SubTitle.Tx().AddStyle(SubTitleBold)));
            cellSubTitle.SetBorder(Border.NO_BORDER);
            cellSubTitle.SetPadding(0).SetMargin(0);
            table.AddCell(cellSubTitle);

            // rowSpan = 2;
        }


        //Cell cell3 = new Cell();
        //cell3.SetBorder(Border.NO_BORDER).SetBorderBottom(new SolidBorder(0.5f));
        //table.AddCell(cell3);
    }
}
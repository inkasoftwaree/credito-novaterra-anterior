using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Mozo.Comun.Helper.Global;
using System.Drawing;
using BlipFill = DocumentFormat.OpenXml.Drawing.Spreadsheet.BlipFill;
using BottomBorder = DocumentFormat.OpenXml.Spreadsheet.BottomBorder;
using Color = DocumentFormat.OpenXml.Spreadsheet.Color;
using Fill = DocumentFormat.OpenXml.Spreadsheet.Fill;
using Font = DocumentFormat.OpenXml.Spreadsheet.Font;
using Fonts = DocumentFormat.OpenXml.Spreadsheet.Fonts;
using LeftBorder = DocumentFormat.OpenXml.Spreadsheet.LeftBorder;
using NonVisualDrawingProperties = DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualDrawingProperties;
using NonVisualPictureDrawingProperties = DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualPictureDrawingProperties;
using NonVisualPictureProperties = DocumentFormat.OpenXml.Drawing.Spreadsheet.NonVisualPictureProperties;
using PatternFill = DocumentFormat.OpenXml.Spreadsheet.PatternFill;
using Picture = DocumentFormat.OpenXml.Drawing.Spreadsheet.Picture;
using Position = DocumentFormat.OpenXml.Drawing.Spreadsheet.Position;
using RightBorder = DocumentFormat.OpenXml.Spreadsheet.RightBorder;
using ShapeProperties = DocumentFormat.OpenXml.Drawing.Spreadsheet.ShapeProperties;
using Text = DocumentFormat.OpenXml.Spreadsheet.Text;
using TopBorder = DocumentFormat.OpenXml.Spreadsheet.TopBorder;

namespace Mozo.Comun.Helper.Util;

public class Cell2
{
    //public Cell2(string value, CellValues dataType, uint indexStyle)
    //{
    //    Value = value;
    //    DataType = dataType;
    //    IndexStyle = indexStyle;
    //}
    //public Cell2(string value, CellValues dataType)
    //{
    //    Value = value;
    //    DataType = dataType;

    //}
    //public Cell2(string value)
    //{
    //    Value = value;
    //}

    public string Val { get; set; }
    public CellValues Type { get; set; } = CellValues.String;
    public uint IndexStyle { get; set; } = 0U;
    public double With { get; set; }
    public int Index { get; set; }
}
public static class ExcelXml
{

    //1.CreateColumnData(10)
    public static (Columns, List<Row>) CreateColumnLst(List<Cell2> elems, string title = null)
    {
        int qtElement = elems.Count;

        Columns columns = new Columns();
        List<Row> rows = new List<Row>();


        //Row[] rowLst = new Row[0];
        //int indexRow = 0;
        if (title != null)
        {
            Row rowHeader = new Row();
            for (int i = 0; i < qtElement; i++)
            {
                rowHeader.Append(title.ConstructCell(CellValues.String, 3U));
                title = "";
            }
            rows.Add(rowHeader);


            Row rowHeaderBlank = new Row();
            for (int i = 0; i < qtElement; i++)
            {
                rowHeaderBlank.Append("".ConstructCell(CellValues.String));
            }
            rows.Add(rowHeaderBlank);
        }

        Row row = new Row();
        for (int i = 0; i < qtElement; i++)
        {
            Cell2 item = elems[i];
            row.Append(item.Val.ConstructCell(item.Type, 2));
            columns.Append(item.Index.CreateColumnData(item.With));
        }
        rows.Add(row);

        return (columns, rows);
    }

    public static Cell ConstructCell(this string value, CellValues dataType, uint IndexStyle = 0U)
    {
        var flFormula = false;
        if (value.NoNulo())
            if (value.Substring(0, 1) == "=")
            {
                value = value.Substring(1);
                flFormula = true;
                //value= value.Substring(1);
            }

        //worksheet.Cell(9, 10).Style.NumberFormat.Format = "#,##0.00\\%"; 
        var cell = new Cell();

        if (flFormula == false)
        {
            if (dataType == CellValues.InlineString || dataType == CellValues.String)
            {
                cell.DataType = CellValues.InlineString;
                cell.InlineString = new InlineString { Text = new Text(value) };
            }
            else
            {
                cell.CellValue = new CellValue(value);
                cell.DataType = new EnumValue<CellValues>(dataType);
            }
        }
        else
        {
            cell.DataType = new EnumValue<CellValues>(dataType);
            cell.CellFormula = new CellFormula(value);
        }

        cell.StyleIndex = IndexStyle;



        return cell;
    }

    public static Stylesheet VocStyleSheet()
    {
        var styleSheet = new Stylesheet();

        var nfs = new NumberingFormats();
        uint iExcelIndex = 164;
        var nf2decimal = new NumberingFormat();
        nf2decimal.NumberFormatId = UInt32Value.FromUInt32(iExcelIndex++);
        nf2decimal.FormatCode = StringValue.FromString("#,##0.00");
        nfs.Append(nf2decimal);

        var nf1decimal = new NumberingFormat();
        nf1decimal.NumberFormatId = UInt32Value.FromUInt32(iExcelIndex++);
        nf1decimal.FormatCode = StringValue.FromString("#,##0.0");
        nfs.Append(nf1decimal);

        nfs.Count = (uint)nfs.ChildElements.Count;

        var fonts = new Fonts();
        // 0 - normal fonts 

        var myFont = new Font
        {
            FontSize = new FontSize { Val = 11 },
            Color = new Color { Rgb = new HexBinaryValue { Value = "000000" } },
            FontName = new FontName { Val = "Calibri" }
        };
        fonts.Append(myFont);

        //1 - font bold
        myFont = new Font
        {
            Bold = new Bold(),
            FontSize = new FontSize { Val = 11 },
            Color = new Color { Rgb = new HexBinaryValue { Value = "000000" } },
            FontName = new FontName { Val = "Calibri" }
        };
        fonts.Append(myFont);

        //2 - font title
        myFont = new Font
        {
            Bold = new Bold(),
            FontSize = new FontSize { Val = 20 },
            Color = new Color { Rgb = new HexBinaryValue { Value = "000000" } },
            FontName = new FontName { Val = "Verdana" }
        };
        fonts.Append(myFont);

        //3 - font bold - Montos
        myFont = new Font
        {
            Bold = new Bold(),
            FontSize = new FontSize { Val = 12 },
            Color = new Color { Rgb = new HexBinaryValue { Value = "000000" } },
            FontName = new FontName { Val = "Calibri" }
        };
        fonts.Append(myFont);


        var fills = new Fills();

        //0 - default fill
        var fill = new Fill
        {
            PatternFill = new PatternFill { PatternType = PatternValues.None }
        };
        fills.Append(fill);

        //1 - default fill - subtitulo            
        fill = new Fill
        {
            PatternFill = new PatternFill
            {
                PatternType = PatternValues.None
                //ForegroundColor = new ForegroundColor() { Rgb = "FFFFEB9C" },
                //ForegroundColor = new ForegroundColor() {Theme=5,Tint= 0.39997558519241921 },
                //BackgroundColor = new BackgroundColor() { Theme = 8, Tint = 0.59996337778862885 }
            }
        };
        //PatternFill patternFill = new PatternFill() { PatternType = PatternValues.Solid };
        //patternFill.ForegroundColor= new ForegroundColor() { Rgb = HexBinaryValue.FromString("00ff9728") };
        //patternFill.BackgroundColor = new BackgroundColor() { Rgb = patternFill.ForegroundColor.Rgb };        
        //fill.Append(patternFill);
        fills.Append(fill);

        fills.Count = UInt32Value.FromUInt32((uint)fills.ChildElements.Count);

        var borders = new Borders();

        //normal borders
        var border = new Border
        {
            LeftBorder = new LeftBorder(),
            RightBorder = new RightBorder(),
            TopBorder = new TopBorder(),
            BottomBorder = new BottomBorder(),
            DiagonalBorder = new DiagonalBorder()
        };
        borders.Append(border);

        //borders applied
        border = new Border
        {
            LeftBorder = new LeftBorder { Color = new Color { Auto = true }, Style = BorderStyleValues.Thin },
            RightBorder = new RightBorder { Color = new Color { Auto = true }, Style = BorderStyleValues.Thin },
            TopBorder = new TopBorder { Color = new Color { Auto = true }, Style = BorderStyleValues.Thin },
            BottomBorder = new BottomBorder { Color = new Color { Auto = true }, Style = BorderStyleValues.Thin },
            DiagonalBorder = new DiagonalBorder()
        };
        borders.Append(border);

        var cellFormats = new CellFormats();

        //0- normal texto
        var cellFormat = new CellFormat
        {
            FormatId = 0,
            FontId = 0,
            FillId = 0U,
            BorderId = 1U,
            ApplyFill = true,
            Alignment = new Alignment { Vertical = VerticalAlignmentValues.Top }
        };
        cellFormats.Append(cellFormat);

        //1 - subtitle
        cellFormat = new CellFormat
        {
            FormatId = 1,
            FontId = 1,
            FillId = 0U,
            BorderId = 1,
            //Alignment = new Alignment() { WrapText = true },
            ApplyFill = true,
            Alignment = new Alignment { Vertical = VerticalAlignmentValues.Top }
        };
        cellFormats.Append(cellFormat);

        //2 - subtitle table
        cellFormat = new CellFormat
        {
            FormatId = 2,
            FontId = 1,
            FillId = 0U,
            BorderId = 1,
            Alignment = new Alignment
            { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center },
            //Alignment = new Alignment() { WrapText = true },
            ApplyFill = true
        };
        cellFormats.Append(cellFormat);

        //3 -title
        cellFormat = new CellFormat
        {
            FormatId = 3,
            FontId = 2,
            FillId = 0U,
            BorderId = 1,
            Alignment = new Alignment
            { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center },
            ApplyFill = true
        };
        cellFormats.Append(cellFormat);


        //4 - montos
        cellFormat = new CellFormat
        {
            FormatId = 4,
            FontId = 3,
            FillId = 0U,
            BorderId = 1,
            Alignment = new Alignment
            { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center },
            ApplyFill = true
        };
        cellFormats.Append(cellFormat);


        //5- normal texto centrado
        cellFormat = new CellFormat
        {
            FormatId = 5,
            FontId = 0,
            FillId = 0U,
            BorderId = 1,
            Alignment = new Alignment
            { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Center },
            ApplyFill = true
        };
        cellFormats.Append(cellFormat);

        //6- normal numero dos decimales
        cellFormat = new CellFormat
        {
            FormatId = 6,
            FontId = 0,
            FillId = 0U,
            BorderId = 1,
            ApplyFill = true,
            NumberFormatId = nf2decimal.NumberFormatId,
            ApplyNumberFormat = BooleanValue.FromBoolean(true),
            Alignment = new Alignment { Vertical = VerticalAlignmentValues.Top }
        };
        cellFormats.AppendChild(cellFormat);

        //7- normal texto ultimo
        cellFormat = new CellFormat
        {
            FormatId = 7,
            FontId = 0,
            FillId = 0U,
            BorderId = 1U,
            ApplyFill = true,
            Alignment = new Alignment { WrapText = false, Vertical = VerticalAlignmentValues.Top }
        };
        cellFormats.Append(cellFormat);


        //8- firmas
        cellFormat = new CellFormat
        {
            FormatId = 5,
            FontId = 0,
            FillId = 0U,
            BorderId = 1,
            Alignment = new Alignment
            { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Bottom },
            ApplyFill = true
        };
        cellFormats.Append(cellFormat);

        styleSheet.Append(nfs);
        styleSheet.Append(fonts);
        styleSheet.Append(fills);
        styleSheet.Append(borders);
        styleSheet.Append(cellFormats);

        return styleSheet;
    }

    public static Column CreateColumnData(this int ColumnIndex, double ColumnWidth)
    {
        Column column;
        column = new Column();
        column.Min = (uint)ColumnIndex;
        column.Max = column.Min;
        column.Width = ColumnWidth;
        column.CustomWidth = true;
        return column;
    }

    public static void InsertImage(Worksheet ws, double x, double y, double? width, double? height, string sImagePath)
    {
        try
        {
            var wsp = ws.WorksheetPart;
            DrawingsPart dp;
            ImagePart imgp;
            WorksheetDrawing wsd;

            ImagePartType ipt;
            switch (sImagePath.Substring(sImagePath.LastIndexOf('.') + 1).ToLower())
            {
                case "png":
                    ipt = ImagePartType.Png;
                    break;
                case "jpg":
                case "jpeg":
                    ipt = ImagePartType.Jpeg;
                    break;
                case "gif":
                    ipt = ImagePartType.Gif;
                    break;
                default:
                    return;
            }

            if (wsp.DrawingsPart == null)
            {
                //----- no drawing part exists, add a new one

                dp = wsp.AddNewPart<DrawingsPart>();
                imgp = dp.AddImagePart(ipt, wsp.GetIdOfPart(dp));
                wsd = new WorksheetDrawing();
            }
            else
            {
                //----- use existing drawing part

                dp = wsp.DrawingsPart;
                imgp = dp.AddImagePart(ipt);
                dp.CreateRelationshipToPart(imgp);
                wsd = dp.WorksheetDrawing;
            }

            using (var fs = new FileStream(sImagePath, FileMode.Open, FileAccess.Read))
            {
                imgp.FeedData(fs);
            }

            var imageNumber = dp.ImageParts.Count();
            if (imageNumber == 1)
            {
                var drawing = new Drawing();
                drawing.Id = dp.GetIdOfPart(imgp);
                ws.Append(drawing);
            }

            var nvdp = new NonVisualDrawingProperties();
            nvdp.Id = new UInt32Value((uint)(1024 + imageNumber));
            nvdp.Name = "Picture " + imageNumber;
            nvdp.Description = "";
            var picLocks = new PictureLocks();
            picLocks.NoChangeAspect = true;
            picLocks.NoChangeArrowheads = true;
            var nvpdp = new NonVisualPictureDrawingProperties();
            nvpdp.PictureLocks = picLocks;
            var nvpp = new NonVisualPictureProperties();
            nvpp.NonVisualDrawingProperties = nvdp;
            nvpp.NonVisualPictureDrawingProperties = nvpdp;

            var stretch = new Stretch();
            stretch.FillRectangle = new FillRectangle();

            var blipFill = new BlipFill();
            var blip = new Blip();
            blip.Embed = dp.GetIdOfPart(imgp);
            blip.CompressionState = BlipCompressionValues.Print;
            blipFill.Blip = blip;
            blipFill.SourceRectangle = new SourceRectangle();
            blipFill.Append(stretch);

            var t2d = new Transform2D();
            var offset = new Offset();
            offset.X = 0;
            offset.Y = 0;
            t2d.Offset = offset;
            var bm = new Bitmap(sImagePath);

            var extents = new Extents();
            const int emusPerCm = 360000;
            if (width == null)
                extents.Cx = bm.Width * (long)(914400 / bm.HorizontalResolution);
            else
                extents.Cx = (Int64Value)(width * emusPerCm);

            if (height == null)
                extents.Cy = bm.Height * (long)(914400 / bm.VerticalResolution);
            else
                extents.Cy = (Int64Value)(height * emusPerCm);

            bm.Dispose();
            t2d.Extents = extents;
            var sp = new ShapeProperties();
            sp.BlackWhiteMode = BlackWhiteModeValues.Auto;
            sp.Transform2D = t2d;
            var prstGeom = new PresetGeometry();
            prstGeom.Preset = ShapeTypeValues.Rectangle;
            prstGeom.AdjustValueList = new AdjustValueList();
            sp.Append(prstGeom);
            sp.Append(new NoFill());

            var picture = new Picture();
            picture.NonVisualPictureProperties = nvpp;
            picture.BlipFill = blipFill;
            picture.ShapeProperties = sp;

            var pos = new Position();

            pos.X = (Int64Value)(x * emusPerCm);
            pos.Y = (Int64Value)(y * emusPerCm);
            var ext = new Extent();
            ext.Cx = extents.Cx;
            ext.Cy = extents.Cy;
            var anchor = new AbsoluteAnchor();
            anchor.Position = pos;
            anchor.Extent = ext;
            anchor.Append(picture);
            anchor.Append(new ClientData());
            wsd.Append(anchor);

            wsd.Save(dp);
        }
        catch (Exception ex)
        {
            throw ex; // or do something more interesting if you want
        }
    }
}
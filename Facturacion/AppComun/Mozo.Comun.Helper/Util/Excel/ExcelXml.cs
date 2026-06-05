using System.Drawing;
using System.Reflection;

using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Drawing.Spreadsheet;

using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

using Mozo.Comun.Helper.Global;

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

namespace Mozo.Comun.Helper.Util.Excel;

//public class Cell2
//{
//    //public Cell2(string value, CellValues dataType, uint indexStyle)
//    //{
//    //    Value = value;
//    //    DataType = dataType;
//    //    IndexStyle = indexStyle;
//    //}
//    //public Cell2(string value, CellValues dataType)
//    //{
//    //    Value = value;
//    //    DataType = dataType;

//    //}
//    //public Cell2(string value)
//    //{
//    //    Value = value;
//    //}

//    public string? Val { get; set; }
//    public CellValues Type { get; set; } = CellValues.String;
//    public uint IndexStyle { get; set; } = 0U;
//    public double With { get; set; }
//    public int Index { get; set; }
//}
public static class ExcelXml
{

    public static void AddCells(this string[] list, SheetData sh, uint indexStyle = eCellStyle.Normal)
    {
        //"A1:Z1"
        //string[] s = range.Split(":");

        Row row = new Row();
        List<Cell> cells = new();
        for (int i = 0; i < list.Length; i++)
        {
            string text = list[i];
            cells.Add(text.ConstructCell(indexStyle));
        }

        row.Append(cells.AsEnumerable());
        sh.AppendChild(row);

    }


    public static void Merge(this (string[], string[], uint[]) list, SheetData sh, MergeCells mc, uint indexStyle = eCellStyle.Normal)
    {
        //"A1:Z1"
        //string[] s = range.Split(":");
        Row row = new Row();
        List<Cell> cells = new();

        string[] header = list.Item1;
        string[] refer = list.Item2;
        uint[] fill = list.Item3;
        for (int i = 0; i <= header.Length - 1; i++)
        {
            string text = header[i];
            string refe = refer[i];
            uint fil = fill[i];
            string[] s = refe.Split(":");
            int? iniNCol = ExcelUtil.GetColumnIndexFromName(s[0]);
            int? finNCol = ExcelUtil.GetColumnIndexFromName(s[1]);

            bool pri = false;
            for (int? j = iniNCol; j <= finNCol; j++)
            {
                if (pri == false)
                {
                    cells.Add(text.ConstructCell(indexStyle, fil));
                    pri = true;
                }
                else
                {
                    cells.Add("".ConstructCell(indexStyle, fil));
                }
            }
        }

        row.Append(cells.AsEnumerable());
        sh.AppendChild(row);

        for (int i = 0; i <= header.Length - 1; i++)
        {
            string text = header[i];
            string refe = refer[i];
            if (refe.NoNulo())
            {
                mc.Append(new MergeCell() { Reference = new StringValue(refe) });
            }
        }




        // Row row = new Row();
        //List<Cell> cells = new();
        // bool pri = false;
        //for (int i = 0; i <= nCol; i++)
        //{
        //    if (pri == false)
        //    {
        //        cells.Add(text.ConstructCell(indexStyle));
        //        pri = true;
        //    }
        //    else
        //    {
        //        cells.Add("".ConstructCell(indexStyle));
        //    }
        //}

    }


    //1.CreateColumnData(10)
    //public static (Columns, List<Row>) CreateColumnLst2(List<Cell2> elems, string title = null)
    //{
    //    int qtElement = elems.Count;

    //    Columns columns = new Columns();
    //    List<Row> rows = new List<Row>();


    //    //Row[] rowLst = new Row[0];
    //    //int indexRow = 0;
    //    if (title != null)
    //    {
    //        Row rowHeader = new Row();
    //        for (int i = 0; i < qtElement; i++)
    //        {
    //            rowHeader.Append(title.ConstructCell(CellValues.String, 3U));
    //            title = "";
    //        }
    //        rows.Add(rowHeader);


    //        Row rowHeaderBlank = new Row();
    //        for (int i = 0; i < qtElement; i++)
    //        {
    //            rowHeaderBlank.Append("".ConstructCell(CellValues.String));
    //        }
    //        rows.Add(rowHeaderBlank);
    //    }

    //    Row row = new Row();
    //    for (int i = 0; i < qtElement; i++)
    //    {
    //        Cell2 item = elems[i];
    //        row.Append(item.Val.ConstructCell(item.Type, 2));
    //        columns.Append(item.Index.CreateColumnData(item.With));
    //    }
    //    rows.Add(row);
    //    return (columns, rows);
    //}


    public static Cell ConstructCell(this string value, uint indexStyle = eCellStyle.Normal, uint indexFill = eFillColor.None, string? cellReference = null)
    {
        StyleModel style = TableStyle.Find(x => x.IdStyle == indexStyle && x.idFill == indexFill);

        CellValues dataType;
        switch (indexStyle)
        {
            case eCellStyle.NormalNumeroEntero:
            case eCellStyle.NormalNumeroDecimal:
            case eCellStyle.NormalNumeroEnteroRojo:
            case eCellStyle.NormalNumeroDecimalRojo:
                dataType = CellValues.Number;
                break;
            default:
                dataType = CellValues.String;
                break;
        }

        bool flFormula = false;
        if (value.NoNulo())
        {
            if (value.Substring(0, 1) == "=")
            {
                value = value.Substring(1);
                flFormula = true;
                //value= value.Substring(1);
            }
        }
        else
        {
            value = " ";
        }

        Cell cell = cellReference == null ? new Cell() : new Cell() { CellReference = cellReference };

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

        //cell.StyleIndex = new UInt32Value(indexStyle);
        cell.StyleIndex = new UInt32Value(style.FormatId);


        //cellReference = cell.CellReference;
        return cell;
    }

    public class eCellStyle
    {
        public const uint Normal = 1;
        public const uint NormalCentrado = 2;
        public const uint NormalCentradoWrapText = 3;
        public const uint NormalNumeroEntero = 4;
        public const uint NormalNumeroDecimal = 5;

        public const uint NormalRojo = 6;
        public const uint NormalCentradoRojo = 7;
        public const uint NormalCentradoWrapTextRojo = 8;
        public const uint NormalNumeroEnteroRojo = 9;
        public const uint NormalNumeroDecimalRojo = 10;

        public const uint Titulo = 11;
        public const uint SubTitulo = 12;
        public const uint SubTituloTabla = 13;

        public const uint Especial_Firma = 14;
        public const uint SubTituloTabla90G = 15;
    }
    private static List<FieldInfo> GetConstants(Type type)
    {
        FieldInfo[] fieldInfos = type.GetFields(BindingFlags.Public |
             BindingFlags.Static | BindingFlags.FlattenHierarchy);
        return fieldInfos.Where(fi => fi.IsLiteral && !fi.IsInitOnly).ToList();
    }
    public class eFillColor
    {
        public const uint None = 0;// "FFFFFF";
        public const uint Default = 1;// "Default";
        public const uint BlueLight = 2;// "D5EAFF";
        public const uint PurpleLight = 3;// "E1E1FF";
        public const uint PinkLight = 4;// "FFE5FF";
        public const uint RedLight = 5;// "FFE5EA";
        public const uint OrangeLight = 6;// "FFEEDD";
        public const uint GreenLight = 7;// "EBFFEB";
        public const uint BrownLight = 8;// "EFF1DF";
        public const uint GrayLight = 9;// "F0F0F0";
        public const uint YellowLight = 10;// "F8FEBE";

        // D5EAFF E1E1FF  FFE5FF FFE5EA  FFEEDD EBFFEB  EFF1DF F0F0F0  F8FEBE


    }


    public class StyleModel
    {
        public uint FormatId { get; set; }
        public uint IdStyle { get; set; }
        public uint idFill { get; set; }
    }


    public static List<StyleModel> TableStyle { get; set; } = new();


    public static Stylesheet VocStyleSheet()
    {
        TableStyle.Clear();




        Stylesheet styleSheet = new Stylesheet();
        #region Number format
        uint iExcelIndex = 164;
        NumberingFormats nfs = new();
        NumberingFormat nfDecimal0 = new NumberingFormat()
        {
            NumberFormatId = UInt32Value.FromUInt32(iExcelIndex++),// 164
            FormatCode = StringValue.FromString("#,##0.00")
        };
        nfs.Append(nfDecimal0);

        NumberingFormat nfEntero1 = new NumberingFormat()
        {
            NumberFormatId = UInt32Value.FromUInt32(iExcelIndex++),//165
            FormatCode = StringValue.FromString("#,##0")
        };
        nfs.Append(nfEntero1);

        NumberingFormat nDateFormat = new NumberingFormat()
        {
            NumberFormatId = UInt32Value.FromUInt32(iExcelIndex++),//166
            FormatCode = StringValue.FromString("dd/mm/yyyy hh:mm:ss")
        };
        nfs.Append(nDateFormat);

        nfs.Count = (uint)nfs.ChildElements.Count;
        #endregion

        #region Fonts
        Fonts fonts = new Fonts();

        double sizeNormalDefaultFont = 11; double sizeTitleDefaultFont = 12; string colorDefaultFont = "000000"; string familyNormalDefaultFont = "Calibri"; string familyTitleDefaultFont = "Calibri Light"; string colorRedFont = "FF0000";

        // 0 - normal fonts 
        fonts.Append(new Font()
        {
            FontSize = new FontSize { Val = sizeNormalDefaultFont },
            Color = new Color { Rgb = colorDefaultFont },
            FontName = new FontName { Val = familyNormalDefaultFont }
        }); ;

        //1 - font bold
        fonts.Append(new Font()
        {
            FontSize = new FontSize { Val = sizeNormalDefaultFont },
            Color = new Color { Rgb = colorDefaultFont },
            FontName = new FontName { Val = familyNormalDefaultFont },
            Bold = new Bold()
        });

        //2 - font bold title
        fonts.Append(new Font()
        {
            FontSize = new FontSize { Val = sizeTitleDefaultFont },
            Color = new Color { Rgb = colorDefaultFont },
            FontName = new FontName { Val = familyTitleDefaultFont },
            Bold = new Bold()
        });

        //3 - font red
        fonts.Append(new Font()
        {
            FontSize = new FontSize { Val = sizeNormalDefaultFont },
            Color = new Color { Rgb = colorRedFont },
            FontName = new FontName { Val = familyNormalDefaultFont }
        });

        //4 - font bold title table
        fonts.Append(new Font()
        {
            FontSize = new FontSize { Val = sizeNormalDefaultFont },
            Color = new Color { Rgb = colorDefaultFont },
            FontName = new FontName { Val = familyTitleDefaultFont },
            Bold = new Bold()
        });

        fonts.Count = UInt32Value.FromUInt32((uint)fonts.ChildElements.Count);



        #endregion

        #region Fills
        Fills fills = new Fills();

        //0 - default fill      
        fills.AppendChild(new Fill()
        {
            PatternFill = new PatternFill { PatternType = PatternValues.None }
        });

        //1 - default fill       
        fills.AppendChild(new Fill()
        {
            PatternFill = new PatternFill { PatternType = PatternValues.Gray125 }
        });

        //2 - 
        fills.AppendChild(new Fill()
        {
            PatternFill = new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor() { Rgb = HexBinaryValue.FromString("E1F0FF") },
                BackgroundColor = new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor() { Indexed = 64 }
            }
        });

        //3 - 
        fills.AppendChild(new Fill()
        {
            PatternFill = new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor() { Rgb = HexBinaryValue.FromString("EBEBFF") },
                BackgroundColor = new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor() { Indexed = 64 }
            }
        });
        //4 - 
        fills.AppendChild(new Fill()
        {
            PatternFill = new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor() { Rgb = HexBinaryValue.FromString("FFEFFF") },
                BackgroundColor = new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor() { Indexed = 64 }
            }
        });
        //5 - 
        fills.AppendChild(new Fill()
        {
            PatternFill = new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor() { Rgb = HexBinaryValue.FromString("FFEFF2") },
                BackgroundColor = new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor() { Indexed = 64 }
            }
        });
        //6 - 
        fills.AppendChild(new Fill()
        {
            PatternFill = new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor() { Rgb = HexBinaryValue.FromString("FFF9F3") },
                BackgroundColor = new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor() { Indexed = 64 }
            }
        });

        //7 - 
        fills.AppendChild(new Fill()
        {
            PatternFill = new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor() { Rgb = HexBinaryValue.FromString("EFFFEF") },
                BackgroundColor = new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor() { Indexed = 64 }
            }
        });

        //8 - 
        fills.AppendChild(new Fill()
        {
            PatternFill = new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor() { Rgb = HexBinaryValue.FromString("F8F9F1") },
                BackgroundColor = new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor() { Indexed = 64 }
            }
        });

        //9 - 
        fills.AppendChild(new Fill()
        {
            PatternFill = new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor() { Rgb = HexBinaryValue.FromString("F3F3F3") },
                BackgroundColor = new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor() { Indexed = 64 }
            }
        });

        //10 - 
        fills.AppendChild(new Fill()
        {
            PatternFill = new PatternFill()
            {
                PatternType = PatternValues.Solid,
                ForegroundColor = new DocumentFormat.OpenXml.Spreadsheet.ForegroundColor() { Rgb = HexBinaryValue.FromString("FDFFEB") },
                BackgroundColor = new DocumentFormat.OpenXml.Spreadsheet.BackgroundColor() { Indexed = 64 }
            }
        });



        //						


        fills.Count = UInt32Value.FromUInt32((uint)fills.ChildElements.Count);
        #endregion

        #region Borders
        Borders borders = new Borders();

        //0 - no border        
        borders.Append(new Border
        {
            LeftBorder = new LeftBorder(),
            RightBorder = new RightBorder(),
            TopBorder = new TopBorder(),
            BottomBorder = new BottomBorder(),
            DiagonalBorder = new DiagonalBorder()
        });

        //1 - border all      
        borders.Append(new Border
        {
            LeftBorder = new LeftBorder { Color = new Color { Auto = true }, Style = BorderStyleValues.Thin },
            RightBorder = new RightBorder { Color = new Color { Auto = true }, Style = BorderStyleValues.Thin },
            TopBorder = new TopBorder { Color = new Color { Auto = true }, Style = BorderStyleValues.Thin },
            BottomBorder = new BottomBorder { Color = new Color { Auto = true }, Style = BorderStyleValues.Thin },
            DiagonalBorder = new DiagonalBorder()
        });
        borders.Count = UInt32Value.FromUInt32((uint)borders.ChildElements.Count);
        #endregion

        #region Cell Style Format
        CellStyleFormats cellStyleFormats = new CellStyleFormats();
        cellStyleFormats.Append(new CellFormat  // Cell style format index 0: no format
        {
            NumberFormatId = 0,
            FontId = 0,
            FillId = 0,
            BorderId = 0,
            FormatId = 0
        });
        cellStyleFormats.Count = UInt32Value.FromUInt32((uint)cellStyleFormats.ChildElements.Count);


        List<CellFormat> CellFormatLst = new();
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.Normal),
            FontId = 0,
            FillId = null,
            BorderId = 1U,
            ApplyFill = true,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Top }
        });

        //2     
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.NormalCentrado),
            FontId = 0,
            FillId = null,
            BorderId = 1U,
            ApplyFill = true,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Top }
        });

        //3       
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.NormalCentradoWrapText),
            FontId = 0,
            FillId = null,
            BorderId = 1U,
            ApplyFill = true,
            Alignment = new Alignment { WrapText = true, Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Top }
        });

        //4       
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.NormalNumeroEntero),
            FontId = 0,
            FillId = null,
            BorderId = 1U,
            ApplyFill = true,
            NumberFormatId = nfEntero1.NumberFormatId,
            ApplyNumberFormat = BooleanValue.FromBoolean(true),
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Top }
        });

        //5        
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.NormalNumeroDecimal),
            FontId = 0,
            FillId = null,
            BorderId = 1U,
            ApplyFill = true,
            NumberFormatId = nfDecimal0.NumberFormatId,
            ApplyNumberFormat = BooleanValue.FromBoolean(true),
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Top }
        });

        //6
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.NormalRojo),
            FontId = 3,
            FillId = null,
            BorderId = 1U,
            ApplyFill = true,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Top }
        });

        //7      
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.NormalCentradoRojo),
            FontId = 3,
            FillId = null,
            BorderId = 1U,
            ApplyFill = true,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Top }
        });

        //8
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.NormalCentradoWrapTextRojo),
            FontId = 3,
            FillId = null,
            BorderId = 1U,
            ApplyFill = true,
            Alignment = new Alignment { WrapText = true, Horizontal = HorizontalAlignmentValues.Left, Vertical = VerticalAlignmentValues.Top }
        });

        //9       
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.NormalNumeroEnteroRojo),
            FontId = 3,
            FillId = null,
            BorderId = 1U,
            ApplyFill = true,
            NumberFormatId = nfEntero1.NumberFormatId,
            ApplyNumberFormat = BooleanValue.FromBoolean(true),
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Top }
        });

        //10       
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.NormalNumeroDecimalRojo),
            FontId = 3,
            FillId = null,
            BorderId = 1,
            ApplyFill = true,
            NumberFormatId = nfDecimal0.NumberFormatId,
            ApplyNumberFormat = BooleanValue.FromBoolean(true),
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Right, Vertical = VerticalAlignmentValues.Top }
        });

        //11        
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.Titulo),
            FontId = 2,
            FillId = null,
            ApplyFill = true,
            BorderId = 1,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Top }
        });


        //12        
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.SubTitulo),
            FontId = 4,
            FillId = null,
            BorderId = 1,
            ApplyFill = true,
            Alignment = new Alignment { Vertical = VerticalAlignmentValues.Top }
        });

        //13        
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.SubTituloTabla),
            FontId = 4,
            FillId = null,
            BorderId = 1,
            ApplyFill = true,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Top }

        });

        //14
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.Especial_Firma),
            FontId = 0,
            FillId = null,
            BorderId = 1,
            ApplyFill = true,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Bottom }
        });


        //15
        CellFormatLst.Add(new CellFormat
        {
            FormatId = new UInt32Value(eCellStyle.SubTituloTabla90G),
            FontId = 4,
            FillId = null,
            BorderId = 1,
            ApplyFill = true,
            ApplyAlignment = true,
            Alignment = new Alignment { Horizontal = HorizontalAlignmentValues.Center, Vertical = VerticalAlignmentValues.Top, TextRotation = (UInt32Value)90U }
        });


        CellFormats cellFormats = new CellFormats();
        // Cell format index 0
        cellFormats.Append(new CellFormat());

        uint formatId = 1;

        eFillColor eFillColor = new(); Type eFillColorType = eFillColor.GetType();
        List<FieldInfo> eFillColorLst = GetConstants(eFillColorType);
        foreach (FieldInfo fillColor in eFillColorLst)
        {
            foreach (CellFormat item in CellFormatLst)
            {
                uint idFill = (uint)fillColor.GetValue(null);
                TableStyle.Add(new() { FormatId = formatId, IdStyle = (uint)item.FormatId, idFill = idFill });

                CellFormat cellFormat = new CellFormat();

                cellFormat.FormatId = new UInt32Value(formatId);
                cellFormat.FontId = item.FontId;
                cellFormat.FillId = new UInt32Value(idFill);
                cellFormat.BorderId = item.BorderId;
                cellFormat.ApplyFill = item.ApplyFill;
                if (item.Alignment != null)
                {
                    cellFormat.Alignment = new Alignment { WrapText = item.Alignment.WrapText, Horizontal = item.Alignment.Horizontal, Vertical = item.Alignment.Vertical, TextRotation = item.Alignment.TextRotation };
                }
                
                cellFormat.NumberFormatId = item.NumberFormatId == null ? null : item.NumberFormatId;
                cellFormat.ApplyNumberFormat = item.ApplyNumberFormat == null ? null : item.ApplyNumberFormat;

                cellFormats.AppendChild(cellFormat);
                formatId = formatId + 1;
            }
        }



        cellFormats.Count = UInt32Value.FromUInt32((uint)cellFormats.ChildElements.Count);

        #endregion




        styleSheet.Append(nfs);
        styleSheet.Append(fonts);
        styleSheet.Append(fills);
        styleSheet.Append(borders);
        styleSheet.Append(cellStyleFormats);
        styleSheet.Append(cellFormats);

        //string format = styleSheet.NumberingFormats.Elements<NumberingFormat>()
        //  .Where(i => i.NumberFormatId.ToString() == cellFormat.NumberFormatId.ToString())
        //  .First().FormatCode;

        //string format = styleSheet.CellFormats.Elements<CellFormat>().Where(i => i.FillId == 1).First().FormatId;


        return styleSheet;
    }


    public static void AddCol(this double[,] list, WorksheetPart sh)
    {
        Columns columns = new Columns();

        for (int i = 0; i < list.GetLength(0); i++)
        {
            double columnIndex = list[i, 0];
            double columnWidth = list[i, 1];
            columns.Append(((int)columnIndex).CreateColumnData(columnWidth));
        }
        sh.Worksheet.Append(columns);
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

            PartTypeInfo ipt;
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
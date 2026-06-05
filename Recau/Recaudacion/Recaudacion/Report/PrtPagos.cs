using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.Util;
using Mozo.Model.Urbano;

namespace Recaudacion.Report
{
    public class PrtPagos
    {
        public void ExportaDetaleXls333(List<CreditoModel>? CreditoLst)
        {
            if (CreditoLst == null)
            {
                return;
            }

            MemoryStream memoryStream = new MemoryStream();

            SpreadsheetDocument document = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook, true);
            WorkbookPart workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();


            worksheetPart.Worksheet = new Worksheet();


            Columns columns = new Columns();
            columns.Append(1.CreateColumnData(14));//Documento,	
            columns.Append(2.CreateColumnData(30));//Cliente,	
            columns.Append(3.CreateColumnData(10)); //Etapa,
            columns.Append(4.CreateColumnData(10));//Manzana,
            columns.Append(5.CreateColumnData(10)); //Lote,
            columns.Append(6.CreateColumnData(12)); //Monto,
            columns.Append(7.CreateColumnData(25)); //Vendedor,	
            columns.Append(8.CreateColumnData(10)); //Estado,

            columns.Append(9.CreateColumnData(10));// Concepto
            columns.Append(10.CreateColumnData(14));// banco
            columns.Append(11.CreateColumnData(15));// Fecha
            columns.Append(12.CreateColumnData(15));// Operacion

            columns.Append(13.CreateColumnData(12));// Monto
            columns.Append(14.CreateColumnData(15));// BOleta
            columns.Append(15.CreateColumnData(15));// Fecha BOleta

            columns.Append(16.CreateColumnData(15));// BOleta Creditp
            columns.Append(17.CreateColumnData(15));// Fecha BOleta Credito

            columns.Append(18.CreateColumnData(10));// Estado,

            worksheetPart.Worksheet.Append(columns);

            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
            Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Reporte" };
            sheets.Append(sheet);
            worksheetPart.Worksheet.Save();


            SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());


            WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylePart.Stylesheet = ExcelXml.VocStyleSheet();
            stylePart.Stylesheet.CellFormats.Count = UInt32Value.FromUInt32((uint)stylePart.Stylesheet.CellFormats.ChildElements.Count);

            stylePart.Stylesheet.Save();



            MergeCells mergeCells = new MergeCells();

            Row row;
            //row = new Row() {  RowIndex = 1 };
            row = new Row();

            row.Append(
                ("Reporte de Pagos").ConstructCell(CellValues.String, 3U),
                "".ConstructCell(CellValues.String, 5),
                "".ConstructCell(CellValues.String, 5),
                "".ConstructCell(CellValues.String, 5),
                "".ConstructCell(CellValues.String, 5),
                "".ConstructCell(CellValues.String, 5),
                "".ConstructCell(CellValues.String, 5),
                "".ConstructCell(CellValues.String, 5),
                "".ConstructCell(CellValues.String, 5),
                "".ConstructCell(CellValues.String, 5),
                "".ConstructCell(CellValues.String, 5),
                "".ConstructCell(CellValues.String, 5),
                 "".ConstructCell(CellValues.String, 5),
                 "".ConstructCell(CellValues.String, 5),
                 "".ConstructCell(CellValues.String, 5),
                 "".ConstructCell(CellValues.String, 5),
                 "".ConstructCell(CellValues.String, 5),
                "".ConstructCell(CellValues.String, 5)
             ); sheetData.AppendChild(row);

            mergeCells.Append(new MergeCell() { Reference = new StringValue("A1:R1") });

            //linea separadora
            row = new Row();
            row.Append(
             "".ConstructCell(CellValues.String)
             ); sheetData.AppendChild(row);
            mergeCells.Append(new MergeCell() { Reference = new StringValue("A2:R2") });


            int nuRow = 16;
            worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());

            row = new Row();
            row.Append(

                "Documento".ConstructCell(CellValues.String, 2),
                "Cliente".ConstructCell(CellValues.String, 2),
                "Etapa".ConstructCell(CellValues.String, 2),//NoManzana,
                "Manzana".ConstructCell(CellValues.String, 2),//NuLote,
                "Lote".ConstructCell(CellValues.String, 2), //NuArea,
                "Monto".ConstructCell(CellValues.String, 2),
                "Vendedor".ConstructCell(CellValues.String, 2),
                "Estado".ConstructCell(CellValues.String, 2),

                "Concepto".ConstructCell(CellValues.String, 2), //BOleta,
                "Banco".ConstructCell(CellValues.String, 2),
                "Fecha".ConstructCell(CellValues.String, 2),
                "# Operación".ConstructCell(CellValues.String, 2),
                "Monto".ConstructCell(CellValues.String, 2),

                "Boleta Venta".ConstructCell(CellValues.String, 2), //BOleta,
                "Fecha Venta".ConstructCell(CellValues.String, 2), //Fecha


                "Boleta Credito".ConstructCell(CellValues.String, 2), //BOleta,
                "Fecha Credito".ConstructCell(CellValues.String, 2), //Fecha
                
                "Estado".ConstructCell(CellValues.String, 2)
                ); sheetData.AppendChild(row);

            nuRow++;

            foreach (CreditoModel Credito in CreditoLst)
            {
                nuRow++;
                row = new Row();
                row.Append(
                   Credito.Cliente_NoDocumento.Text().ConstructCell(CellValues.String, 7),
                   Credito.Cliente_NoNombreCompleto.Text().ConstructCell(CellValues.String, 7),
                   Credito.NoEtapa.Text().ConstructCell(CellValues.String, 5),
                   Credito.Lote.NoManzana.Text().ConstructCell(CellValues.String, 5),
                   Credito.Lote.NuLote.Text().ConstructCell(CellValues.Number, 5),
                   Credito.SsMonto.NumFormatExcel().ConstructCell(CellValues.Number, 6),
                   Credito.Vendedor_NoNombreCompleto.Text().ConstructCell(CellValues.String, 7),
                   Credito.NoEstReg.ConstructCell(CellValues.String, 7),

                   Credito.Pago_NoTipoPago2.ConstructCell(CellValues.String, 7),
                   Credito.Pago_NoBanco.ConstructCell(CellValues.String, 7),
                   Credito.Pago_FeOperacion.ConstructCell(CellValues.String, 5),
                   Credito.Pago_NuOperacion.ConstructCell(CellValues.String, 7),
                   Credito.Pago_SsMonto.NumFormatExcel().ConstructCell(CellValues.Number, 6),

                   Credito.Pago_NuDocumento.ConstructCell(CellValues.String, 7),
                   Credito.Pago_FeDocumento.ConstructCell(CellValues.String, 5),

                   Credito.Pago_NuDocumentoCredito.ConstructCell(CellValues.String, 7),
                   Credito.Pago_FeDocumentoCredito.ConstructCell(CellValues.String, 5),
                   
                   Credito.Pago_NoEstReg.ConstructCell(CellValues.String, 7)

                );

                sheetData.AppendChild(row);
            }




            //string TxPathLogoEmpresa = EnuTipoGeneral.FormatoArchivo.Seguridad.LogoDefaultEmpresa.With(x => { x.NoArchivo = Etapa.Empresa.NoArchivo; x.NoExtension = Etapa.Empresa.NoExtension; }).GetPathArchivoFile(_configuration);
            //ExcelXml.InsertImage(worksheetPart.Worksheet, 0, 0, 3, 1, TxPathLogoEmpresa);

            worksheetPart.Worksheet.Save();




            workbookPart.Workbook.Save();
            document.Close();


            //string NoArchivoCompleto = "Ventas" + DateTime.Now.ToString("yyyyMMddHHmss") + ".xlsx";


            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.Filter = "Excel|*.xlsx";
            saveFileDialog1.Title = "Guardar Archivo en Excel";
            //saveFileDialog1.ShowDialog();



            //var dialog = new SaveFileDialog();
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {

                File.WriteAllBytes(saveFileDialog1.FileName, memoryStream.ToArray());
                memoryStream.Close();
                ////return File(memoryStream.ToArray(), NoArchivoCompleto.TypeMime(), NoArchivoCompleto);
                //using (FileStream file = new FileStream(saveFileDialog1.FileName , FileMode.Create, System.IO.FileAccess.Write))
                //{
                //    byte[] bytes = new byte[memoryStream.Length];
                //    memoryStream.Read(bytes, 0, (int)memoryStream.Length);
                //    file.Write(bytes, 0, bytes.Length);
                //    memoryStream.Close();
                //}
                // put the rest of your file saving code here
            }

            // If the file name is not an empty string open it for saving.


        }


    }
}

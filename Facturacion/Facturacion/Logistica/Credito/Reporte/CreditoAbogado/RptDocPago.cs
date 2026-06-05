using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.Util.Excel;
using Mozo.CreditoBusiness.Reporte;
using Mozo.CreditoBusiness.Reporte.CreditoAbogado;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Util.Excel.ExcelXml;

namespace Logistica.Credito.Reporte.CreditoAbogado
{
    public class RptDocPago
    {

        public void Xlsx(CreditoModel? c)
        {
            DocPagoBusiness bDocPago = new();
            EtapaBusiness bEtapa = new();

            List<CreditoModel>? CreditoLst = bDocPago.GetAll(c).ToList();
            EtapaModel? Etapa = bEtapa.GetById(new EtapaModel() { CoEmpresa = c.CoEmpresa, CoEtapa = c.CoEtapa });

            MemoryStream memoryStream = new MemoryStream();
            SpreadsheetDocument document = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook, true);
            WorkbookPart workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();


            worksheetPart.Worksheet = new Worksheet();
            //"Etapa", "Documento", "Cliente",  "Manzana", "Lote", "Área", "Financiamiento", "Fecha", "Banco", "# Operación", "Monto"
            new double[,]  {
                            { 1, 10 },//Etapa,
                            { 2, 14 },//Documento,	
                            { 3, 30 },//Cliente,
                            
                            { 4, 10 },//Manzana,
                            { 5, 10 },//Lote,
                            { 6, 10 },//Area,
                            { 7, 15 },//Financiamiento,
                                                        
                            { 8, 15 },// Fecha
                            { 9, 12 },// Banco
                            { 10, 15 },// Operacion
                            { 11, 15 },// Operacion 2
                            { 12, 15 },// Monto operacion
                           }.AddCol(worksheetPart);

            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
            Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Reporte" };
            sheets.Append(sheet);
            worksheetPart.Worksheet.Save();


            SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());


            WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylePart.Stylesheet = ExcelXml.VocStyleSheet();
            stylePart.Stylesheet.CellFormats.Count = UInt32Value.FromUInt32((uint)stylePart.Stylesheet.CellFormats.ChildElements.Count);

            stylePart.Stylesheet.Save();

            Dictionary<string, string> commentsToAddDict = new();


            MergeCells mergeCells = new MergeCells();
            int nuRow = 0;
            Row row;

            //worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());

            nuRow++;
            new string[] {
                    "Etapa", "Documento", "Cliente",  "Manzana", "Lote", "Área", "Financiamiento", "Fecha", "Banco", "# Operación", "# POST-Operación", "Monto"
                }.AddCells(sheetData, eCellStyle.SubTituloTabla);


            nuRow++;

            int rowIndex = 5;
            foreach (CreditoModel itemCredito in CreditoLst)
            {
                uint Normal = eCellStyle.Normal;
                uint NormalNumeroEntero = eCellStyle.NormalNumeroEntero;
                uint NormalNumeroDecimal = eCellStyle.NormalNumeroDecimal;

                //"Etapa", "Documento", "Cliente",  "Manzana", "Lote", "Área", "Financiamiento", "Fecha", "Banco", "# Operación", "Monto"
                nuRow++;
                row = new Row();
                row.Append(
                   Etapa.NoEtapa.ConstructCell(Normal),
                   itemCredito.Cliente.NoDocumento.ConstructCell(Normal),
                   itemCredito.Cliente.NoNombreCompleto.ConstructCell(Normal),

                   itemCredito.Lote.NoManzana.ConstructCell(Normal),
                   itemCredito.Lote.NuLote.Text().ConstructCell(NormalNumeroEntero),
                   0.Text().ConstructCell(NormalNumeroEntero),

                   itemCredito.SsCostoTotal.NumFormatExcel().ConstructCell(NormalNumeroDecimal),

                   (itemCredito.DocPago ?? new()).FeOperacion.FechaHora().ConstructCell(Normal),
                   (itemCredito.DocPago ?? new()).NoBancoSigla.ConstructCell(Normal),
                   (itemCredito.DocPago ?? new()).NuOperacion.ConstructCell(Normal),
                   (itemCredito.DocPago ?? new()).NuOperacion2.ConstructCell(Normal),
                   (itemCredito.DocPago ?? new()).SsMonto.NumFormatExcel().ConstructCell(NormalNumeroDecimal)
                );



                sheetData.AppendChild(row);


                rowIndex = rowIndex + 1;


            }
            worksheetPart.Worksheet.Save();

            // ExcelComment.InsertComments(worksheetPart, commentsToAddDict);
            //comments.Append(commentList);
            //worksheetCommentsPart.Comments = comments;
            //worksheetCommentsPart.Comments.Save();

            //this.BuildVmlDrawingPart(vmlDrawingPart);



            //string TxPathLogoEmpresa = EnuTipoGeneral.FormatoArchivo.Seguridad.LogoDefaultEmpresa.With(x => { x.NoArchivo = Etapa.Empresa.NoArchivo; x.NoExtension = Etapa.Empresa.NoExtension; }).GetPathArchivoFile(_configuration);
            //ExcelXml.InsertImage(worksheetPart.Worksheet, 0, 0, 3, 1, TxPathLogoEmpresa);


            workbookPart.Workbook.Save();            
            document.Dispose();


            //string NoArchivoCompleto = "Ventas" + DateTime.Now.ToString("yyyyMMddHHmss") + ".xlsx";


            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.FileName = "CreditoPagos";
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

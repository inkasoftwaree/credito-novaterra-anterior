using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.Util.Excel;
using Mozo.CreditoBusiness.Reporte;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Util.Excel.ExcelXml;

namespace Logistica.Credito.Reporte.Credito
{
    public class RptCuota
    {

        public void Xlsx(CreditoModel? c, bool flComprobateOnly = false, bool flReciboOnly = false)
        {
            CreditoBusiness bCredito = new();

            CuotaBusiness bCuota = new();
            EtapaBusiness bEtapa = new();

            List<CreditoModel>? Creditolst = bCredito.GetAll(c).ToList();
            EtapaModel? Etapa = bEtapa.GetById(new EtapaModel() { CoEmpresa = c.CoEmpresa, CoEtapa = c.CoEtapa });

            foreach (CreditoModel itemCredito in Creditolst)
            {
                List<CuotaModel>? CuotaLst = null;
                if (flComprobateOnly == false && flReciboOnly == false)
                {
                    CuotaLst = bCuota.GetAll(new CuotaModel() { CoEmpresa = itemCredito.CoEmpresa, CoCredito = itemCredito.CoCredito }).ToList();
                }
                else if (flComprobateOnly == true && flReciboOnly == false)
                {
                    CuotaLst = bCuota.VentaGetAll(new CuotaModel() { CoEmpresa = itemCredito.CoEmpresa, CoCredito = itemCredito.CoCredito }).ToList();
                }
                else if (flComprobateOnly == false && flReciboOnly == true)
                {
                    CuotaLst = bCuota.DocPagoGetAll(new CuotaModel() { CoEmpresa = itemCredito.CoEmpresa, CoCredito = itemCredito.CoCredito }).ToList();
                }

                itemCredito.CuotaLst = CuotaLst;
            }

            MemoryStream memoryStream = new MemoryStream();

            SpreadsheetDocument document = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook, true);
            WorkbookPart workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();


            worksheetPart.Worksheet = new Worksheet();

            SheetViews sheetViews = new SheetViews();
            SheetView sheetView = new SheetView() { TabSelected = true, WorkbookViewId = (UInt32Value)0U };
            Pane pane = new Pane() { ActivePane = PaneValues.BottomLeft, State = PaneStateValues.Frozen, TopLeftCell = "A5", VerticalSplit = 4D };
            Selection selection = new Selection() { Pane = PaneValues.BottomLeft };
            sheetView.Append(pane);
            sheetView.Append(selection);
            sheetViews.Append(sheetView);
            worksheetPart.Worksheet.Append(sheetViews);

            new double[,]  {
                            { 1, 5 },///Codigo,	
                            { 2, 10 },///Modo,		
                            { 3, 12 },//Fecha,                            
                            { 4, 15 },//Estado bono,                     
                            { 5, 15 },//Estado	

                            { 6, 14 },//Documento,	
                            { 7, 30 },//Cliente,

                            { 8, 10 },//Etapa,
                            { 9, 10 },//Manzana,
                            { 10, 10 },//Lote,
                            { 11, 10 },//Area,
                            { 12, 15 },//Precio Total,


                            { 13, 15 },//Financiamiento,                          

                        
                            { 14, 15 },//Deuda  

                            

                            { 15, 15 },// Concepto
                            { 16, 15 },//Capital 
                            { 17, 15 },//Interes
                            { 18, 15 },//Mora
                            { 19, 15 },//Total
                            { 20, 12 },//Vencimiento
                            { 21, 15 },//Estado	
                          

                            { 22, 12 },// Tipo
                            { 23, 15 },//  N° Documento
                            { 24, 12 },// Fecha
                            { 25, 15 },// Monto
                            { 26, 15 },// Monto pagado
                            { 27, 10 },// Estado,
                            { 28, 15 },//  Nota Credito
                            { 29, 15 },// Boleta Reemplazo


                            { 30, 12 },// Fecha
                            { 31, 12 },// Banco                           
                            { 32, 15 },// operacion
                            { 33, 15 },// operacion 2
                            { 34, 15 }// Monto operacion
                            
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

            nuRow++;
            (new string[] { "Detalle de Créditos" }, new string[] { "A1:AH1" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);





            nuRow++;//linea separadora
            (new string[] { " " }, new string[] { "A2:AH2" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);

            nuRow++;
            (new string[] { "Credito", "Cliente", "Inmueble", "Financiamiento", "Prestamo", "Detalle cuota", "Comprobante", "Recibo" }, new string[] { "A3:E3", "F3:G3", "H3:L3", "M3:M3", "N3:N3", "O3:U3", "V3:AC3", "AD3:AH3" }, new[] { eFillColor.BlueLight, eFillColor.PurpleLight, eFillColor.PinkLight, eFillColor.RedLight, eFillColor.GreenLight, eFillColor.OrangeLight, eFillColor.BrownLight, eFillColor.YellowLight }).Merge(sheetData, mergeCells, eCellStyle.Titulo);


            worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());

            nuRow++;
            row = new Row();
            row.Append(
                "Codigo".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BlueLight),
                "Modo".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BlueLight),
                "Fecha".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BlueLight),
                "Estado Bono".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BlueLight),
                "Estado Crédito".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BlueLight),

                "Documento".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PurpleLight),
                "Cliente".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PurpleLight),

                "Etapa".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PinkLight),
                "Manzana".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PinkLight),
                "Lote".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PinkLight),
                "Área".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PinkLight),
                "Precio total".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PinkLight),

                 "Financiamiento".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.RedLight),


                 "Deuda".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GreenLight),


                 "Concepto".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),
                 "Capital".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),
                 "Interes".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),
                 "Mora".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),
                 "Total".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),
                 "Vencimiento".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),
                 "Estado".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),

                 "Tipo".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BrownLight),
                 "N° Documento".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BrownLight),
                 "Fecha".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BrownLight),
                 "Monto".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BrownLight),
                 "Monto pagado".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BrownLight),
                 "Estado".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BrownLight),
                 "Nota Credito".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BrownLight),
                 "Boleta reemplazo".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BrownLight),


                  "Fecha".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.YellowLight),
                 "Banco".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.YellowLight),
                 "# Operación".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.YellowLight),
                 "POS-Autorización".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.YellowLight),
                 "Monto".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.YellowLight)


            );
            sheetData.AppendChild(row);



            int rowIndex = 5;
            foreach (CreditoModel itemCredito in Creditolst)
            {
                foreach (CuotaModel itemCuota in itemCredito.CuotaLst.FindAll(X => X.Venta?.NuDocumento != null))
                {
                    uint Normal = eCellStyle.Normal;
                    uint NormalNumeroEntero = eCellStyle.NormalNumeroEntero;
                    uint NormalNumeroDecimal = eCellStyle.NormalNumeroDecimal;

                    if (itemCuota.Venta?.CoEstReg == 0)
                    {
                        Normal = eCellStyle.NormalRojo;
                        NormalNumeroEntero = eCellStyle.NormalNumeroEnteroRojo;
                        NormalNumeroDecimal = eCellStyle.NormalNumeroDecimalRojo;
                    }


                    nuRow++;
                    row = new Row();
                    row.Append(

                        itemCredito.CoCredito.CerosIzquierda(4).ConstructCell(Normal, eFillColor.BlueLight),
                        itemCredito.NoModoPago.ConstructCell(Normal, eFillColor.BlueLight),
                        itemCredito.FeCredito.FechaHora().ConstructCell(Normal, eFillColor.BlueLight),
                        itemCredito.NoEstadoBono.ConstructCell(Normal, eFillColor.BlueLight),
                        itemCredito.NoEstReg.ConstructCell(Normal, eFillColor.BlueLight),

                        itemCredito.Cliente.NoDocumento.ConstructCell(Normal, eFillColor.PurpleLight),
                        itemCredito.Cliente.NoNombreCompleto.ConstructCell(Normal, eFillColor.PurpleLight),

                        Etapa.NoEtapa.ConstructCell(Normal, eFillColor.PinkLight),
                        itemCredito.Lote.NoManzana.ConstructCell(Normal, eFillColor.PinkLight),
                        itemCredito.Lote.NuLote.Text().ConstructCell(NormalNumeroEntero, eFillColor.PinkLight),
                        0.Text().ConstructCell(NormalNumeroDecimal, eFillColor.PinkLight),
                        itemCredito.Lote.SsCosto.Text().ConstructCell(NormalNumeroDecimal, eFillColor.PinkLight),


                       itemCredito.SsFinanciamento.NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.RedLight),



                   itemCredito.SsAmorizacionDeuda.NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.GreenLight),




                       itemCuota.NoTipoCuotaNuPeriodo.ConstructCell(Normal, eFillColor.OrangeLight, "O" + rowIndex),
                       itemCuota.SsAmortizacion.NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.OrangeLight),
                       itemCuota.SsInteres.NumFormatExcel(2).ConstructCell(NormalNumeroDecimal, eFillColor.OrangeLight),
                       itemCuota.SsMora.NumFormatExcel(2).ConstructCell(NormalNumeroDecimal, eFillColor.OrangeLight),
                       itemCuota.SsCuota.NumFormatExcel(2).ConstructCell(NormalNumeroDecimal, eFillColor.OrangeLight),
                       itemCuota.FeVencimiento.FechaHora().ConstructCell(Normal, eFillColor.OrangeLight),
                       itemCuota.NoEstReg.ConstructCell(Normal, eFillColor.OrangeLight),


                       itemCuota.Venta?.NoTipoDocumentoTributario.ConstructCell(Normal, eFillColor.BrownLight, "V" + rowIndex),
                       itemCuota.Venta?.NoDocumento.ConstructCell(Normal, eFillColor.BrownLight),
                       itemCuota.Venta?.FeDocumento.FechaHora().ConstructCell(Normal, eFillColor.BrownLight),
                       itemCuota.Venta.SsMonto.NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.BrownLight),
                       (itemCuota.CuotaVenta ?? new()).SsMonto.NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.BrownLight),
                       itemCuota.Venta?.NoEstReg.ConstructCell(Normal, eFillColor.BrownLight),
                       (itemCuota.NotaCredito != null ? itemCuota.NotaCredito.NoDocumento : "").ConstructCell(Normal, eFillColor.BrownLight),
                       (itemCuota.VentaReemplazo != null ? itemCuota.VentaReemplazo.NoDocumento : "").ConstructCell(Normal, eFillColor.BrownLight),

                       (itemCuota.DocPago ?? new()).FeOperacion.FechaHora().ConstructCell(Normal, eFillColor.YellowLight, "AD" + rowIndex),
                        (itemCuota.DocPago ?? new()).NoBancoSigla.ConstructCell(Normal, eFillColor.YellowLight),
                        (itemCuota.DocPago ?? new()).NuOperacion.ConstructCell(Normal, eFillColor.YellowLight),
                         (itemCuota.DocPago ?? new()).NuOperacion2.ConstructCell(Normal, eFillColor.YellowLight),
                        (itemCuota.DocPago ?? new()).SsMonto.NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.YellowLight)
                    );



                    sheetData.AppendChild(row);


                    if (itemCuota.TxDescripcion.NoNulo())
                    {
                        commentsToAddDict.Add("O" + rowIndex, itemCuota.TxDescripcion);
                    }
                    if (itemCuota.Venta != null && itemCuota.Venta.TxDescripcion.NoNulo())
                    {
                        commentsToAddDict.Add("V" + rowIndex, itemCuota.Venta.TxDescripcion);
                    }
                    //if (itemCuota.NotaCredito != null && itemCuota.NotaCredito.TxDescripcion.NoNulo())
                    //{
                    //    commentsToAddDict.Add("V" + rowIndex, itemCuota.NotaCredito.TxDescripcion);
                    //}
                    if (itemCuota.DocPago != null && itemCuota.DocPago.TxDescripcion.NoNulo())
                    {
                        commentsToAddDict.Add("AD" + rowIndex, itemCuota.DocPago.TxDescripcion);
                    }

                    rowIndex = rowIndex + 1;
                }

            }
            worksheetPart.Worksheet.Save();

            ExcelComment.InsertComments(worksheetPart, commentsToAddDict);
            //comments.Append(commentList);
            //worksheetCommentsPart.Comments = comments;
            //worksheetCommentsPart.Comments.Save();

            //this.BuildVmlDrawingPart(vmlDrawingPart);



            //string TxPathLogoEmpresa = EnuTipoGeneral.FormatoArchivo.Seguridad.LogoDefaultEmpresa.With(x => { x.NoArchivo = Etapa.Empresa.NoArchivo; x.NoExtension = Etapa.Empresa.NoExtension; }).GetPathArchivoFile(_configuration);
            //ExcelXml.InsertImage(worksheetPart.Worksheet, 0, 0, 3, 1, TxPathLogoEmpresa);

            worksheetPart.Worksheet.Save();




            workbookPart.Workbook.Save();
            document.Dispose();


            //string NoArchivoCompleto = "Ventas" + DateTime.Now.ToString("yyyyMMddHHmss") + ".xlsx";


            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.FileName = "DetalleCreditos";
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

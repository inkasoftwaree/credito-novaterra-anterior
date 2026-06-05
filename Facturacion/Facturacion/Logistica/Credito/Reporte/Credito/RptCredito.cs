using System.Linq;

using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Drawing;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.Util.Excel;
using Mozo.CreditoBusiness.Reporte;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Util.Excel.ExcelXml;

namespace Logistica.Credito.Reporte.Credito
{
    public class RptCredito
    {
        //    @CoEmpresa Int,
        //@CoProyecto Int,
        //	@CoEtapa Int,
        //    @NoInputSearch       VARCHAR(150),
        //	@CoManzana Int,
        //    @CoModoPago Int
        public void GetAll(CreditoModel c, int flVencido, int flComision)
        {
            CreditoBusiness bCredito = new();
            EtapaBusiness bEtapa = new();
            CuotaBusiness bCuota = new();

            List<CreditoModel> lst = bCredito.GetAll(c).ToList();

            if (flVencido == 1)
            {
                lst = lst.FindAll(x => x.CreditoResumen?.QtCuotaVencio > 0);
            }
            if (flComision == 1)
            {
                lst = lst.FindAll(x => x.Comision?.FlPagaEstadoBono2 == 1 || x.Comision?.FlPagaEstadoBono3 == 1);
            }


            CreditoModel Credito = lst.FirstOrDefault();
            if (Credito == null) { Credito = new(); }

            EtapaModel? Etapa = bEtapa.GetById(new EtapaModel() { CoEmpresa = Credito.CoEmpresa, CoEtapa = Credito.CoEtapa });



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
                            { 4, 30 },//Vendedor,
                                                
                            { 5, 15 },//Estado	
                            { 6, 14 },//Documento,
                            { 7, 30 },//Cliente,	
                            { 8, 30 },//Telefono,
                            
                            { 9, 8 },//Etapa,
                            { 10, 10 },//Manzana,
                            { 11, 8 },//Lote,
                            { 12, 10 },//Area,
                            { 13, 15 },//Precio Total,
                            { 14, 15 },//Bono
                            { 15, 15 },//Estado bono, 

                            { 16, 15 },//Precio Venta
                            { 17, 15 },//Descuento
                            { 18, 15 },//Precio neto
                            { 19, 15 },//Separación
                            { 20, 15 },//Inicial
                            { 21, 15 },//Financiamiento,                            
                            { 22, 10 },//TEA
                            { 23, 10 },//TEM
                            { 24, 15 },//Monto cuota
                            { 25, 10 },//N° total cuotas,
                            { 26, 10 },//Cuotas pagadas
                            { 27, 10 },//Cuotas vencidad

                            { 28, 15 },//Amortizacion
                            { 29, 15 },//Interes
                            { 30, 15 },//Mora
                            { 31, 15 },//Total pago
                            { 32, 15 },//Deuda                          
                            
            }.AddCol(worksheetPart);

            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
            Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Creditos" };
            sheets.Append(sheet);
            worksheetPart.Worksheet.Save();
            SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());
            WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylePart.Stylesheet = ExcelXml.VocStyleSheet();
            stylePart.Stylesheet.CellFormats.Count = UInt32Value.FromUInt32((uint)stylePart.Stylesheet.CellFormats.ChildElements.Count);
            stylePart.Stylesheet.Save();
            MergeCells mergeCells = new MergeCells();

            Row row;

            (new[] { "Resumen de Créditos" }, new[] { "A1:AF1" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);

            (new[] { " " }, new[] { "A2:AF2" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo); // linea separadora

            (new[] { "Crédito", "Cliente", "Inmueble", "Bono", "Financiamiento", "Resumen Cuota", "Prestamo", }, new[] { "A3:E3", "F3:H3", "I3:M3", "N3:O3", "P3:U3", "V3:AA3", "AB3:AF3" }, new[] { eFillColor.BlueLight, eFillColor.PurpleLight, eFillColor.PinkLight, eFillColor.YellowLight, eFillColor.RedLight, eFillColor.OrangeLight, eFillColor.GreenLight }).Merge(sheetData, mergeCells, eCellStyle.Titulo);
            // 

            worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());

            row = new Row();
            row.Append(
                "Codigo".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BlueLight),
                "Modo".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BlueLight),
                "Fecha".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BlueLight),
                "Vendedor".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BlueLight),
                "Estado Crédito".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.BlueLight),

                "Documento".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PurpleLight),
                "Cliente".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PurpleLight),
                "Teléfono".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PurpleLight),

                "Etapa".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PinkLight),
                "Manzana".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PinkLight),
                "Lote".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PinkLight),
                "Área".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PinkLight),
                "Precio total".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.PinkLight),

                "Bono".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.YellowLight),
                "Estado Bono".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.YellowLight),

                 "Precio venta".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.RedLight),
                 "Descuento".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.RedLight),
                 "Precio neto".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.RedLight),
                 "Separación".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.RedLight),
                 "Inicial".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.RedLight),
                 "Financiamiento".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.RedLight),

                 "TEA".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),
                 "TEM".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),
                 "Monto cuota".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),
                 "N° Total".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),
                 "N° Pagada".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),
                 "N° Vencida".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.OrangeLight),

                 "Capital pagado".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GreenLight),
                 "Interes pagado".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GreenLight),
                 "Mora pagada".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GreenLight),
                 "Total pagado".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GreenLight),
                 "Deuda".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GreenLight)
            );
            sheetData.AppendChild(row);





            int nuRow = 5;
            foreach (CreditoModel itemCredito in lst)
            {
                uint Normal = eCellStyle.Normal;
                uint NormalNumeroEntero = eCellStyle.NormalNumeroEntero;
                uint NormalNumeroDecimal = eCellStyle.NormalNumeroDecimal;

                if (itemCredito.CoEstReg == 0)
                {
                    Normal = eCellStyle.NormalRojo;
                    NormalNumeroEntero = eCellStyle.NormalNumeroEnteroRojo;
                    NormalNumeroDecimal = eCellStyle.NormalNumeroDecimalRojo;
                }

                row = new Row();
                row.Append(
                   itemCredito.CoCredito.CerosIzquierda(4).ConstructCell(Normal, eFillColor.BlueLight),
                   itemCredito.NoModoPago.ConstructCell(Normal, eFillColor.BlueLight),
                   itemCredito.FeCredito.FechaHora().ConstructCell(Normal, eFillColor.BlueLight),
                   itemCredito.Vendedor?.NoNombreCompleto.Text().ConstructCell(Normal, eFillColor.BlueLight),
                   itemCredito.NoEstReg.ConstructCell(Normal, eFillColor.BlueLight),

                   itemCredito.Cliente.NoDocumento.ConstructCell(Normal, eFillColor.PurpleLight),
                   itemCredito.Cliente.NoNombreCompleto.ConstructCell(Normal, eFillColor.PurpleLight),
                   string.Concat(itemCredito.Cliente.NoTelefonoMovil, itemCredito.Cliente.NoTelefonoFijo.NoNulo() ? ";" + itemCredito.Cliente.NoTelefonoFijo : "").ConstructCell(Normal, eFillColor.PurpleLight),

                   Etapa.NoEtapa.ConstructCell(Normal, eFillColor.PinkLight),
                   itemCredito.Lote.NoManzana.ConstructCell(Normal, eFillColor.PinkLight),
                   itemCredito.Lote.NuLote.Text().ConstructCell(NormalNumeroEntero, eFillColor.PinkLight),
                   0.Text().ConstructCell(NormalNumeroDecimal, eFillColor.PinkLight),
                   itemCredito.Lote.SsCosto.Text().ConstructCell(NormalNumeroDecimal, eFillColor.PinkLight),


                   (itemCredito.Bono != null ? itemCredito.Bono.SsBono : 0).NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.YellowLight),
                    itemCredito.NoEstadoBono.ConstructCell(Normal, eFillColor.YellowLight),

                    ("=M" + nuRow + "-N" + nuRow).NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.RedLight),

                   itemCredito.SsDescuento.Text().ConstructCell(NormalNumeroDecimal, eFillColor.RedLight),


                   ("=P" + nuRow + "-Q" + nuRow).NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.RedLight),

                   ((itemCredito.ResumenCuotaProceso?.SsAmortizacionSeparacionPagado ?? 0) +
                   (itemCredito.ResumenCuotaProceso?.SsInteresSeparacionPagado ?? 0) +
                   (itemCredito.ResumenCuotaProceso?.SsMoraSeparacionPagado ?? 0)).NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.RedLight),


                   ((itemCredito.ResumenCuotaProceso?.SsAmortizacionInicialPagado ?? 0) +
                        (itemCredito.ResumenCuotaProceso?.SsInteresInicialPagado ?? 0) +
                        (itemCredito.ResumenCuotaProceso?.SsMoraInicialPagado ?? 0)).NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.RedLight),


                     ("=R" + nuRow + "-S" + nuRow + "-T" + nuRow).NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.RedLight),




                        (itemCredito.CuotaProceso.PqInteresAnual * 100).NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.OrangeLight),
                        (itemCredito.CuotaProceso.PqInteresMensual * 100).NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.OrangeLight),
                        itemCredito.CuotaProceso.SsMontoCuota.NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.OrangeLight),

                         itemCredito.CuotaProceso.QtPeriodo.NumFormatExcel(0).ConstructCell(NormalNumeroEntero, eFillColor.OrangeLight),
                    itemCredito.CreditoResumen?.QtCuotaPago.NumFormatExcel().ConstructCell(NormalNumeroEntero, eFillColor.OrangeLight),

                    itemCredito.CreditoResumen?.QtCuotaVencio.NumFormatExcel().ConstructCell(NormalNumeroEntero, eFillColor.OrangeLight),




                      itemCredito.CreditoResumen?.SsAmortizacionPagoCredito.NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.GreenLight),
                    itemCredito.CreditoResumen?.SsInteresPagoCredito.NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.GreenLight),
                    itemCredito.CreditoResumen?.SsMoraPagoCredito.NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.GreenLight),


                     ("=AB" + nuRow + "+AC" + nuRow + "+AD" + nuRow).NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.GreenLight),

                   itemCredito.SsAmorizacionDeuda.NumFormatExcel().ConstructCell(NormalNumeroDecimal, eFillColor.GreenLight)



                );

                sheetData.AppendChild(row);

                nuRow++;
            }


            worksheetPart.Worksheet.Save();




            workbookPart.Workbook.Save();
            document.Dispose();


            //string NoArchivoCompleto = "Ventas" + DateTime.Now.ToString("yyyyMMddHHmss") + ".xlsx";


            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.FileName = "ResumenCreditos";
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


        public void XlsContrato(CreditoModel c)
        {
            CreditoBusiness bCredito = new();
            EtapaBusiness bEtapa = new();
            CuotaBusiness bCuota = new();

            List<CreditoModel> lst = bCredito.GetAll(c).ToList();
            lst= lst.OrderBy(x => x.CoEtapa).ThenBy(y => y.Lote.NoManzana).ThenBy(z => z.Lote.NuLote).ToList();

            CreditoModel Credito = lst.FirstOrDefault();
            if (Credito == null) { Credito = new(); }

            EtapaModel? Etapa = bEtapa.GetById(new EtapaModel() { CoEmpresa = Credito.CoEmpresa, CoEtapa = Credito.CoEtapa });



            MemoryStream memoryStream = new MemoryStream();

            SpreadsheetDocument document = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook, true);
            WorkbookPart workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();
            WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();

            worksheetPart.Worksheet = new Worksheet();


            SheetViews sheetViews = new SheetViews();
            SheetView sheetView = new SheetView() { TabSelected = true, WorkbookViewId = (UInt32Value)0U };
            Pane pane = new Pane() { ActivePane = PaneValues.BottomLeft, State = PaneStateValues.Frozen, TopLeftCell = "A5", VerticalSplit = 3D };
            Selection selection = new Selection() { Pane = PaneValues.BottomLeft };
            sheetView.Append(pane);
            sheetView.Append(selection);
            sheetViews.Append(sheetView);
            worksheetPart.Worksheet.Append(sheetViews);

            new double[,]  {

                            { 1, 8 }, //Codigo,
                            { 2, 10 }, //Etapa,
                            { 3, 8 }, //Mz,
                            { 4, 10 }, //Lote,
                            { 5, 14 }, //Vista,
                            
                            { 6, 14 }, //Documento,
                            { 7, 30 }, //Cliente,	
                            { 8, 30 }, //Vendedor,
                            { 9, 10 }, ///Estado,		
                            { 10, 12 }, //Contrato,	
                                
                            { 11, 4 }, //Contrato separacion,	
                            { 12, 4 }, //Contrato NOVATERRA,	
                            { 13, 4 }, //Contrato STP,	
                            { 14, 4 }, //Vouche de pago,	
                            { 15, 4 }, //DNI propietario,	
                            { 16, 4 }, //DNI carga familiar,	
                            { 17, 4 }, //Cronogramas de pagos,	

                            { 18, 15 }, //Precio,
                            { 19, 15 }, //Descuento
                            {20, 15 }
                            
            }.AddCol(worksheetPart);

            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
            Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Creditos" };
            sheets.Append(sheet);
            worksheetPart.Worksheet.Save();
            SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());
            WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylePart.Stylesheet = ExcelXml.VocStyleSheet();
            stylePart.Stylesheet.CellFormats.Count = UInt32Value.FromUInt32((uint)stylePart.Stylesheet.CellFormats.ChildElements.Count);
            stylePart.Stylesheet.Save();
            MergeCells mergeCells = new MergeCells();

            Row row;

            (new[] { "Resumen de Contratos de Créditos" }, new[] { "A1:T1" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);

            (new[] { " " }, new[] { "A2:T2" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo); // linea separadora

          
            worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());

            row = new Row();
            row.Append(
                "Codigo".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),
                "Etapa".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),
                "Mz".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),
                "Lote".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),
                "Vista".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),

                "Documento".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),
                "Cliente".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),
                "Vendedor".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),
                "Estado".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),
                "Contrato".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),

                "Contrato separación".ConstructCell(eCellStyle.SubTituloTabla90G, eFillColor.GrayLight),
                "Contrato NOVATERRA".ConstructCell(eCellStyle.SubTituloTabla90G, eFillColor.GrayLight),
                "Formulario STP".ConstructCell(eCellStyle.SubTituloTabla90G, eFillColor.GrayLight),
                 "Voucher de pago".ConstructCell(eCellStyle.SubTituloTabla90G, eFillColor.GrayLight),
                 "DNI propietario".ConstructCell(eCellStyle.SubTituloTabla90G, eFillColor.GrayLight),
                 "DNI carga familiar".ConstructCell(eCellStyle.SubTituloTabla90G, eFillColor.GrayLight),
                 "Cronograma pagos".ConstructCell(eCellStyle.SubTituloTabla90G, eFillColor.GrayLight),

                 "Precio".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),
                 "Descuento".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight),
                 "Estado".ConstructCell(eCellStyle.SubTituloTabla, eFillColor.GrayLight)
            );
            sheetData.AppendChild(row);





            int nuRow = 5;
            foreach (CreditoModel itemCredito in lst)
            {
                uint Normal = eCellStyle.Normal;
                uint NormalNumeroEntero = eCellStyle.NormalNumeroEntero;
                uint NormalNumeroDecimal = eCellStyle.NormalNumeroDecimal;
                uint NormalCentrado = eCellStyle.NormalCentrado;

                if (itemCredito.CoEstReg == 0)
                {
                    Normal = eCellStyle.NormalRojo;
                    NormalNumeroEntero = eCellStyle.NormalNumeroEnteroRojo;
                    NormalNumeroDecimal = eCellStyle.NormalNumeroDecimalRojo;
                    NormalCentrado = eCellStyle.NormalCentradoRojo;
                }

                row = new Row();
                row.Append(
                   itemCredito.CoCredito.CerosIzquierda(4).ConstructCell(Normal),
                   Etapa.NoEtapa.ConstructCell(Normal),
                   itemCredito.Lote.NoManzana.ConstructCell(Normal),
                   itemCredito.Lote.NuLote.Text().ConstructCell(NormalNumeroEntero),
                   itemCredito.Lote.TxDescripcion.Text().ConstructCell(Normal),

                   itemCredito.Cliente.NoDocumento.ConstructCell(Normal),
                   itemCredito.Cliente.NoNombreCompleto.ConstructCell(Normal),

                   itemCredito.Vendedor?.NoNombreCompleto.Text().ConstructCell(Normal),
                   itemCredito.NoModoPago.ConstructCell(Normal),

                   (itemCredito.FlEntregado == 1 ? "Entregado" : "").ConstructCell(Normal),

                   (itemCredito.FlContratoSeparacion == 1 ? "OK":"").ConstructCell(NormalCentrado),
                   (itemCredito.FlContratoNovaterra == 1 ? "OK" : "").ConstructCell(NormalCentrado),
                   (itemCredito.FlFormularioSTP == 1 ? "OK" : "").ConstructCell(NormalCentrado),
                   (itemCredito.FlVoucherPago == 1 ? "OK" : "").ConstructCell(NormalCentrado),
                   (itemCredito.FlDniPropietario == 1 ? "OK" : "").ConstructCell(NormalCentrado),
                   (itemCredito.FlDniCargaFamiliar == 1 ? "OK" : "").ConstructCell(NormalCentrado),
                   (itemCredito.FlCronograma == 1 ? "OK" : "").ConstructCell(NormalCentrado),

                   itemCredito.Lote.SsCosto.Text().ConstructCell(NormalNumeroDecimal),
                   itemCredito.SsDescuento.Text().ConstructCell(NormalNumeroDecimal),
                   itemCredito.NoEstReg.ConstructCell(NormalCentrado)

                );

                sheetData.AppendChild(row);

                nuRow++;
            }


            worksheetPart.Worksheet.Save();




            workbookPart.Workbook.Save();
            document.Dispose();


            //string NoArchivoCompleto = "Ventas" + DateTime.Now.ToString("yyyyMMddHHmss") + ".xlsx";


            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.FileName = "ResumenContrato";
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

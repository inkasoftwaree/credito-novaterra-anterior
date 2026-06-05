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
    public class RptComision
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
            ComisionBusiness bComision = new();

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


            new double[,]  {
                            { 1, 10 },///Modo,		
                            { 2, 12 },//Fecha,	
                            { 3, 30 },//Cliente,	
                            { 4, 14 },//Documento,
                            { 5, 10 },//Etapa,
                            { 6, 10 },//Manzana,
                            { 7, 10 },//Lote,
                            { 8, 15 },//Bono,
                            { 9, 15 },//Financiamiento,
                            { 10, 15 },//Monto Cancelado,
                            { 11, 15 },//Deuda
                            { 12, 15 },//# Cuota Vencida
                            { 13, 15 },//# Cuota Vencida
                            { 14, 15 },//Vendedor,	
                            { 15, 30 },//Estado,                     
                            { 16, 15 },//Estado,    

                             { 17, 15 },//Estado,    
                              { 18, 15 },//Estado,    
                               { 19, 15 },//Estado,    
                                { 20, 15 },//Estado,    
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
            (new string[] { "Reporte de Comisiones" }, new string[] { "A1:T1" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);

            (new string[] { " " }, new string[] { "A2:T2" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);

            (new string[] { "Crédito", "Comisión" }, new string[] { "A3:N3", "O3:T3" }, new[] { eFillColor.None, eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);

            int nuRow = 16;
            worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());

            Dictionary<string, string> commentsToAddDict = new();
            new string[] {
                    "Modo","Fecha","Cliente","Documento", "Etapa","Manzana","Lote","Bono","Financiamiento","Total","Cancelado","Deuda","# Cuota Vencida","Estado","Vendedor","Estado Bono","Abono 1" ,"Fecha Pago 1","Abono 2" ,"Fecha Pago 2",
                }.AddCells(sheetData, eCellStyle.SubTituloTabla);

            int rowIndex = 5;
            foreach (CreditoModel itemCredito in lst)
            {
                List<ComisionModel> ComisionLst = bComision.GetAll(new ComisionModel() { CoEmpresa = itemCredito.CoEmpresa, CoCredito = itemCredito.CoCredito }).ToList();

                decimal? SsMonto1 = null;
                decimal? SsMonto2 = null;

                string FePago1 = null;
                string FePago2 = null;

                string TxDescripcion1 = null;
                string TxDescripcion2 = null;

                ComisionModel Comision1 = ComisionLst.FirstOrDefault(x => x.CoEstadoBono == 2);
                if (Comision1 != null)
                {
                    SsMonto1 = Comision1.SsMonto;
                    FePago1 = Comision1.FePago.FechaHora();
                    TxDescripcion1 = Comision1.TxDescripcion;
                }

                ComisionModel Comision2 = ComisionLst.FirstOrDefault(x => x.CoEstadoBono == 3);
                if (Comision2 != null)
                {
                    SsMonto2 = Comision2.SsMonto;
                    FePago2 = Comision2.FePago.FechaHora();
                    TxDescripcion2 = Comision2.TxDescripcion;
                }

                nuRow++;
                row = new Row();
                row.Append(
                   itemCredito.NoModoPago.ConstructCell(),
                   itemCredito.FeCredito.FechaHora().ConstructCell(),
                   itemCredito.Cliente.NoNombreCompleto.ConstructCell(),
                   itemCredito.Cliente.NoDocumento.ConstructCell(),
                   Etapa.NoEtapa.ConstructCell(),
                   itemCredito.Lote.NoManzana.ConstructCell(),
                   itemCredito.Lote.NuLote.Text().ConstructCell(eCellStyle.NormalNumeroEntero),
                   (itemCredito.Bono != null ? itemCredito.Bono.SsBono : 0).NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                   itemCredito.SsFinanciamento.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),

                     ((itemCredito.SsFinanciamento ?? 0) + (itemCredito.Bono != null ? itemCredito.Bono.SsBono : 0)).NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),

                   itemCredito.CreditoResumen?.SsAmortizacionPagoCredito.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                   itemCredito.SsAmorizacionDeuda.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                   itemCredito.CreditoResumen.QtCuotaVencio.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroEntero),
                   itemCredito.NoEstReg.ConstructCell(),
                   itemCredito.Vendedor?.NoNombreCompleto.Text().ConstructCell(),
                   itemCredito.NoEstadoBono.ConstructCell(),
                   SsMonto1.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal, eFillColor.None, "Q" + rowIndex),
                   FePago1.ConstructCell(eCellStyle.Normal),
                   SsMonto2.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal, eFillColor.None, "S" + rowIndex),
                   FePago2.ConstructCell(eCellStyle.Normal)
                );
                sheetData.AppendChild(row);

                // q s
                if (TxDescripcion1.NoNulo())
                {
                    commentsToAddDict.Add("Q" + rowIndex, TxDescripcion1);
                }
                if (TxDescripcion2.NoNulo())
                {
                    commentsToAddDict.Add("S" + rowIndex, TxDescripcion2);
                }

                rowIndex = rowIndex + 1;

            }




            //string TxPathLogoEmpresa = EnuTipoGeneral.FormatoArchivo.Seguridad.LogoDefaultEmpresa.With(x => { x.NoArchivo = Etapa.Empresa.NoArchivo; x.NoExtension = Etapa.Empresa.NoExtension; }).GetPathArchivoFile(_configuration);
            //ExcelXml.InsertImage(worksheetPart.Worksheet, 0, 0, 3, 1, TxPathLogoEmpresa);

            worksheetPart.Worksheet.Save();

            ExcelComment.InsertComments(worksheetPart, commentsToAddDict);


            workbookPart.Workbook.Save();
            document.Dispose();


            //string NoArchivoCompleto = "Ventas" + DateTime.Now.ToString("yyyyMMddHHmss") + ".xlsx";


            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.FileName = "ResumenComision";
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

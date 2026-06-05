using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.Util.Excel;
using Mozo.CreditoBusiness.Reporte;
using Mozo.MaestroBusiness;
using Mozo.Model;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Util.Excel.ExcelXml;

namespace Logistica.Credito.Reporte.Credito
{
    public class RptCronograma
    {
        public void Xlsx(CreditoModel? Credito, CuotaProcesoModel? CuotaProceso)
        {
            CreditoBusiness bCredito = new();
            CuotaProcesoBusiness bCuotaProceso = new();
            EtapaBusiness bEtapa = new();
            CuotaBusiness bCuota = new();
            TelCorBusiness bTelCor = new();

            Credito = bCredito.GetById(Credito);

            List<TelCorModel> TelCorLst = bTelCor.GetAllActivo(new TelCorModel() { CoEmpresa = Credito.CoEmpresa, CoPersona = Credito.CoCliente, CoOrigen = 2 }).ToList();

            EtapaModel? Etapa = bEtapa.GetById(new EtapaModel() { CoEmpresa = Credito.CoEmpresa, CoEtapa = Credito.CoEtapa });
            CuotaProceso = bCuotaProceso.GetById(new CuotaProcesoModel() { CoEmpresa = CuotaProceso.CoEmpresa, CoCuotaProceso = CuotaProceso.CoCuotaProceso });


            List<CuotaModel?>? CuotaLst = bCuota.GetAllByCuotaProceso(new CuotaModel() { CoEmpresa = Credito.CoEmpresa, CoCuotaProceso = CuotaProceso.CoCuotaProceso }).ToList();

            List<CuotaModel?>? CuotaLstCuotaAutomatico = CuotaLst.Where(x => x.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Cuota).ToList();

            decimal? SsSeparacion = 0;
            CuotaModel Separacion = CuotaLst.Find(x => x.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Separación);
            if (Separacion != null)
            {
                SsSeparacion = Separacion.SsCuota;
            }
            decimal? SsInicial = 0;
            CuotaModel Inicial = CuotaLst.Find(x => x.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Inicial);
            if (Inicial != null)
            {
                SsInicial = Inicial.SsCuota;
            }
            decimal? SsFinanciamiento = CuotaProceso.SsFinanciamiento + SsSeparacion + SsInicial;

            MemoryStream memoryStream = new MemoryStream();

            SpreadsheetDocument document = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook, true);
            WorkbookPart workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();

            WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            worksheetPart.Worksheet = new Worksheet();


            new double[,]  {
                            { 1, 16 },//Documento,	
                            { 2, 16 },//Cliente,
                            { 3, 16 },//Etapa,
                            { 4, 16 },//Manzana,
                            { 5, 16 },//Lote,
                            { 6, 16 }
                           }.AddCol(worksheetPart);

            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
            Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Cronograma" };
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

            (new string[] { "CRONOGRAMA DE PAGOS" }, new string[] { "A1:F1" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);


            (new string[] { " " }, new string[] { "A2:F2" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);
            //linea separadora



            row = new Row();
            row.Append(
                 " ".ConstructCell(),
                 " ".ConstructCell(),
                 " ".ConstructCell(),
                 " ".ConstructCell(),
                 "Fecha Crédito:".ConstructCell(eCellStyle.SubTitulo),
                  Credito.FeCredito.FechaHora().ConstructCell()
             ); sheetData.AppendChild(row);
            mergeCells.Append(new MergeCell() { Reference = new StringValue("A3:D3") });

            row = new Row();
            row.Append(
             "Nombres:".ConstructCell(eCellStyle.SubTitulo),
                Credito.Cliente.NoNombreCompleto.ConstructCell(),
                "".ConstructCell(),
                  "".ConstructCell(),
                string.Concat(Credito.Cliente.NoTipoDocumentoSigla, ":").ConstructCell(eCellStyle.SubTitulo),
                Credito.Cliente.NuDocumento.ConstructCell()
             ); sheetData.AppendChild(row);
            mergeCells.Append(new MergeCell() { Reference = new StringValue("B4:D4") });

            row = new Row();
            row.Append("Dirección:".ConstructCell(eCellStyle.SubTitulo),
             string.Concat(Credito.Cliente.NoDireccion, " distrito de ", Credito.Cliente.NoDistrito, " provincia de ", Credito.Cliente.NoProvincia, " departamento de ", Credito.Cliente.NoDepartamento, (Credito.Cliente.NoReferencia.NoNulo() ? " - Referencia: " + Credito.Cliente.NoReferencia : "")).ConstructCell(eCellStyle.NormalCentradoWrapText),
              "".ConstructCell(eCellStyle.NormalCentradoWrapText),
              "".ConstructCell(eCellStyle.NormalCentradoWrapText),
              "".ConstructCell(eCellStyle.NormalCentradoWrapText),
              "".ConstructCell(eCellStyle.NormalCentradoWrapText)
             ); row.CustomHeight = true; row.Height = 40; sheetData.AppendChild(row);

            mergeCells.Append(new MergeCell() { Reference = new StringValue("B5:F5") });

            row = new Row();
            row.Append(
             "Télefono:".ConstructCell(eCellStyle.SubTitulo),
              (TelCorLst.NoTelefonoMovilAl() + " " + TelCorLst.NoTelefonoFijoAll()).ConstructCell(),
              "".ConstructCell(),
              "Email:".ConstructCell(eCellStyle.SubTitulo),
              TelCorLst.NoCorreoElectronicoAll().ConstructCell(),
              "".ConstructCell()
             ); sheetData.AppendChild(row);

            mergeCells.Append(new MergeCell() { Reference = new StringValue("B6:C6") });
            mergeCells.Append(new MergeCell() { Reference = new StringValue("E6:F6") });

            //linea separadora
            row = new Row();
            row.Append(
             " ".ConstructCell()
             ); sheetData.AppendChild(row);
            mergeCells.Append(new MergeCell() { Reference = new StringValue("A7:F7") });


            //worksheet.Cell(9, 10).Style.NumberFormat.Format = "#,##0.00\\%"; 
            //Lote
            row = new Row();
            row.Append(
                "Manzana:".ConstructCell(eCellStyle.SubTitulo),
                 Credito.Lote.NoManzana.ConstructCell(),
                 "".ConstructCell(),
                 "".ConstructCell(),
                 "T.E.A.:".ConstructCell(eCellStyle.SubTitulo),
                (CuotaProceso.PqInteresAnual * 100).NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal)
             ); sheetData.AppendChild(row);


            row = new Row();
            row.Append(
                "Lote:".ConstructCell(eCellStyle.SubTitulo),
                 Credito.Lote.NuLote.Text().ConstructCell(eCellStyle.NormalNumeroEntero),
                 "".ConstructCell(),
                 "".ConstructCell(),
                  "T.E.M.:".ConstructCell(eCellStyle.SubTitulo),
                //(Credito.PqInteresMensual * 100).NumFormatExcel().ConstructCell(CellValues.Number, 6)
                "=((1+(F8/100))^(1/12)-1)*100".NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal)
             ); sheetData.AppendChild(row);
            //=((1+(I2/100))^(1/12)-1)*100

            row = new Row();
            row.Append(
               "Etapa:".ConstructCell(eCellStyle.SubTitulo),
               Etapa.NoEtapa.Text().ConstructCell(),
               "".ConstructCell(),
               "".ConstructCell(),
               "N° Pagos:".ConstructCell(eCellStyle.SubTitulo),
               CuotaProceso.QtPeriodo.Text().ConstructCell(eCellStyle.NormalNumeroEntero)
             ); sheetData.AppendChild(row);


            row = new Row();
            row.Append(
                "Área total:".ConstructCell(eCellStyle.SubTitulo),
                 0.NumFormatExcel(1).ConstructCell(eCellStyle.NormalNumeroDecimal),
                 "".ConstructCell(),
                 "".ConstructCell(),
                 "Separación:".ConstructCell(eCellStyle.SubTitulo),
                 SsSeparacion.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal)
             ); sheetData.AppendChild(row);




            row = new Row();
            row.Append(
                "Área construida:".ConstructCell(eCellStyle.SubTitulo),
                 Credito.Lote.NuAreaTechada.NumFormatExcel(1).ConstructCell(eCellStyle.NormalNumeroDecimal),
                   "".ConstructCell(),
                 "".ConstructCell(),
                 "Monto inicial:".ConstructCell(eCellStyle.SubTitulo),
               SsInicial.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal)
             ); sheetData.AppendChild(row);



            row = new Row();
            row.Append(
                "Área libre:".ConstructCell(eCellStyle.SubTitulo),
                  "=B11-B12".NumFormatExcel(1).ConstructCell(eCellStyle.NormalNumeroDecimal),
                     "".ConstructCell(),
                 "".ConstructCell(),
                 "Financiamiento:".ConstructCell(eCellStyle.SubTitulo),
               "=B14-F12-F11".NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal)
             ); sheetData.AppendChild(row);



            row = new Row();
            row.Append(
                "Costo:".ConstructCell(eCellStyle.SubTitulo),
                SsFinanciamiento.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                "".ConstructCell(),
                "".ConstructCell(),
                "Intereses:".ConstructCell(eCellStyle.SubTitulo),
               "=-CUMIPMT(((1+(F8/100))^(1/12))-1,F10,F13,1,F10,0)".NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal)

             ); sheetData.AppendChild(row);




            row = new Row();
            row.Append(
                "Bono:".ConstructCell(eCellStyle.SubTitulo),
                  Credito.Bono?.SsBono.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                     "".ConstructCell(),
                 "".ConstructCell(),
                  "Total:".ConstructCell(eCellStyle.SubTitulo),
                "=SUM(F13:F14)".ConstructCell(eCellStyle.NormalNumeroDecimal)
             ); sheetData.AppendChild(row);

            row = new Row();
            row.Append(
                "Total:".ConstructCell(eCellStyle.SubTitulo),
                  "=B14+B15".NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                     "".ConstructCell(),
                 "".ConstructCell(),
                "Cuota mensual:".ConstructCell(eCellStyle.SubTitulo),
               ("=PMT(((1+(F8/100))^(1/12))-1,F10,-(F13*(1+" + (Etapa.PqITF / 100) + ")))").NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal)
             ); sheetData.AppendChild(row);



            //linea separadora
            row = new Row();
            row.Append(
             " ".ConstructCell()
             ); sheetData.AppendChild(row);
            mergeCells.Append(new MergeCell() { Reference = new StringValue("A17:F17") });


            int nuRow = 17;
            worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());

            row = new Row();
            row.Append(
                "Periodo".ConstructCell(eCellStyle.SubTituloTabla),
                "Saldo capital".ConstructCell(eCellStyle.SubTituloTabla),
                "Amortización".ConstructCell(eCellStyle.SubTituloTabla),
                "Interes".ConstructCell(eCellStyle.SubTituloTabla),
                "Cuota".ConstructCell(eCellStyle.SubTituloTabla),
                "Vencimiento".ConstructCell(eCellStyle.SubTituloTabla)
                ); sheetData.AppendChild(row);
            nuRow++;

            row = new Row();
            row.Append(
              "0".ConstructCell(eCellStyle.NormalNumeroEntero),
              "=F13".NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
              "".ConstructCell(),
              "".ConstructCell(),
               "".ConstructCell(),
               "".ConstructCell()
              ); sheetData.AppendChild(row);
            nuRow++;

            int NuFila = 20;
            foreach (CuotaModel Cuota in CuotaLstCuotaAutomatico)
            {
                // Row row;
                //row = new Row() { RowIndex = 1 };
                //sheetData.Append(row);
                nuRow++;
                row = new Row();

                //row.Append(
                //   Cuota.NuPeriodo.Text().ConstructCell(CellValues.Number, 5),
                //   Cuota.SsSaldoCapital.NumFormatExcel().ConstructCell(CellValues.Number, 6),
                //   Cuota.SsAmortizacion.NumFormatExcel().ConstructCell(CellValues.Number, 6),
                //   Cuota.SsInteres.NumFormatExcel().ConstructCell(CellValues.Number, 6),
                //   Cuota.SsCuota.NumFormatExcel().ConstructCell(CellValues.Number, 6),
                //   Cuota.FeVencimiento.FechaHora().ConstructCell(CellValues.String, 5)
                //   ); sheetData.AppendChild(row);

                row.Append(
                 Cuota.NuPeriodo.Text().ConstructCell(eCellStyle.NormalNumeroEntero),
                 ("=B" + (NuFila - 1) + "-C" + NuFila).NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                 ("=E" + NuFila + "-D" + NuFila).NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                  ("=B" + (NuFila - 1) + "*(((1+($F$8/100))^(1/12))-1)").NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                 "=$F$16".NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                 Cuota.FeVencimiento.FechaHora().ConstructCell()
                 ); sheetData.AppendChild(row);
                NuFila = NuFila + 1;


            }
            nuRow++;


            row = new Row(); row.Append(" ".ConstructCell()); sheetData.AppendChild(row); nuRow++;


            row = new Row();
            row.Append(
                "FIRMA DEL CLIENTE".ConstructCell(eCellStyle.Especial_Firma),
                "".ConstructCell(eCellStyle.Especial_Firma),
                "".ConstructCell(eCellStyle.Especial_Firma),
                "FIRMA DEL ASESOR".ConstructCell(eCellStyle.Especial_Firma),
                "".ConstructCell(eCellStyle.Especial_Firma),
                "".ConstructCell(eCellStyle.Especial_Firma)
                ); sheetData.AppendChild(row);

            mergeCells.Append(new MergeCell() { Reference = new StringValue("A" + nuRow + ":C" + (nuRow + 4)) });
            mergeCells.Append(new MergeCell() { Reference = new StringValue("D" + nuRow + ":F" + (nuRow + 4)) });


            //string TxPathLogoEmpresa = EnuTipoGeneral.FormatoArchivo.Seguridad.LogoDefaultEmpresa.With(x => { x.NoArchivo = Etapa.Empresa.NoArchivo; x.NoExtension = Etapa.Empresa.NoExtension; }).GetPathArchivoFile(_configuration);
            //string TxPathLogoProyecto = EnuTipoGeneral.FormatoArchivo.Urbano.LogoProyecto.With(x => { x.CoEmpresa = Credito.CoEmpresa; x.NoArchivo = Etapa.Proyecto.NoArchivo; x.NoExtension = Etapa.Proyecto.NoExtension; }).GetPathArchivoFile(_configuration);


            //ExcelXml.InsertImage(worksheetPart.Worksheet, 0, 0, 3, 1, TxPathLogoEmpresa);
            //ExcelXml.InsertImage(worksheetPart.Worksheet, 14.8, 0, 3, 1, TxPathLogoProyecto);


            worksheetPart.Worksheet.Save();

            /*Print Area*/
            DefinedNames definedNames = new DefinedNames();
            DefinedName printAreaDefName = new DefinedName() { Name = "_xlnm.Print_Area", LocalSheetId = (UInt32Value)0U };
            printAreaDefName.Text = "Cronograma!$A$1:$F$" + (nuRow + 4);
            definedNames.Append(printAreaDefName);
            workbookPart.Workbook.Append(definedNames);
            /*Print Area*/

            workbookPart.Workbook.Save();
            document.Dispose();


            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.FileName = "Cronograma";
            saveFileDialog1.Filter = "Excel|*.xlsx";
            saveFileDialog1.Title = "Guardar Archivo en Excel";
            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {

                File.WriteAllBytes(saveFileDialog1.FileName, memoryStream.ToArray());
                memoryStream.Close();

            }

            //string NoArchivoCompleto = "Cronograma" + DateTime.Now.ToString("yyyyMMddHHmss") + ".xlsx";


            //return File(memoryStream.ToArray(), NoArchivoCompleto.TypeMime(), NoArchivoCompleto);

        }





    }
}

using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.Util.Excel;

using Mozo.CreditoBusiness.Reporte;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Util.Excel.ExcelXml;

namespace Logistica.Credito.Lote.Reporte
{
    public class RptLote
    {
        public void ImportaXls(string fileName, int? coEtapa)
        {
            ManzanaBusiness bManzanaRpt = new();
            Mozo.CreditoBusiness.ManzanaBusiness bManzana = new();
            LoteBusiness bLoteRpt = new();
            Mozo.CreditoBusiness.LoteBusiness bLote = new();
            EtapaBusiness bEtapa = new();

            EtapaModel Etapa = bEtapa.GetById(new EtapaModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoEtapa = coEtapa });

            int nuRow = 2;

            List<LoteModel> LoteLst = new();
            List<ManzanaModel> ManzanLst = bManzanaRpt.GetAll(new ManzanaModel() { CoEmpresa = Etapa.CoEmpresa, CoEtapa = Etapa.CoEtapa }).ToList();

            using (SpreadsheetDocument spreadsheetDocument = SpreadsheetDocument.Open(fileName, false))
            {
                WorkbookPart workbookPart = spreadsheetDocument.WorkbookPart;
                WorksheetPart worksheetPart = workbookPart.WorksheetParts.First();
                OpenXmlReader reader = OpenXmlReader.Create(worksheetPart);
                while (reader.Read())
                {
                    if (reader.ElementType == typeof(Row))
                    {
                        LoteModel lote = null;
                        reader.ReadFirstChild();
                        do
                        {
                            if (reader.ElementType == typeof(Cell))
                            {
                                Cell? c = (Cell?)reader.LoadCurrentElement();
                                string cellValue;
                                if (c.DataType != null && c.DataType == CellValues.SharedString)
                                {
                                    SharedStringItem ssi = workbookPart.SharedStringTablePart.SharedStringTable.Elements<SharedStringItem>().ElementAt(int.Parse(c.CellValue.InnerText));
                                    cellValue = ssi.Text.Text;
                                }
                                else
                                {
                                    if (c.CellValue == null)
                                    {
                                        cellValue = "";
                                    }
                                    else
                                    {
                                        cellValue = c.CellValue.InnerText ?? "";
                                    }
                                }

                                //string dd = c.CellReference.Value.Substring(1);

                                if (c.CellReference.Value == "A" + nuRow)
                                {
                                    lote = new();
                                    lote.CoEtapa = coEtapa;
                                    lote.NoManzana = cellValue;
                                }
                                if (c.CellReference.Value == "B" + nuRow)
                                {
                                    lote.NuLote = cellValue.Num();
                                }
                                if (c.CellReference.Value == "C" + nuRow)
                                {
                                    lote.TxDescripcion = cellValue;
                                }
                                if (c.CellReference.Value == "D" + nuRow)
                                {
                                    lote.SsCosto = cellValue.Deci();
                                }
                                if (c.CellReference.Value == "E" + nuRow)
                                {
                                    lote.NuAreaTechada = cellValue.Deci();
                                    nuRow = nuRow + 1;
                                    LoteLst.Add(lote);
                                }
                            }
                        } while (reader.ReadNextSibling());



                        //if (reader.ElementType == typeof(CellValue))
                        //{
                        //    text = text + " " + reader.GetText();
                        //    Console.Write(text + " ");
                        //}
                    }
                }


                IEnumerable<IGrouping<string?, LoteModel>> groupManzana = LoteLst.GroupBy(x => x.NoManzana);

                foreach (IGrouping<string?, LoteModel> itemManzana in groupManzana)
                {
                    ManzanaModel? existManzana = ManzanLst.Find(x => x.NoManzana == itemManzana.Key);
                    if (existManzana == null)
                    {
                        existManzana = new();
                        existManzana.CoEmpresa = Etapa.CoEmpresa;
                        existManzana.CoProyecto = Etapa.CoProyecto;
                        existManzana.CoEtapa = Etapa.CoEtapa;
                        existManzana.NoManzana = itemManzana.Key;
                        existManzana.CoTipoManzana = EnuTipoGeneral.Urbano.TipoManzana.Lote;
                        existManzana.CoManzana = bManzana.Insert(existManzana);
                        ManzanLst.Add(existManzana);
                    }


                    foreach (LoteModel itemLote in LoteLst.Where(x => x.NoManzana == existManzana.NoManzana))
                    {
                        itemLote.CoManzana = existManzana.CoManzana;
                    }
                }



                foreach (LoteModel itemLote in LoteLst)
                {
                    LoteModel existLote = bLote.Exist(new LoteModel() { CoEmpresa = Etapa.CoEmpresa, CoProyecto = Etapa.CoProyecto, CoEtapa = Etapa.CoEtapa, CoManzana = itemLote.CoManzana, NuLote = itemLote.NuLote });
                    if (existLote == null)
                    {
                        itemLote.FlCostoManual = 1;
                        itemLote.CoEmpresa = Etapa.CoEmpresa;
                        itemLote.CoProyecto = Etapa.CoProyecto;
                        itemLote.CoEtapa = Etapa.CoEtapa;
                        itemLote.CoLote = bLote.Insert(itemLote);
                    }
                    else
                    {
                        itemLote.FlCostoManual = 1;
                        itemLote.CoLote = existLote.CoLote;
                        itemLote.CoEmpresa = Etapa.CoEmpresa;
                        itemLote.CoProyecto = Etapa.CoProyecto;
                        itemLote.CoEtapa = Etapa.CoEtapa;

                        bLote.UpdateImport(itemLote);
                    }
                }


                //Console.WriteLine();
                //Console.ReadKey();
            }
        }

        public void SaveFormatLote()
        {
            MemoryStream memoryStream = new MemoryStream();
            SpreadsheetDocument document = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook, true);
            WorkbookPart workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();
            WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();
            worksheetPart.Worksheet = new Worksheet();



            new double[,]  {
                            { 1, 13 },//Manzana
                            { 2, 12 },//Lote
                            { 3, 30 },//Descripcion
                            { 4, 15 },//Precio
                            { 5, 17 },//Área construida                      
                           }.AddCol(worksheetPart);

            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
            Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "FormatoImportarLote" };
            sheets.Append(sheet);

            SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());


            WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylePart.Stylesheet = ExcelXml.VocStyleSheet();
            stylePart.Stylesheet.CellFormats.Count = UInt32Value.FromUInt32((uint)stylePart.Stylesheet.CellFormats.ChildElements.Count);


            Row row;
            new string[] {
                   "Manzana", "Lote", "Descripción", "Precio", "Área Construida"
                }.AddCells(sheetData, eCellStyle.SubTituloTabla);



            workbookPart.Workbook.Save();
                        
            document.Dispose();

            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.FileName = "FormatoImportarLote";
            saveFileDialog1.Filter = "Excel|*.xlsx";
            saveFileDialog1.Title = "Guardar Archivo en Excel";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                File.WriteAllBytes(saveFileDialog1.FileName, memoryStream.ToArray());
                memoryStream.Close();

            }

        }

        public void ExportaXls(LoteModel c)
        {
            LoteBusiness bLote = new();
            EtapaBusiness bEtapa = new();

            List<LoteModel> LoteLst = bLote.GetAll(c).ToList();
            LoteLst = LoteLst.OrderBy(x => x.NoManzana).ThenBy(y => y.NuLote).ToList();

            LoteModel LoteFirst = LoteLst.FirstOrDefault();
            if (LoteFirst == null) { LoteFirst = new(); }

            EtapaModel? Etapa = bEtapa.GetById(new EtapaModel() { CoEmpresa = LoteFirst.CoEmpresa, CoEtapa = LoteFirst.CoEtapa });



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
                            { 1, 13 },//Manzana
                            { 2, 12 },//Lote
                            { 3, 30 },//Descripcion
                            { 4, 15 },//Precio
                            { 5, 17 },//Área construida
                            { 6, 15 },//Área Lote                   
                            { 7, 15 },// Perimetro                         
                            { 8, 17 },//"Estado registro
                            { 9, 15 },//"Estado venta      
                           }.AddCol(worksheetPart);

            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
            Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Lotes" };
            sheets.Append(sheet);
            worksheetPart.Worksheet.Save();

            SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());

            WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylePart.Stylesheet = ExcelXml.VocStyleSheet();
            stylePart.Stylesheet.CellFormats.Count = UInt32Value.FromUInt32((uint)stylePart.Stylesheet.CellFormats.ChildElements.Count);

            stylePart.Stylesheet.Save();



            MergeCells mergeCells = new MergeCells();

            Row row;
            (new string[] { "Lotes del proyecto: " + Etapa.Proyecto.NoProyecto + " - etapa " + Etapa.NoEtapa }, new string[] { "A1:I1" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);




            //linea separadora
            (new string[] { " " }, new string[] { "A2:I2" }, new[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);

            int nuRow = 16;
            worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());


            new string[] {
                    "Manzana", "Lote", "Descripción", "Precio",  "Área construida", "Área Lote", "Perimetro", "Estado registro", "Estado venta"
                }.AddCells(sheetData, eCellStyle.SubTituloTabla);

            nuRow++;

            foreach (LoteModel itemLote in LoteLst)
            {
                PlanoModel plano = itemLote.BlPlano.Deserializa<PlanoModel>();
                if (plano == null)
                    plano = new();

                nuRow++;
                row = new Row();

                row.Append(
                   itemLote.NoManzana.ConstructCell(),
                   itemLote.NuLote.Text().ConstructCell(eCellStyle.NormalNumeroEntero),
                   itemLote.TxDescripcion.ConstructCell(),
                   itemLote.SsCosto.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                   itemLote.NuAreaTechada.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),
                   plano.SsArea.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),

                   plano.SsPerimeter.NumFormatExcel().ConstructCell(eCellStyle.NormalNumeroDecimal),

                   (itemLote.CoEstReg == 1 ? "Activo" : "Inactivo").ConstructCell(eCellStyle.NormalCentrado),
                   (itemLote.FlVendido == 1 ? "Vendido" : "").ConstructCell(eCellStyle.NormalCentrado)
                );

                sheetData.AppendChild(row);
            }


            //string TxPathLogoEmpresa = EnuTipoGeneral.FormatoArchivo.Seguridad.LogoDefaultEmpresa.With(x => { x.NoArchivo = Etapa.Empresa.NoArchivo; x.NoExtension = Etapa.Empresa.NoExtension; }).GetPathArchivoFile(_configuration);
            //ExcelXml.InsertImage(worksheetPart.Worksheet, 0, 0, 3, 1, TxPathLogoEmpresa);

            worksheetPart.Worksheet.Save();

            workbookPart.Workbook.Save();
            document.Dispose();


            //string NoArchivoCompleto = "Ventas" + DateTime.Now.ToString("yyyyMMddHHmss") + ".xlsx";


            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.FileName = "Lotes";
            saveFileDialog1.Filter = "Excel|*.xlsx";
            saveFileDialog1.Title = "Guardar Archivo en Excel";

            if (saveFileDialog1.ShowDialog() == DialogResult.OK)
            {

                File.WriteAllBytes(saveFileDialog1.FileName, memoryStream.ToArray());
                memoryStream.Close();

            }




        }
    }
}

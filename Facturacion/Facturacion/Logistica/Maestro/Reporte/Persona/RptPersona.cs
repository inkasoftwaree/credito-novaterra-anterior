using DocumentFormat.OpenXml;
using DocumentFormat.OpenXml.Packaging;
using DocumentFormat.OpenXml.Spreadsheet;

using Mozo.Comun.Helper.Global;
using Mozo.Comun.Helper.Util.Excel;
using Mozo.MaestroBusiness.Reporte;
using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Util.Excel.ExcelXml;

namespace Logistica.Maestro.Reporte.Persona
{
    public class RptPersona
    {
        public void GetAll(PersonaModel c)
        {
            PersonaBusiness bPersona = new();

            List<PersonaModel> lst = bPersona.GetAll(c).ToList();

            MemoryStream memoryStream = new MemoryStream();

            SpreadsheetDocument document = SpreadsheetDocument.Create(memoryStream, SpreadsheetDocumentType.Workbook, true);
            WorkbookPart workbookPart = document.AddWorkbookPart();
            workbookPart.Workbook = new Workbook();
            WorksheetPart worksheetPart = workbookPart.AddNewPart<WorksheetPart>();

            worksheetPart.Worksheet = new Worksheet();


            //SheetViews sheetViews = new SheetViews();
            //SheetView sheetView = new SheetView() { TabSelected = true, WorkbookViewId = (UInt32Value)0U };
            //Pane pane = new Pane() { ActivePane = PaneValues.BottomLeft, State = PaneStateValues.Frozen, TopLeftCell = "A4", VerticalSplit = 4D };
            //Selection selection = new Selection() { Pane = PaneValues.BottomLeft };
            //sheetView.Append(pane);
            //sheetView.Append(selection);
            //sheetViews.Append(sheetView);
            //worksheetPart.Worksheet.Append(sheetViews);

            new double[,]  {
                            { 1, 10 },///Tipo,		
                            { 2, 12 },//Documento,	
                            { 3, 15 },//Nombre,	
                            { 4, 15 },//Apellido P,
                            { 5, 15 },//Pellido M,
                            { 6, 11 },//Nacimiento,
                            { 7, 30 },//Direccion,
                            { 8, 12 },//Login,
                            { 9, 12 }//Estado                            
            }.AddCol(worksheetPart);

            Sheets sheets = workbookPart.Workbook.AppendChild(new Sheets());
            Sheet sheet = new Sheet() { Id = workbookPart.GetIdOfPart(worksheetPart), SheetId = 1, Name = "Personas" };
            sheets.Append(sheet);
            worksheetPart.Worksheet.Save();
            SheetData sheetData = worksheetPart.Worksheet.AppendChild(new SheetData());
            WorkbookStylesPart stylePart = workbookPart.AddNewPart<WorkbookStylesPart>();
            stylePart.Stylesheet = VocStyleSheet();
            stylePart.Stylesheet.CellFormats.Count = UInt32Value.FromUInt32((uint)stylePart.Stylesheet.CellFormats.ChildElements.Count);
            stylePart.Stylesheet.Save();
            MergeCells mergeCells = new MergeCells();



            Row row;

            (new string[] { "Reporte de Personas" }, new string[] { "A1:I1" }, new uint[] { eFillColor.None }).Merge(sheetData, mergeCells, eCellStyle.Titulo);



            ////linea separadora
            //new string[,]  {
            //                { " ", "A2:AD2" }
            //               }.Merge(sheetData, mergeCells);


            //new string[,]  {
            //                {  "Cliente", "A3:D3" },
            //                {  "Inmueble", "E3:I3" },
            //                {  "Financiamiento", "J3:P3" },
            //                {  "Cuota", "Q3:V3" },
            //                {  "Prestamo", "W3:AA3" },
            //                {  "Estado", "AB3:AC3" }
            //               }.Merge(sheetData, mergeCells, eCellStyle.SubTituloTabla);

            worksheetPart.Worksheet.InsertAfter(mergeCells, worksheetPart.Worksheet.Elements<SheetData>().First());



            new string[] {
                    "Tipo",
                    "Documento",
                    "Nombre",
                    "Apellido P.",
                    "Apellido M.",
                    "Nacimiento",
                    "Dirección",
                    "Login",
                    "Estado"
                }.AddCells(sheetData, eCellStyle.SubTituloTabla);



            int nuRow = 5;
            foreach (PersonaModel item in lst)
            {
                row = new Row();
                row.Append(
                   item.NoTipoDocumentoSigla.ConstructCell(),
                   item.NuDocumento.ConstructCell(),
                   item.NoPersona.ConstructCell(),
                   item.NoApellidoP.ConstructCell(),
                   item.NoApellidoM.ConstructCell(),
                   item.FeNacimiento.FechaHora().ConstructCell(),
                   (item.NoDireccion.NoNulo() ? item.NoDireccion + " - Distrito de " + item.NoDistrito + ", provincia de " + item.NoProvincia + ", departamento de " + item.NoDepartamento + " - ref: " + item.NoReferencia : "").ConstructCell(),
                   (item.Permiso != null ? item.Permiso.NoUsuario : "").ConstructCell(),
                   item.NoEstReg.ConstructCell()
                );
                sheetData.AppendChild(row);
                nuRow++;
            }

            workbookPart.Workbook.Save();
            document.Dispose();

            SaveFileDialog saveFileDialog1 = new SaveFileDialog();
            saveFileDialog1.FileName = "ReportePersonas";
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

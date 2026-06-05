using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Mozo.Comun.Helper.Global;

namespace Mozo.Logistica.Controls
{
    /// <summary>
    /// Lógica de interacción para MzDataGrid.xaml
    /// </summary>
    public class MzGridEventArgs : EventArgs
    {
        public object? Model { get; set; }
        public DataGridViewImageCell? Button { get; set; }
        public DataGridViewRow? Row { get; set; }
        //public int PageIndex { get; set; }
    }
    public class SettingDvModel<T>
    {
        public List<HeaderModel>? HeaderLst { set; get; }
        public List<T>? Source { get; set; }
        //public bool SelectChecked { get; set; } = false;
        //public object? BtnSearh { get; set; } = null;
        public bool BtnActualizar { get; set; } = true;

        public bool Pagging { get; set; } = false;
        public int? PageCount { get; set; }
        public int? PageSize { get; set; } = 20;
        public int? PageIndex { get; set; }
        public int? RowsCount { get; set; }     
        public System.Drawing.Font? Font { get; set; } = null;
        public List<Button>? ButtonLst { get; set; }
        //public List<ComboBox>? ComboBoxLst { get; set; }
        public Form? Formulario { get; set; }
        public bool ShowRowCount { get; set; } = true;
    }
    public class HeaderModel
    {
        public string? Title { get; set; }
        public string? Name { get; set; }
        //public int? ColIndex { get; set; };
        private int? _col;
        public int? Col
        {
            get
            {
                if (_col == null)
                {
                    return 0;
                }
                else
                {
                    return _col;
                }
            }
            set
            {
                _col = value;
            }
        }
        public bool FlMonoSpace { get; set; } = false;
        public System.Drawing.Color? BackColor { get; set; }
        public DataGridViewContentAlignment? Alignment { get; set; }
        public int TypeControl { get; set; } = MzGridTypeControl.Column;
        public int TypeData { get; set; } = MzGridTypeData.String;
        public object? Tag { get; set; }
        public object? Value { get; set; }
        public string? FormatNumber { get; set; }
    }

    public static class MzGridTypeControl
    {
        public static int Column = 1;
        public static int TextBox = 2;
        public static int Date = 3;
        public static int CheckBox = 4;
        public static int CheckBoxRow = 5;
        public static int Combo = 6;
        public static int DeleteButton = 7;

        public static int EstRegButton = 7;
        public static int UndoButton = 8;
        public static int DownloadButton = 9;
        public static int UploadButton = 10;
        public static int EditButton =11;
        public static int PreviewButton = 12;
        public static int SelectButton = 13;
        public static int DisarmButton = 14;
        public static int SettingButton = 15;


    }

    public static class MzGridTypeData
    {
        public static int String = 1;
        public static int Number = 2;

        //public static class Decimal
        //{
        //    public static string Format = "0.00";
        //}


        public static int Decimal = 3;
        public static int Date = 4;
        public static int Bool = 5;
        public static int Image = 6;
    }
    //public string? Titulo
    //{
    //    set
    //    {
    //        LblTitulo.Text = value;
    //    }
    //}
}

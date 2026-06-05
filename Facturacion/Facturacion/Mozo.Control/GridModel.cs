namespace Mozo.Control
{
    public partial class GridModel
    {
        //public Dictionary<string, object>? SourceList;
        public class GridEventArgs : EventArgs
        {
            public object? Model { get; set; }
            public object? ModelParent { get; set; }
            public DataGridViewImageCell? Button { get; set; }
            public DataGridViewRow? Row { get; set; }
            public DataGridViewCell? Cell { get; set; }
            public string? ColName { get; set; }
        }
        public class SettingDvModel
        {
            public object? MaterList;
            public string[]? DetailList;

            public List<HeaderModel>? HeaderLst { set; get; }
            //public List<T>? Source { get; set; }
            public bool BtnActualizar { get; set; } = true;

            public bool Pagging { get; set; } = false;
            public int? PageCount { get; set; }
            public int? PageSize { get; set; } = 20;
            public int? PageIndex { get; set; }
            public int? RowsCount { get; set; }

            public System.Drawing.Font? Font { get; set; } = null;
            public List<Button>? ButtonLst { get; set; } = new();
            public List<ComboBox>? ComboBoxLst { get; set; }
            public Form? Formulario { get; set; }
            public bool ShowFooter { get; set; } = true;
            public bool ShowSearch { get; set; } = false;
            public bool ShowHead { get; set; } = true;
        }
        public class HeaderModel
        {
            public string? Title { get; set; }
            public string? Name { get; set; }
            private double? _col;
            public double? Col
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
            public int TypeControl { get; set; } = eGrid.TypeControl.Column;
            public int TypeData { get; set; } = eGrid.TypeData.String;
            public object? Tag { get; set; }
            public object? Value { get; set; }
            public string? ToolTip { get; set; }
            public string? FormatNumber { get; set; }

            public EventHandler? Event_Click;
            public EventHandler<GridEventArgs>? Event_SelectionChange;
            public EventHandler<GridEventArgs>? Event_Paint;
            public ComboBoxSettingModel? settingComboBox { get; set; }



            public Func<ComboBoxSettingModel>? GetCombo;
            public class ComboBoxSettingModel
            {

                public string? ValueMember;
                public string? DisplayMember;
                public object? DataSource;
            }

            public int FlButtonOrCheckBox
            {
                get
                {
                    if (TypeControl == eGrid.TypeControl.CheckBoxAndHeader ||
                        TypeControl == eGrid.TypeControl.CheckBox ||
                        TypeControl == eGrid.TypeControl.EstRegButton ||
                        TypeControl == eGrid.TypeControl.DeleteButton ||
                        TypeControl == eGrid.TypeControl.NewButton ||
                        TypeControl == eGrid.TypeControl.EditButton ||
                        TypeControl == eGrid.TypeControl.SelectButton ||
                        TypeControl == eGrid.TypeControl.PreviewButton ||
                        TypeControl == eGrid.TypeControl.DownloadButton ||
                        TypeControl == eGrid.TypeControl.UndoButton ||
                        TypeControl == eGrid.TypeControl.UploadButton ||
                        TypeControl == eGrid.TypeControl.DisarmButton ||
                        TypeControl == eGrid.TypeControl.SettingButton ||
                        TypeControl == eGrid.TypeControl.ReplaceButton)
                    {
                        return 1;
                    }
                    else
                    {
                        return 0;
                    }
                }
            }




        }

        /******************************************/
        public class MasterDetailSettingModel
        {
            public GridSettingModel SettingMaster { get; set; } = new();
            public List<GridSettingModel> SettingDetailList { set; get; } = new();
        }

        public class GridSettingModel
        {
            public string? Title { get; set; }
            public string? NameSource { get; set; }
            public int FlDetails { get; set; } = 0;

            public int? PageCount { get; set; }
            public int? PageSize { get; set; } = 20;
            public int? PageIndex { get; set; }
            public int? RowsCount { get; set; }


            public Font? Font { get; set; } = null;
            public List<Button> ButtonLst { get; set; } = new();
            public List<ComboBox>? ComboBoxLst { get; set; } = new();
            //public Form? Formulario { get; set; }


            public bool ShowPagging { get; set; } = false;
            public bool ShowRefresh { get; set; } = false;
            public bool ShowFooter { get; set; } = true;
            public bool ShowSearch { get; set; } = false;
            public bool ShowHead { get; set; } = true;

            public List<HeaderModel>? HeaderLst { set; get; }

            public GridEventModel Event { get; set; } = new();
        }

        public class GridEventModel
        {
            public EventHandler<GridEventArgs>? Row_Paint;
            public EventHandler<GridEventArgs>? Tooltip_Paint;
            public EventHandler? Checked_Changed;


            //public event EventHandler? Actualiza_Click;



        }
        //Dgv.CellClick -= Dgv_CellClick;
        //    Dgv.CellClick += Dgv_CellClick;

        //    Dgv.CellValueChanged -= Dgv_CellValueChanged;
        //    Dgv.CellValueChanged += Dgv_CellValueChanged;

        //    Dgv.EditingControlShowing -= Dgv_EditingControlShowing;
        //    Dgv.EditingControlShowing += Dgv_EditingControlShowing;

        //    Dgv.CellToolTipTextNeeded -= Dgv_CellToolTipTextNeeded;
        //    Dgv.CellToolTipTextNeeded += Dgv_CellToolTipTextNeeded;

        //    Dgv.DataBindingComplete -= Dgv_DataBindingComplete;
        //    Dgv.DataBindingComplete += Dgv_DataBindingComplete;

        //    Dgv.Paint -= Dgv_Paint;
        //    Dgv.Paint += Dgv_Paint;










    }
}

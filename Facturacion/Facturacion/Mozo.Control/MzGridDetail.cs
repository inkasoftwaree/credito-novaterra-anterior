using static Mozo.Control.GridModel;

namespace Mozo.Control
{
    public partial class MzGridDetail : TabControl
    {
        public int W { get; set; }
        //private GridEvent Evento;
        //public void SetWidth(int width)
        //{
        //    W = width;
        //}

        public Dictionary<string, DataGridView> childGrid = new();
        public Dictionary<string, GridSettingModel> GridSetting = new();
        public Dictionary<string, object?> GridData = new();
        //public object? GridData;
        //public GridSettingModel? GridSetting;
        public MzGridDetail()
        {
            InitializeComponent();
        }

        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }

        //public void Settin(GridSettingModel? gridSetting)
        //{
        //    GridSetting = gridSetting;
        //    TabPage tPage = new TabPage() { Text = pageCaption };
        //    this.TabPages.Add(tPage);
        //    DataGridView newGrid = new DataGridView() { Dock = DockStyle.Fill, DataSource = Setting.DetailList[nameList] };
        //    tPage.Controls.Add(newGrid);
        //    GridUtil.applyGridTheme(newGrid);

        //    //setGridRowHeader(newGrid);

        //    newGrid.RowPostPaint += GridUtil.rowPostPaint_HeaderCount;
        //    childGrid.Add(newGrid);
        //}

        public void Add(GridSettingModel gridSetting)
        {
            //this.Width =  1000;
            GridSetting.Add(gridSetting.NameSource, gridSetting);

            TabPage tPage = new TabPage() { Text = gridSetting.Title };//,
            this.TabPages.Add(tPage);


            //object lst = GetPropValue(GridData, nameLst);
            //int dd = this.Width;
            DataGridView newGrid = new DataGridView() { Name = gridSetting.NameSource };

            //{
            //    //Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right,
            //    //AutoSize = true,
            //    //Dock = DockStyle.Fill,
            //    //Width = this.Width - this.TopLeftHeaderCell.Size.Width- this.RowTemplate.Height,
            //     DataSource = null
            //};
            newGrid.Width = W;// - newGrid.TopLeftHeaderCell.Size.Width;// - newGrid.RowTemplate.Height;
            newGrid.Height = this.Height - 30;
            tPage.Controls.Add(newGrid);

            newGrid.RowPostPaint += GridUtil.rowPostPaint_HeaderCount;

            GridEvent Evento = new(newGrid, gridSetting.Event);








            //Dgv.CellClick -= Dgv_CellClick;
            //Dgv.CellClick += Dgv_CellClick;

            //Dgv.CellValueChanged -= Dgv_CellValueChanged;
            //Dgv.CellValueChanged += Dgv_CellValueChanged;

            //Dgv.EditingControlShowing -= Dgv_EditingControlShowing;
            //Dgv.EditingControlShowing += Dgv_EditingControlShowing;

            //Dgv.CellToolTipTextNeeded -= Dgv_CellToolTipTextNeeded;
            //Dgv.CellToolTipTextNeeded += Dgv_CellToolTipTextNeeded;

            //Dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            //Dgv.DataBindingComplete += Dgv_DataBindingComplete;

            //Dgv.Paint -= Dgv_Paint;
            //Dgv.Paint += Dgv_Paint;

            //this.CellClick -= Evento.Dgv_CellClick;
            newGrid.AddDynamicEventHandler("CellClick", "Dgv_CellClick", Evento);

            //this.CellValueChanged += Evento.Dgv_CellValueChanged;
            newGrid.AddDynamicEventHandler("CellValueChanged", "Dgv_CellValueChanged", Evento);

            //this.EditingControlShowing += Evento.Dgv_EditingControlShowing;
            newGrid.AddDynamicEventHandler("EditingControlShowing", "Dgv_EditingControlShowing", Evento);

            //this.CellToolTipTextNeeded += Evento.Dgv_CellToolTipTextNeeded;
            newGrid.AddDynamicEventHandler("CellToolTipTextNeeded", "Dgv_CellToolTipTextNeeded", Evento);

            //this.DataBindingComplete += Evento.Dgv_DataBindingComplete;
            newGrid.AddDynamicEventHandler("DataBindingComplete", "Dgv_DataBindingComplete", Evento);

            //this.Paint += Evento.Dgv_Paint;
            newGrid.AddDynamicEventHandler("Paint", "Dgv_Paint", Evento);



            childGrid.Add(gridSetting.NameSource, newGrid);

            GridUtil.ApplyGridTheme(newGrid, gridSetting);
            this.Refresh();

        }

        //public void ResizeControl()
        //{
        //    if (this.Parent == null) return;
        //    //int w = this.Parent.Width;

        //    foreach (TabPage tab in this.TabPages)
        //    {
        //        foreach (var ctrl in tab.Controls)
        //        {
        //            if (ctrl.GetType().Name == "DataGridView")
        //            {
        //                DataGridView dv = (DataGridView)ctrl;

        //                //newGrid.Width = this.Width - newGrid.TopLeftHeaderCell.Size.Width - newGrid.RowTemplate.Height;

        //                //dv.Size = new Size(this.Width, dv.Size.Height);

        //                GridUtil.ResizeColumnGrid(dv, GridSetting);
        //            }

        //        }

        //        //GridUtil.ResizeColumnGrid(MasterGrid, SettingMaster);
        //    }


        //}


    }
}

using static Mozo.Control.GridModel;
using Mozo.Comun.Helper.Global;
namespace Mozo.Control.Search
{
    public partial class FrmSearch : Form
    {
        public event EventHandler? Search_KeyPress;
        public FrmSearch()
        {
            InitializeComponent();
        }

        private void FrmSearch_Load(object sender, EventArgs e)
        {

        }

        public DataGridView Bind<T>(SettingDvModel<T> setting)
        {
            int heightRow = Dgv.RowTemplate.Height;
            Dgv.DefaultCellStyle.Font = setting.Font ?? new System.Drawing.Font("Verdana", 11);
            Dgv.RowHeadersVisible = false;
            List<HeaderModel>? headerLst = setting.HeaderLst;

            GridControl.CreateButton(setting.ButtonLst, PnHeader, this.DeviceDpi);

            setting.RowsCount = setting.Source.Count;
            Dgv.DataSource = null;

            if (setting.Source.Count > 0)
            {
                Dgv.DataSource = setting.Source;
            }

            if (setting.ShowFooter)
            {
                LblRowCount.Text = setting.RowsCount.Text() + " registro(s).";
            }
            else
            {
                PnFooter.Visible = false;
                Dgv.Height = Dgv.Height + 30;
                Dgv.ColumnHeadersVisible = false;
            }

            if (setting.ShowSearch)
            {
                TextBox Search = new();
                Search.Font = new System.Drawing.Font("Verdana", 11);
                Search.Size = new Size() { Height = 26, Width = 150 };
                Search.PlaceholderText = "Buscar";
                Search.Location = new Point(5, 26);
                Search.Name = "Search";
                Search.KeyPress += Serch_KeyPress;
                PnHeader.Controls.Add(Search);
            }

            if (setting.ShowHead == false)
            {
                PnHeader.Visible = false;
                Dgv.Top = 0;
                Dgv.Height = Dgv.Height + PnHeader.Height;
            }

            Dgv.Columns.Clear();

            Dgv.AutoGenerateColumns = false;



            int indexHeader = headerLst.Count() - 1;

            int widthButtonAndCheckBoxAll = heightRow + headerLst.FindAll(x =>
                                                x.TypeControl == eGrid.TypeControl.CheckBoxAndHeader ||
                                                x.TypeControl == eGrid.TypeControl.CheckBox ||
                                                x.TypeControl == eGrid.TypeControl.EstRegButton ||
                                                x.TypeControl == eGrid.TypeControl.DeleteButton ||
                                                x.TypeControl == eGrid.TypeControl.EditButton ||
                                                x.TypeControl == eGrid.TypeControl.SelectButton ||
                                                x.TypeControl == eGrid.TypeControl.PreviewButton ||
                                                x.TypeControl == eGrid.TypeControl.DownloadButton ||
                                                x.TypeControl == eGrid.TypeControl.UndoButton ||
                                                x.TypeControl == eGrid.TypeControl.UploadButton ||
                                                x.TypeControl == eGrid.TypeControl.DisarmButton ||
                                                x.TypeControl == eGrid.TypeControl.SettingButton).Count() * heightRow;
            int widthDgv = Dgv.Width - widthButtonAndCheckBoxAll;
            double? nCol = headerLst.Sum(x => x.Col ?? 0);
            double pqWidth = widthDgv / (nCol ?? 0);



            for (int i = 0; i < indexHeader + 1; i++)
            {
                HeaderModel header = headerLst[i];
                DataGridViewColumn? col = GridUtil.GetColumn(header, setting.Font, heightRow, pqWidth);

                col.HeaderText = header.Title;
                col.Name = header.Name;
                col.Visible = true;
                col.Tag = header;

                Dgv.Columns.Add(col);
            }


            Dgv.CellClick -= Dgv_CellClick;
            Dgv.CellClick += Dgv_CellClick;

            Dgv.CellValueChanged -= Dgv_CellValueChanged;
            Dgv.CellValueChanged += Dgv_CellValueChanged;

            //Dgv.CurrentCellDirtyStateChanged -= Dgv_CurrentCellDirtyStateChanged;
            //Dgv.CurrentCellDirtyStateChanged += Dgv_CurrentCellDirtyStateChanged;
            Dgv.EditingControlShowing -= Dgv_EditingControlShowing;
            Dgv.EditingControlShowing += Dgv_EditingControlShowing;

            //dataGridView1.CurrentCellDirtyStateChanged += new EventHandler(Dgv_CurrentCellDirtyStateChanged);


            Dgv.CellToolTipTextNeeded -= Dgv_CellToolTipTextNeeded;
            Dgv.CellToolTipTextNeeded += Dgv_CellToolTipTextNeeded;

            Dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            Dgv.DataBindingComplete += Dgv_DataBindingComplete;

            // Dgv_Paint2();
            Dgv.Paint -= Dgv_Paint;
            Dgv.Paint += Dgv_Paint;

          

            return Dgv;
        }
        private void Serch_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                TextBox? Search = (TextBox?)sender;
                if (Search_KeyPress != null) Search_KeyPress(Search.Text, e);
            }
        }
    }
}

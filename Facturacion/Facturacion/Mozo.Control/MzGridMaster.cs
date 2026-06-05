using static Mozo.Control.GridModel;
namespace Mozo.Control
{
    public partial class MzGridMaster : DataGridView
    {
        #region Variables
        private object? GridData { get; set; }

        private List<int> rowCurrent = new();
        private int rowDefaultHeight = 22;
        private int rowExpandedHeight = 200;
        private int rowDefaultDivider = 0;
        private static int rowExpandedDivider = 200 - 22;
        private static int rowDividerMargin = 5;
        private bool collapseRow;
        public MzGridDetail ChildView = new() { Height = rowExpandedDivider - rowDividerMargin * 2, Visible = false };
        private GridEvent Evento;
        private GridSettingModel? SettingMaster { get; set; }
        public static class rowHeaderIcons
        {
            public static int expand { get; set; } = 0;
            public static int collapse { get; set; } = 1;
        }
        #endregion
        public MzGridMaster()
        {
            InitializeComponent();
            this.RowHeaderMouseClick += MasterControl_RowHeaderMouseClick;
            this.RowPostPaint += MasterControl_RowPostPaint;
            this.Scroll += MasterControl_Scroll;
            this.SelectionChanged += MasterControl_SelectionChanged;
        }

        public void Setting(GridSettingModel? gridSetting)
        {
            SettingMaster = gridSetting;

            GridUtil.ApplyGridTheme(this, gridSetting);
            GridUtil.setGridRowHeader(this);
            this.Controls.Add(ChildView);

            Evento = new(this, gridSetting.Event);

            //this.CellClick -= Evento.Dgv_CellClick;
            this.AddDynamicEventHandler("CellClick", "Dgv_CellClick", Evento);

            //this.CellValueChanged += Evento.Dgv_CellValueChanged;
            this.AddDynamicEventHandler("CellValueChanged", "Dgv_CellValueChanged", Evento);

            //this.EditingControlShowing += Evento.Dgv_EditingControlShowing;
            this.AddDynamicEventHandler("EditingControlShowing", "Dgv_EditingControlShowing", Evento);

            //this.CellToolTipTextNeeded += Evento.Dgv_CellToolTipTextNeeded;
            this.AddDynamicEventHandler("CellToolTipTextNeeded", "Dgv_CellToolTipTextNeeded", Evento);

            //this.DataBindingComplete += Evento.Dgv_DataBindingComplete;
            this.AddDynamicEventHandler("DataBindingComplete", "Dgv_DataBindingComplete", Evento);

            //this.Paint += Evento.Dgv_Paint;
            this.AddDynamicEventHandler("Paint", "Dgv_Paint", Evento);

            //      public event EventHandler<GridEventArgs>? Row_Paint;
            //public event EventHandler<GridEventArgs>? Tooltip_Paint;
            //public event EventHandler Checked_Changed;


        }
        public void Bind(object? gridData)
        {
            GridData = gridData;
            //ChildView.GridData = GridData;
            this.DataSource = GridData;

            //_foreignKey = foreignKey;
            //if (_cDataset.Tables(tableName).Columns(foreignKey).GetType.ToString == typeof(int).ToString() | _cDataset.Tables(tableName).Columns(foreignKey).GetType.ToString == typeof(double).ToString() | _cDataset.Tables(tableName).Columns(foreignKey).GetType.ToString == typeof(decimal).ToString())
            //    _filterFormat = foreignKey + "={0}";
            //else
            //    _filterFormat = foreignKey + "='{0}'";
        }


        protected override void OnPaint(PaintEventArgs pe)
        {
            base.OnPaint(pe);
        }




        //private void InitializeComponent()
        //{
        //    this.components = new System.ComponentModel.Container();
        //    System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MasterControl));
        //    this.RowHeaderIconList = new System.Windows.Forms.ImageList(this.components);
        //    (System.ComponentModel.ISupportInitialize)this.BeginInit();
        //    this.SuspendLayout();
        //    // 
        //    // RowHeaderIconList
        //    // 
        //    this.RowHeaderIconList.ImageStream = (System.Windows.Forms.ImageListStreamer)resources.GetObject("RowHeaderIconList.ImageStream");
        //    this.RowHeaderIconList.TransparentColor = System.Drawing.Color.Transparent;
        //    this.RowHeaderIconList.Images.SetKeyName(0, "expand.png");
        //    this.RowHeaderIconList.Images.SetKeyName(1, "collapse.png");
        //    // 
        //    // MasterControl
        //    // 
        //    (System.ComponentModel.ISupportInitialize)this.EndInit();
        //    this.ResumeLayout(false);
        //}

        private void MasterControl_RowHeaderMouseClick(object? sender, DataGridViewCellMouseEventArgs e)
        {
            if (SettingMaster.FlDetails == 0) return;
            object model = this.Rows[e.RowIndex].DataBoundItem;
            int? flFooter = flFooter = (int?)model.GetType().GetProperties().FirstOrDefault(pi => pi.Name == "FlFooter")?.GetValue(model, null);
            if (flFooter == 1) return;

            Rectangle rect = new Rectangle((rowDefaultHeight - 16) / 2, (rowDefaultHeight - 16) / 2, 16, 16);

            if (rect.Contains(e.Location))
            {
                if (rowCurrent.Contains(e.RowIndex))
                {
                    rowCurrent.Clear();
                    this.Rows[e.RowIndex].Height = rowDefaultHeight;
                    this.Rows[e.RowIndex].DividerHeight = rowDefaultDivider;
                }
                else
                {
                    if (rowCurrent.Count != 0)
                    {
                        var eRow = rowCurrent[0];
                        rowCurrent.Clear();
                        this.Rows[eRow].Height = rowDefaultHeight;
                        this.Rows[eRow].DividerHeight = rowDefaultDivider;
                        this.ClearSelection();
                        collapseRow = true;
                        this.Rows[eRow].Selected = true;
                    }
                    rowCurrent.Add(e.RowIndex);
                    this.Rows[e.RowIndex].Height = rowExpandedHeight;
                    this.Rows[e.RowIndex].DividerHeight = rowExpandedDivider;
                }
                this.ClearSelection();
                collapseRow = true;
                this.Rows[e.RowIndex].Selected = true;
            }
            else
                collapseRow = false;
        }

        private void MasterControl_RowPostPaint(object? sender, DataGridViewRowPostPaintEventArgs e)
        {
            // set childview control
            DataGridView grid = (DataGridView)sender;

            object model = grid.Rows[e.RowIndex].DataBoundItem;
            int? flFooter = flFooter = (int?)model.GetType().GetProperties().FirstOrDefault(pi => pi.Name == "FlFooter")?.GetValue(model, null);
            if (flFooter == 1)
            {
                return;
            }


            //if (grid.Rows.Count==0) { return; }
            var rect = new Rectangle(e.RowBounds.X + ((rowDefaultHeight - 16) / 2), e.RowBounds.Y + ((rowDefaultHeight - 16) / 2), 16, 16);
            if (collapseRow)
            {
                if (rowCurrent.Contains(e.RowIndex))
                {
                    grid.Rows[e.RowIndex].DividerHeight = grid.Rows[e.RowIndex].Height - rowDefaultHeight;
                    e.Graphics.DrawImage(RowHeaderIconList.Images[rowHeaderIcons.collapse], rect);
                    ChildView.Location = new Point(e.RowBounds.Left + grid.RowHeadersWidth, e.RowBounds.Top + rowDefaultHeight + 5);
                    ChildView.Width = e.RowBounds.Right - grid.RowHeadersWidth;
                    ChildView.Height = grid.Rows[e.RowIndex].DividerHeight - 10;
                    ChildView.Visible = true;

                    MzGridDetail tabControl = (MzGridDetail)ChildView;

                    foreach (TabPage tab in tabControl.TabPages)
                    {
                        foreach (var ctrl in tab.Controls)
                        {
                            if (ctrl.GetType().Name == "DataGridView")
                            {
                                DataGridView dv = (DataGridView)ctrl;

                                //newGrid.Width = this.Width - newGrid.TopLeftHeaderCell.Size.Width - newGrid.RowTemplate.Height;

                                //dv.Size = new Size(this.Width, dv.Size.Height);

                                GridUtil.ResizeColumnGrid(dv, tabControl.GridSetting[dv.Name]);
                            }

                        }
                    }



                }
                else
                {
                    ChildView.Visible = false;
                    e.Graphics.DrawImage(RowHeaderIconList.Images[rowHeaderIcons.expand], rect);
                }
                collapseRow = false;
            }
            else if (rowCurrent.Contains(e.RowIndex))
            {
                grid.Rows[e.RowIndex].DividerHeight = grid.Rows[e.RowIndex].Height - rowDefaultHeight;
                e.Graphics.DrawImage(RowHeaderIconList.Images[rowHeaderIcons.collapse], rect);
                ChildView.Location = new Point(e.RowBounds.Left + grid.RowHeadersWidth, e.RowBounds.Top + rowDefaultHeight + 5);
                ChildView.Width = e.RowBounds.Right - grid.RowHeadersWidth;
                ChildView.Height = grid.Rows[e.RowIndex].DividerHeight - 10;
                ChildView.Visible = true;
            }
            else

            if (SettingMaster.FlDetails == 1)
            {
                e.Graphics.DrawImage(RowHeaderIconList.Images[rowHeaderIcons.expand], rect);
            }

            GridUtil.rowPostPaint_HeaderCount(sender, e);
        }
        private void MasterControl_Scroll(object? sender, ScrollEventArgs e)
        {
            if (rowCurrent.Count != 0)
            {
                collapseRow = true;
                this.ClearSelection();
                this.Rows[rowCurrent[0]].Selected = true;
            }
        }
        private void MasterControl_SelectionChanged(object? sender, EventArgs e)
        {
            if (this.RowCount != 0)
            {
                if (rowCurrent.Contains(this.CurrentRow.Index))
                {
                    foreach (KeyValuePair<string, DataGridView> cGrid in ChildView.childGrid)
                    {
                        object model = this.CurrentRow.DataBoundItem;
                        object lst = GetPropValue(model, cGrid.Key);
                        cGrid.Value.DataSource = lst;
                    }
                }
            }
            else
            {

            }
        }
        public static object GetPropValue(object src, string propName)
        {
            return src.GetType().GetProperty(propName).GetValue(src, null);
        }

        //private void MzGridMaster_Resize(object sender, EventArgs e)
        //{
        //    //ChildView.Width = this.Width;
        //}
        //     Private Sub MasterControl_SelectionChanged(sender As Object, e As EventArgs) Handles MyBase.SelectionChanged

        //    If Not Me.RowCount = 0 Then
        //        If rowCurrent.Contains(Me.CurrentRow.Index) Then

        //            For Each cGrid As DataGridView In childView.childGrid
        //                CType(cGrid.DataSource, DataView).RowFilter = String.Format(_filterFormat, Me(_foreignKey, Me.CurrentRow.Index).Value)

        //            Next
        //        End If
        //    End If
        //End Sub

    }
}


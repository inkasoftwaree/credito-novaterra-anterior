using System.Reflection;

using Mozo.Comun.Helper.Global;

using static Mozo.Control.GridModel;

namespace Mozo.Control
{
    public partial class MzGrid : UserControl
    {

        public TextBox Search;
        public string? Titulo
        {
            set
            {
                LblTitulo.Text = value;
            }
        }

        public string? SearchText
        {
            get
            {
                if (Search != null)
                {
                    return Search.Text;
                }
                else
                {
                    return null;
                }
            }
        }



        public event EventHandler? Checked_Changed;
        public event EventHandler? Actualiza_Click;

        public event EventHandler<GridEventArgs>? Tooltip_Paint;

        public event EventHandler<GridEventArgs>? Row_Paint;


        protected virtual void OnTooltip_Paint(GridEventArgs e)
        {
            Tooltip_Paint?.Invoke(this, e);
        }

        protected virtual void OnRow_Paint(GridEventArgs e)
        {
            Row_Paint?.Invoke(this, e);
        }
        public MzGrid()
        {
            InitializeComponent();
        }

        private SettingDvModel Setting = null;

        public void Config(SettingDvModel setting)
        {
            Setting = setting;

            Dgv.EnableHeadersVisualStyles = false;
            int widtButton = Dgv.RowTemplate.Height;
            Dgv.DefaultCellStyle.Font = setting.Font ?? new System.Drawing.Font("Verdana", 11);
            Dgv.RowHeadersVisible = false;

            //GridUtil.applyGridTheme(Dgv);

            List<HeaderModel>? headerLst = setting.HeaderLst;

            GridControl.AddForm(setting.Formulario, PnHeader);
            GridControl.CreateButton(setting.ButtonLst, PnHeader, this.DeviceDpi);

            if (setting.ShowSearch)
            {
                Search = new();
                Search.Font = new System.Drawing.Font("Verdana", 11);
                Search.Size = new Size() { Height = 26, Width = 150 };
                Search.PlaceholderText = "Buscar";
                Search.Location = new Point(5, 26);
                Search.Name = "Search";
                Search.TabIndex = 0;
                Search.KeyPress += OnSearch_KeyPress;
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
            int widthAllButtonAndCheckBox = widtButton + (headerLst.Sum(x => x.FlButtonOrCheckBox) * widtButton);
            int widthDgv = Dgv.Width - widthAllButtonAndCheckBox;
            double? nCol = headerLst.Sum(x => x.Col ?? 0);
            double pqWidth = widthDgv / (nCol ?? 0);



            for (int i = 0; i < indexHeader + 1; i++)
            {
                HeaderModel header = headerLst[i];
                int widthColumn = header.FlButtonOrCheckBox == 0 ? (int)(pqWidth * (header.Col ?? 0)) : widtButton;
                DataGridViewColumn? col = GridUtil.GetColumn(header, setting.Font);

                col.HeaderText = header.Title;
                col.Name = header.Name;
                col.Visible = true;
                col.Tag = header;
                col.Width = widthColumn;

                Dgv.Columns.Add(col);

                if (header.TypeControl == eGrid.TypeControl.CheckBoxAndHeader)
                {
                    CheckBox? headerCheckBox = new();
                    Point headerLoation = Dgv.GetCellDisplayRectangle(Dgv.Columns[header.Name].Index, -1, true).Location;
                    headerCheckBox.Location = new Point(headerLoation.X + 13, headerLoation.Y + 5);
                    headerCheckBox.Size = new Size(15, 15);
                    headerCheckBox.BackColor = System.Drawing.Color.White;
                    headerCheckBox.CheckedChanged -= headerChk_Click;
                    headerCheckBox.CheckedChanged += headerChk_Click;
                    headerCheckBox.Tag = header;
                    Dgv.Controls.Add(headerCheckBox);
                }
            }


            Dgv.CellClick -= Dgv_CellClick;
            Dgv.CellClick += Dgv_CellClick;

            Dgv.CellValueChanged -= Dgv_CellValueChanged;
            Dgv.CellValueChanged += Dgv_CellValueChanged;

            Dgv.EditingControlShowing -= Dgv_EditingControlShowing;
            Dgv.EditingControlShowing += Dgv_EditingControlShowing;

            Dgv.CellToolTipTextNeeded -= Dgv_CellToolTipTextNeeded;
            Dgv.CellToolTipTextNeeded += Dgv_CellToolTipTextNeeded;

            Dgv.DataBindingComplete -= Dgv_DataBindingComplete;
            Dgv.DataBindingComplete += Dgv_DataBindingComplete;

            Dgv.Paint -= Dgv_Paint;
            Dgv.Paint += Dgv_Paint;

            if (setting.BtnActualizar)
            {
                BtnActualiza.Click -= BtnActualiza_Click;
                BtnActualiza.Click += BtnActualiza_Click;
            }
            else
            {
                BtnActualiza.Visible = false;
            }


            if (setting.Pagging)
            {
                BtnFirst.Visible = true;
                BtnPrevius.Visible = true;
                BtnNext.Visible = true;
                BtnLast.Visible = true;
                LblPage.Visible = true;
            }

            if (!Setting.ShowFooter)
            {
                PnFooter.Visible = false;
                Dgv.Height = Dgv.Height + 30;
                Dgv.ColumnHeadersVisible = false;
            }

        }

        public DataGridView Bind<T>(IEnumerable<T> lst)
        {


            Setting.RowsCount = lst.Count();

            Dgv.DataSource = null;

            if (lst.Count() > 0)
            {
                if (Setting.Pagging)
                {
                    if (Setting.RowsCount.Equals(0))
                    {
                    }
                    else
                    {
                        T? Item = lst.First();
                        Type? type = Item.GetType();
                        PropertyInfo? pRowsCount = type.GetProperty("RowsCount");

                        if (pRowsCount != null)
                        {
                            object? Value = pRowsCount.GetValue(Item, null);
                            if (Value != null)
                            {
                                Setting.RowsCount = (int)Value;
                                Setting.PageCount = (int)Math.Ceiling((decimal)(Setting.RowsCount ?? 0) / (Setting.PageSize ?? 0));
                            }
                        }
                        PropertyInfo? pPageIndex = type.GetProperty("PageIndex");
                        if (pPageIndex != null)
                        {
                            object? Value = pPageIndex.GetValue(Item, null);
                            if (Value != null)
                            {
                                Setting.PageIndex = (int)Value;
                                //setting.PageCount = (int)Math.Ceiling((decimal)(setting.RowsCount ?? 0) / (setting.PageSize ?? 0));
                            }
                        }
                        LblPage.Text = "página " + (Setting.PageIndex + 1) + " de " + Setting.PageCount;


                        BtnFirst.Enabled = Setting.PageIndex - 1 < 0 ? false : true;
                        BtnPrevius.Enabled = Setting.PageIndex - 1 < 0 ? false : true;

                        BtnNext.Enabled = Setting.PageIndex == (Setting.PageCount - 1) ? false : true;
                        BtnLast.Enabled = Setting.PageIndex == (Setting.PageCount - 1) ? false : true;

                        BtnFirst.Tag = 0;
                        BtnPrevius.Tag = Setting.PageIndex - 1;
                        BtnNext.Tag = Setting.PageIndex + 1;
                        BtnLast.Tag = Setting.PageCount - 1;

                    }
                }

                Dgv.DataSource = lst;
            }



            if (Setting.ShowFooter)
            {
                LblRowCount.Text = Setting.RowsCount.Text() + " registro(s).";
            }


            return Dgv;
        }


        public event EventHandler? Search_KeyPress;
        public void OnSearch_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                TextBox? Search = (TextBox?)sender;
                if (Search_KeyPress != null) Search_KeyPress(Search.Text, e);
            }
        }
        private void BtnActualiza_Click(object? sender, EventArgs e)
        {
            if (Actualiza_Click != null)
            {
                Actualiza_Click(sender, e);
            }
        }

        bool bindingCompleted = false;
        private void Dgv_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            bindingCompleted = true;

        }
        private static System.Drawing.Image EmptyImage()
        {
            try
            {
                Bitmap EmptyPic = new Bitmap(1, 1);
                EmptyPic.SetPixel(0, 0, System.Drawing.Color.Transparent);
                return EmptyPic;
            }
            catch (Exception ex)
            {
                return null;
            }
        }
        private void Dgv_Paint2()
        {
            DataGridViewRowCollection rows = Dgv.Rows;
            int qtRow = rows.Count;

            DataGridViewRow? row = null;
            object? model = null;
            for (int i = 0; i < qtRow; i++)
            {
                row = rows[i];
                model = row.DataBoundItem;
                if (model == null) break;

                if (Row_Paint != null)
                {
                    GridEventArgs row_Paint = new();
                    row_Paint.Row = row;
                    row_Paint.Model = model;
                    OnRow_Paint(row_Paint);
                }
                DataGridViewColumnCollection columns = Dgv.Columns;
                int qtColumn = columns.Count;

                DataGridViewColumn? col = null;
                HeaderModel? header = null;
                int? flFooter = null;
                int? coEstReg = null;
                // MzGridEventArgs? data = null;
                DataGridViewImageCell? BtnImage = null;
                for (int j = 0; j < qtColumn; j++)
                {
                    col = columns[j];
                    header = (HeaderModel?)col.Tag;

                    flFooter = (int?)model.GetType().GetProperties().FirstOrDefault(pi => pi.Name == "FlFooter")?.GetValue(model, null);
                    coEstReg = (int?)model.GetType().GetProperties().FirstOrDefault(pi => pi.Name == "CoEstReg")?.GetValue(model, null);

                    if (header.TypeControl == eGrid.TypeControl.ColumnTooltip)
                    {
                        OnTooltip_Paint(new()
                        {
                            Cell = (TextAndImageCell)row.Cells[header.Name],
                            ColName = col.Name,
                            Model = model
                        });
                    }
                    else if (header.TypeControl == eGrid.TypeControl.EstRegButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (flFooter == 1) BtnImage.Value = EmptyImage();
                        if (coEstReg != null)
                        {
                            if (coEstReg == 0)
                            {
                                BtnImage.Value = Properties.Resources.Inactivo;
                            }
                            if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                        }
                        else
                        {
                            BtnImage.Value = EmptyImage();
                        }
                    }
                    else if (header.TypeControl == eGrid.TypeControl.EditButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (flFooter == 1)
                        {
                            BtnImage.Value = EmptyImage();
                        }
                        else
                        {
                            if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                        }
                    }
                    else if (header.TypeControl == eGrid.TypeControl.DeleteButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (flFooter == 1)
                        {
                            BtnImage.Value = EmptyImage();
                        }
                        else
                        {
                            if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                        }
                    }
                    else if (header.TypeControl == eGrid.TypeControl.SelectButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (flFooter == 1)
                        {
                            BtnImage.Value = EmptyImage();
                        }
                        else
                        {
                            if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                        }
                    }
                    else if (header.TypeControl == eGrid.TypeControl.DownloadButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (flFooter == 1)
                        {
                            BtnImage.Value = EmptyImage();
                        }
                        else
                        {
                            if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                        }
                    }
                    else if (header.TypeControl == eGrid.TypeControl.UndoButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (flFooter == 1)
                        {
                            BtnImage.Value = EmptyImage();
                        }
                        else
                        {
                            if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                        }
                    }
                    else if (header.TypeControl == eGrid.TypeControl.DisarmButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (flFooter == 1)
                        {
                            BtnImage.Value = EmptyImage();
                        }
                        else
                        {
                            if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                        }
                    }
                    else if (header.TypeControl == eGrid.TypeControl.SettingButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (flFooter == 1)
                        {
                            BtnImage.Value = EmptyImage();
                        }
                        else
                        {
                            if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                        }
                    }
                    else if (header.TypeControl == eGrid.TypeControl.CheckBox || header.TypeControl == eGrid.TypeControl.CheckBoxAndHeader)
                    {
                        if (model == null)
                        {
                            DataGridViewCheckBoxCell BtnImage2 = (DataGridViewCheckBoxCell)row.Cells[header.Name];
                            BtnImage2.Value = EmptyImage();
                        }

                    }



                    if (col.Name.Contains("."))
                    {
                        DataGridViewCell cell = row.Cells[col.Index];
                        cell.Value = BindProperty(row.DataBoundItem, col.Name);
                    }

                    if (header.TypeData == eGrid.TypeData.Date)
                    {
                        DataGridViewCell cell = row.Cells[col.Index];
                        string Fe = cell.Value.Text();
                        cell.Value = Fe.FechaHora();
                    }

                }
            }
        }

        private void Dgv_Paint(object? sender, PaintEventArgs e)
        {
            if (!bindingCompleted) { return; }
            bindingCompleted = false;
            Dgv_Paint2();
        }

        private object? BindProperty(object? property, string propertyName)
        {
            object? retValue = null;

            if (propertyName.Contains("."))
            {
                PropertyInfo[] arrayProperties;
                string leftPropertyName;

                leftPropertyName = propertyName.Substring(0, propertyName.IndexOf("."));
                arrayProperties = property.GetType().GetProperties();

                foreach (PropertyInfo propertyInfo in arrayProperties)
                {
                    if (propertyInfo.Name == leftPropertyName)
                    {
                        retValue = BindProperty(
                          propertyInfo.GetValue(property, null),
                          propertyName.Substring(propertyName.IndexOf(".") + 1));
                        break;
                    }
                }
            }
            else
            {
                Type propertyType;
                PropertyInfo propertyInfo;
                if (property != null)
                {
                    propertyType = property.GetType();
                    propertyInfo = propertyType.GetProperty(propertyName);


                    retValue = propertyInfo.GetValue(property, null);

                    Type propertyTypeData = propertyInfo.PropertyType;

                    var targetType = IsNullableType(propertyTypeData)
                                                          ? Nullable.GetUnderlyingType(propertyTypeData)
                                                          : propertyTypeData;
                    if (retValue != null)
                    {
                        retValue = Convert.ChangeType(retValue, targetType);
                    }

                    //retValue = propertyInfo.GetValue(property, null).ToString();
                }
            }

            return retValue;
        }
        private static bool IsNullableType(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
        }

        private void Dgv_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            if (e.RowIndex == -1 || e.ColumnIndex == -1) return;
            object model = Dgv.Rows[e.RowIndex].DataBoundItem;
            if (model == null) return;

            if (e.ColumnIndex == Dgv.Columns["New"]?.Index)
            {
                e.ToolTipText = "Nuevo";
            }
            else if (e.ColumnIndex == Dgv.Columns["Delete"]?.Index)
            {
                e.ToolTipText = "Eliminar";
            }
            else if (e.ColumnIndex == Dgv.Columns["Edit"]?.Index) { e.ToolTipText = "Editar"; }
            else if (e.ColumnIndex == Dgv.Columns["Preview"]?.Index) { e.ToolTipText = "Visualizar"; }
            else if (e.ColumnIndex == Dgv.Columns["Select"]?.Index) { e.ToolTipText = "Seleccionar"; }
            else if (e.ColumnIndex == Dgv.Columns["Download"]?.Index) { e.ToolTipText = "Descargar archivo"; }
            else if (e.ColumnIndex == Dgv.Columns["CoEstReg"]?.Index)
            {
                string? NoEstReg = (string?)model.GetType().GetProperties().Single(pi => pi.Name == "NoEstReg").GetValue(model, null);
                if (NoEstReg != null)
                {
                    e.ToolTipText = NoEstReg;
                }
                else
                {
                    e.ToolTipText = "Estado del registro";
                }
            }
            else if (e.ColumnIndex == Dgv.Columns["Undo"]?.Index) { e.ToolTipText = "Deshacer"; }
            else if (e.ColumnIndex == Dgv.Columns["Upload"]?.Index) { e.ToolTipText = "Subir Archivo"; }
            else if (e.ColumnIndex == Dgv.Columns["Disarm"]?.Index) { e.ToolTipText = "Quitar"; }
            else if (e.ColumnIndex == Dgv.Columns["Setting"]?.Index) { e.ToolTipText = "Configuración"; }

        }

        //private DateTimePicker dateTimePiker = new();
        private void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;
            object? col = Dgv.CurrentCell;

            HeaderModel? header = (HeaderModel?)Dgv.Columns[e.ColumnIndex].Tag;
            if (header == null) return;

            object? model = Dgv.CurrentRow.DataBoundItem;
            if (model == null) return;

            if (header.TypeControl == eGrid.TypeControl.Date)
            {
                Dgv.Controls.Add(dateTimePiker);
                dateTimePiker.Format = DateTimePickerFormat.Custom;
                dateTimePiker.CustomFormat = "dd/MM/yyyy";
                Rectangle rectangle = Dgv.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
                dateTimePiker.Size = new Size(rectangle.Width, rectangle.Height);
                dateTimePiker.Location = new Point(rectangle.X, rectangle.Y);
                dateTimePiker.CloseUp += new EventHandler(dateTimePiker_CloseUp);
                dateTimePiker.TextChanged += new EventHandler(dateTimePiker_TextChanged);
                dateTimePiker.Visible = true;
            }
            else if (header.TypeControl == eGrid.TypeControl.ComboBox)
            {
                //object? model = Dgv.CurrentRow.DataBoundItem;
                //if (model == null) return;
                int? flFooter = (int?)model.GetType().GetProperties().Single(pi => pi.Name == "FlFooter").GetValue(model, null);
                if (flFooter != 1) return;


                DataGridViewCell cell = Dgv.CurrentRow.Cells[e.ColumnIndex];
                if (cell is not DataGridViewComboBoxCell)
                {
                    //ComboBoxSettingModel cbioCo= header.GetCombo();
                    DataGridViewComboBoxCell c = new DataGridViewComboBoxCell();
                    c.DisplayMember = header.settingComboBox.DisplayMember;
                    c.ValueMember = header.settingComboBox.ValueMember;
                    c.DataSource = header.settingComboBox.DataSource;
                    c.ReadOnly = false;
                    c.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;

                    Dgv[e.ColumnIndex, e.RowIndex] = c;
                    DataGridViewCell d = Dgv.CurrentRow.Cells[e.ColumnIndex];// = c;
                    d.ReadOnly = false;
                }
            }

            else if (header.TypeControl == eGrid.TypeControl.EstRegButton)
            {
                if (e.ColumnIndex == Dgv.Columns[header.Name]?.Index)
                {
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.DeleteButton)
            {
                if (e.ColumnIndex == Dgv.Columns[header.Name]?.Index)
                {
                    DataGridViewImageCell Btn = (DataGridViewImageCell)col;
                    if (Btn.Tag == "EventNull") return;
                    if (MessageBox.Show("¿Esta seguro de eliminar el registro?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (header.Event_Click != null) header.Event_Click(model, e);
                    }
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.EditButton)
            {
                if (e.ColumnIndex == Dgv.Columns[header.Name]?.Index)
                {
                    DataGridViewImageCell Btn = (DataGridViewImageCell)col;
                    if (Btn.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.SelectButton)
            {
                if (e.ColumnIndex == Dgv.Columns[header.Name]?.Index)
                {
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.PreviewButton)
            {
                if (e.ColumnIndex == Dgv.Columns[header.Name]?.Index)
                {
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.DownloadButton)
            {
                if (e.ColumnIndex == Dgv.Columns[header.Name]?.Index)
                {
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.UndoButton)
            {
                if (e.ColumnIndex == Dgv.Columns[header.Name]?.Index)
                {
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.UploadButton)
            {
                if (e.ColumnIndex == Dgv.Columns[header.Name]?.Index)
                {
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.UndoButton)
            {
                if (e.ColumnIndex == Dgv.Columns[header.Name]?.Index)
                {
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.DisarmButton)
            {
                if (e.ColumnIndex == Dgv.Columns[header.Name]?.Index)
                {
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.SettingButton)
            {
                if (e.ColumnIndex == Dgv.Columns[header.Name]?.Index)
                {
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }

        }

        private void Dgv_EditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (Dgv.CurrentCell == null) return;

            DataGridViewColumn col = Dgv.Columns[Dgv.CurrentCell.ColumnIndex];
            HeaderModel? header = (HeaderModel?)col.Tag;
            if (header == null) return;

            if (header.TypeControl == eGrid.TypeControl.ComboBox)
            {
                if (Dgv.Columns[Dgv.CurrentCell.ColumnIndex].Name == header.Name)
                {
                    ComboBox cbo = (ComboBox)e.Control;
                    if (cbo != null)
                    {
                        cbo.Tag = header;
                        cbo.SelectedValueChanged -= cbo_SelectionChangeCommitted;
                        cbo.SelectedValueChanged += cbo_SelectionChangeCommitted;

                        //cbo.MouseClick -= cbo_MouseClick;
                        //cbo.MouseClick += cbo_MouseClick;
                    }

                }
            }
        }

        private void cbo_SelectionChangeCommitted(object? sender, EventArgs e)
        {
            ComboBox cbo = (ComboBox)sender;
            if (cbo != null)
            {
                object model = cbo.SelectedItem;
                if (model == null) return;
                HeaderModel header = (HeaderModel?)cbo.Tag;
                if (header.Event_Click != null) header.Event_Click(model, e);
            }
        }

        private void Dgv_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;
            if (Dgv.CurrentRow == null) return;

            object? model = Dgv.CurrentRow.DataBoundItem;
            if (model == null) return;

            DataGridViewColumn col = Dgv.Columns[e.ColumnIndex];
            HeaderModel? header = (HeaderModel?)col.Tag;
            if (header == null) return;

            if (header.TypeControl == eGrid.TypeControl.CheckBoxAndHeader || header.TypeControl == eGrid.TypeControl.CheckBox)
            {
                DataGridViewCheckBoxCell checkCell = (DataGridViewCheckBoxCell)Dgv.Rows[e.RowIndex].Cells[col.Name];
                if (Checked_Changed != null)
                {
                    header.Tag = model;
                    header.Value = checkCell.Value;
                    Checked_Changed(header, e);
                }
                Dgv.Invalidate();
            }
        }

        public Button? GetButton(string Name)
        {
            foreach (Button btn in PnHeader.Controls.OfType<Button>())
            {
                if (btn.Name == Name)
                {
                    return btn;
                }
            }
            return null;
        }


        private void headerChk_Click(object? sender, EventArgs e)
        {
            CheckBox headerCheckBox = (CheckBox)sender;
            if (headerCheckBox == null) return;
            HeaderModel? header = (HeaderModel?)headerCheckBox.Tag;
            foreach (DataGridViewRow row in Dgv.Rows)
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)row.Cells[header.Name];
                chk.ReadOnly = false;
                chk.Value = headerCheckBox.Checked;
            }
        }

        private DateTimePicker dateTimePiker = new();
        private void dateTimePiker_CloseUp(object? sender, EventArgs e)
        {
            Dgv.CurrentCell.Value = dateTimePiker.Text.ToString();
        }
        private void dateTimePiker_TextChanged(object? sender, EventArgs e)
        {
            dateTimePiker.Visible = false;
        }
        private void comboBox_SelectedValueChanged(object? sender, EventArgs e)
        {
            ComboBox cbo = (ComboBox)sender;
            cbo.Visible = false;
        }
        public DataGridViewRowCollection Rows
        {
            get
            {
                return Dgv.Rows;
            }
        }


    }


}
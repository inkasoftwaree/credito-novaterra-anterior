using System.Reflection;

using static Mozo.Control.GridModel;

namespace Mozo.Control
{

    public static class GridUtil
    {

        private static DataGridViewImageColumn add(DataGridViewImageColumn col)
        {
            col.HeaderText = "";
            //col.Width = widthColumn;
            col.DefaultCellStyle = new DataGridViewCellStyle() { Padding = new Padding(1) };
            col.ImageLayout = DataGridViewImageCellLayout.Zoom;
            return col;
        }
        public static DataGridViewColumn GetColumn(HeaderModel header, Font font)
        {
            DataGridViewColumn? col = null;
            if (header.TypeControl == eGrid.TypeControl.Column)
            {
                col = new();
                col.CellTemplate = new DataGridViewTextBoxCell();
                col.DataPropertyName = header.Name;
            }
            else if (header.TypeControl == eGrid.TypeControl.ColumnTooltip)
            {
                col = new TextAndImageColumn();
                col.CellTemplate = new TextAndImageCell();
                col.DataPropertyName = header.Name;
            }
            else if (header.TypeControl == eGrid.TypeControl.TextBox)
            {
                col = new DataGridViewTextBoxColumn();
                col.CellTemplate = new DataGridViewTextBoxCell();
                col.ReadOnly = false;
                col.DataPropertyName = header.Name;
            }
            else if (header.TypeControl == eGrid.TypeControl.Date)
            {
                col = new();
                col.CellTemplate = new DataGridViewTextBoxCell();
                col.ReadOnly = true;
                header.TypeData = eGrid.TypeData.Date;
                col.DataPropertyName = header.Name;
            }
            else if (header.TypeControl == eGrid.TypeControl.ComboBox)
            {
                col = new();
                col.CellTemplate = new DataGridViewTextBoxCell();
                //col.ReadOnly = true;
                col.DataPropertyName = header.Name;
            }
            else if (header.TypeControl == eGrid.TypeControl.CheckBoxAndHeader || header.TypeControl == eGrid.TypeControl.CheckBox)
            {
                col = new DataGridViewCheckBoxColumn();
                col.CellTemplate = new DataGridViewCheckBoxCell();
                header.TypeData = eGrid.TypeData.Bool;
                col.ReadOnly = false;
                col.DataPropertyName = header.Name;
            }
            else if (header.TypeControl == eGrid.TypeControl.EstRegButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                ((DataGridViewImageColumn)col).Image = Properties.Resources.Activo;
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (header.TypeControl == eGrid.TypeControl.NewButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                col.ToolTipText = "Nuevo ssdcsddssdds";
                ((DataGridViewImageColumn)col).Image = Properties.Resources.New;
                ((DataGridViewImageColumn)col).ToolTipText = "qweqweqwewq qwwq";
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
            }
            else if (header.TypeControl == eGrid.TypeControl.DeleteButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                ((DataGridViewImageColumn)col).Image = Properties.Resources.Delete;
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
            }
            else if (header.TypeControl == eGrid.TypeControl.EditButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                ((DataGridViewImageColumn)col).Image = Properties.Resources.Edit;
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (header.TypeControl == eGrid.TypeControl.SelectButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                ((DataGridViewImageColumn)col).Image = Properties.Resources.Select;
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (header.TypeControl == eGrid.TypeControl.PreviewButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                ((DataGridViewImageColumn)col).Image = Properties.Resources.Preview;
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (header.TypeControl == eGrid.TypeControl.DownloadButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                ((DataGridViewImageColumn)col).Image = Properties.Resources.Download;
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (header.TypeControl == eGrid.TypeControl.UndoButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                ((DataGridViewImageColumn)col).Image = Properties.Resources.Undo;
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (header.TypeControl == eGrid.TypeControl.UploadButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                ((DataGridViewImageColumn)col).Image = Properties.Resources.Download;
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (header.TypeControl == eGrid.TypeControl.DisarmButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                ((DataGridViewImageColumn)col).Image = Properties.Resources.Quitar;
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (header.TypeControl == eGrid.TypeControl.SettingButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                ((DataGridViewImageColumn)col).Image = Properties.Resources.Setting;
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }
            else if (header.TypeControl == eGrid.TypeControl.ReplaceButton)
            {
                col = new DataGridViewImageColumn();
                col.CellTemplate = new DataGridViewImageCell();
                col.ReadOnly = false;
                ((DataGridViewImageColumn)col).Image = Properties.Resources.replace;
                add((DataGridViewImageColumn)col);
                header.TypeData = eGrid.TypeData.None;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            }

            if (header.FlMonoSpace)
            {
                col.DefaultCellStyle = new DataGridViewCellStyle() { Font = new Font(new FontFamily("Courier New"), font == null ? 9 : font.Size, FontStyle.Regular) };
            }


            //         private static DataGridViewCellStyle dateCellStyle = new DataGridViewCellStyle() { Alignment = DataGridViewContentAlignment.MiddleRight };
            //private static DataGridViewCellStyle amountCellStyle = new DataGridViewCellStyle() { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" };

            //private static DataGridViewCellStyle gridCellStyle2 = new DataGridViewCellStyle() { Alignment = DataGridViewContentAlignment.MiddleLeft, BackColor = SystemColors.ControlLightLight, Font = new Font("Verdana", 10, FontStyle.Regular, GraphicsUnit.Point, Convert.ToByte(0)), ForeColor = SystemColors.ControlText, SelectionBackColor = Color.FromArgb(Convert.ToInt32(Convert.ToByte(155)), Convert.ToInt32(Convert.ToByte(187)), Convert.ToInt32(Convert.ToByte(89))), SelectionForeColor = SystemColors.HighlightText, WrapMode = DataGridViewTriState.False };

            //private static DataGridViewCellStyle gridCellStyle3 = new DataGridViewCellStyle() { Alignment = DataGridViewContentAlignment.MiddleLeft, BackColor = Color.Lavender, Font = new Font("Verdana", 10, FontStyle.Regular, GraphicsUnit.Point, Convert.ToByte(0)), ForeColor = SystemColors.WindowText, SelectionBackColor = Color.FromArgb(Convert.ToInt32(Convert.ToByte(155)), Convert.ToInt32(Convert.ToByte(187)), Convert.ToInt32(Convert.ToByte(89))), SelectionForeColor = SystemColors.HighlightText, WrapMode = DataGridViewTriState.True };

            if (header.TypeData == eGrid.TypeData.String)
            {
                col.ValueType = typeof(string);
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
            }
            else if (header.TypeData == eGrid.TypeData.Number)
            {
                col.ValueType = typeof(int);
                col.DefaultCellStyle.Format = header.FormatNumber == null ? "0" : header.FormatNumber;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopRight;
            }
            else if (header.TypeData == eGrid.TypeData.Decimal)
            {
                col.ValueType = typeof(decimal);
                col.DefaultCellStyle.Format = header.FormatNumber == null ? "0.00" : header.FormatNumber;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopRight;
            }
            else if (header.TypeData == eGrid.TypeData.Date)
            {
                col.ValueType = typeof(string);
                col.DefaultCellStyle.Format = "dd/MM/yyyy";
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter;
            }
            else if (header.TypeData == eGrid.TypeData.Bool)
            {
                col.ValueType = typeof(bool);
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter;
            }
            else if (header.TypeData == eGrid.TypeData.Image)
            {
                //col.ValueType = typeof(string);
            }

            //col.HeaderCell.Style.BackColor = header.BackColor ?? Color.LightGray;
            return col;
        }

        private static DataGridViewCellStyle gridCellStyle = new DataGridViewCellStyle() { Alignment = DataGridViewContentAlignment.MiddleLeft, BackColor = Color.FromArgb(Convert.ToInt32(Convert.ToByte(79)), Convert.ToInt32(Convert.ToByte(129)), Convert.ToInt32(Convert.ToByte(189))), Font = new Font("Verdana", 10, FontStyle.Regular, GraphicsUnit.Point, Convert.ToByte(0)), ForeColor = SystemColors.ControlLightLight, SelectionBackColor = SystemColors.Highlight, SelectionForeColor = SystemColors.HighlightText, WrapMode = DataGridViewTriState.True };

        //int heightRow = Dgv.RowTemplate.Height;
        //Dgv.DefaultCellStyle.Font = setting.Font ?? new System.Drawing.Font("Verdana", 11);
        // Dgv.RowHeadersVisible = false;

        //private static DataGridViewCellStyle dateCellStyle = new DataGridViewCellStyle() { Alignment = DataGridViewContentAlignment.MiddleRight };
        //private static DataGridViewCellStyle amountCellStyle = new DataGridViewCellStyle() { Alignment = DataGridViewContentAlignment.MiddleRight, Format = "N2" };

        private static DataGridViewCellStyle gridCellStyle2 = new DataGridViewCellStyle() { Alignment = DataGridViewContentAlignment.MiddleLeft, BackColor = SystemColors.ControlLightLight, Font = new Font("Verdana", 10, FontStyle.Regular, GraphicsUnit.Point, Convert.ToByte(0)), ForeColor = SystemColors.ControlText, SelectionBackColor = Color.FromArgb(Convert.ToInt32(Convert.ToByte(155)), Convert.ToInt32(Convert.ToByte(187)), Convert.ToInt32(Convert.ToByte(89))), SelectionForeColor = SystemColors.HighlightText, WrapMode = DataGridViewTriState.False };

        private static DataGridViewCellStyle gridCellStyle3 = new DataGridViewCellStyle() { Alignment = DataGridViewContentAlignment.MiddleLeft, BackColor = Color.Lavender, Font = new Font("Verdana", 10, FontStyle.Regular, GraphicsUnit.Point, Convert.ToByte(0)), ForeColor = SystemColors.WindowText, SelectionBackColor = Color.FromArgb(Convert.ToInt32(Convert.ToByte(155)), Convert.ToInt32(Convert.ToByte(187)), Convert.ToInt32(Convert.ToByte(89))), SelectionForeColor = SystemColors.HighlightText, WrapMode = DataGridViewTriState.True };


        public static double GetPqWith(DataGridView grid, List<HeaderModel>? headerLst)
        {
            //var dd = grid.DeviceDpi;
            int widtButton = grid.RowTemplate.Height;
            int widthTopLeftHeaderCell = grid.TopLeftHeaderCell.Size.Width;

            int widthAllButtonAndCheckBox = widtButton + (headerLst.Sum(x => x.FlButtonOrCheckBox) * widtButton);
            int widthDgv = grid.Width - widthTopLeftHeaderCell - widthAllButtonAndCheckBox;
            double? nCol = headerLst.Sum(x => x.Col ?? 0);
            return widthDgv / (nCol ?? 0);
        }


        public static void ApplyGridTheme(DataGridView grid, GridSettingModel gridSetting)
        {
            grid.EnableHeadersVisualStyles = false;
            grid.RowHeadersVisible = true;
            grid.AutoGenerateColumns = false;
            //grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            //grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;

            grid.BackgroundColor = SystemColors.Window;
            grid.BorderStyle = BorderStyle.None;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.ColumnHeadersDefaultCellStyle = gridCellStyle;
            grid.ColumnHeadersHeight = 32;
            //grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.DefaultCellStyle = gridCellStyle2;

            grid.GridColor = SystemColors.GradientInactiveCaption;
            //grid.ReadOnly = true;

            grid.RowHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            grid.RowHeadersDefaultCellStyle = gridCellStyle3;
            grid.Font = gridCellStyle.Font;
            //grid.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

            grid.Columns.Clear();

            List<HeaderModel>? headerLst = gridSetting.HeaderLst;
            double pqWidth = GetPqWith(grid, headerLst);
            int widtButton = grid.RowTemplate.Height;

            int qtHeader = headerLst.Count() - 1;
            for (int i = 0; i < qtHeader + 1; i++)
            {
                HeaderModel header = headerLst[i];

                int widthColumn = header.FlButtonOrCheckBox == 0 ? (int)(pqWidth * (header.Col ?? 0)) : widtButton;

                DataGridViewColumn? col = GetColumn(header, gridSetting.Font);

                col.HeaderText = header.Title;
                col.Name = header.Name;
                col.Visible = true;
                col.Tag = header;
                col.Width = widthColumn;

                grid.Columns.Add(col);

                if (header.TypeControl == eGrid.TypeControl.CheckBoxAndHeader)
                {
                    System.Windows.Forms.CheckBox? headerCheckBox = new();
                    Point headerLoation = grid.GetCellDisplayRectangle(grid.Columns[header.Name].Index, -1, true).Location;
                    headerCheckBox.Location = new Point(headerLoation.X + 13, headerLoation.Y + 5);
                    headerCheckBox.Size = new Size(15, 15);
                    headerCheckBox.BackColor = System.Drawing.Color.White;
                    headerCheckBox.CheckedChanged -= headerChk_Click;
                    headerCheckBox.CheckedChanged += headerChk_Click;
                    headerCheckBox.Tag = header;
                    grid.Controls.Add(headerCheckBox);
                }
            }
        }

        public static int ResizeColumnGrid(DataGridView grid, GridSettingModel gridSetting)
        {
            List<HeaderModel>? headerLst = gridSetting.HeaderLst;
            double pqWidth = GetPqWith(grid, headerLst);
            int widtButton = grid.RowTemplate.Height;

            int qtColumn = grid.Columns.Count;
            for (int i = 0; i < qtColumn; i++)
            {
                DataGridViewColumn col = grid.Columns[i];
                HeaderModel header = (HeaderModel)col.Tag;

                int widthColumn = header.FlButtonOrCheckBox == 0 ? (int)(pqWidth * (header.Col ?? 0)) : widtButton;
                col.Width = widthColumn;
            }
            return grid.Width - grid.TopLeftHeaderCell.Size.Width; // Internal content    int widtButton = grid.RowTemplate.Height;
        }

        public static void setGridRowHeader(DataGridView dgv, bool hSize = false)
        {
            dgv.TopLeftHeaderCell.Value = "N° ";
            dgv.TopLeftHeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter;
            //dgv.AutoResizeRowHeadersWidth(DataGridViewRowHeadersWidthSizeMode.AutoSizeToDisplayedHeaders);
            //foreach (DataGridViewColumn cCol in dgv.Columns)
            //{
            //    if (cCol.ValueType.ToString() == typeof(DateTime).ToString())
            //        cCol.DefaultCellStyle = dateCellStyle;
            //    else if (cCol.ValueType.ToString() == typeof(decimal).ToString() | cCol.ValueType.ToString() == typeof(double).ToString())
            //        cCol.DefaultCellStyle = amountCellStyle;
            //}
            //if (hSize)
            // dgv.RowHeadersWidth = dgv.RowHeadersWidth + 16;
            //dgv.AutoResizeColumns();
        }

        //private void rowPostPaint_HeaderCount(object? sender, DataGridViewRowPostPaintEventArgs e)
        //{
        //    throw new NotImplementedException();
        //}
        public static void rowPostPaint_HeaderCount(object? sender, DataGridViewRowPostPaintEventArgs e)
        {
            // set rowheader count
            DataGridView grid = (DataGridView)sender;
            object model = grid.Rows[e.RowIndex].DataBoundItem;
            if (model == null) return;
            int? flFooter = flFooter = (int?)model.GetType().GetProperties().FirstOrDefault(pi => pi.Name == "FlFooter")?.GetValue(model, null);
            if (flFooter != 1)
            {
                string rowIdx = (e.RowIndex + 1).ToString();
                Rectangle headerBounds = new Rectangle(e.RowBounds.Left, e.RowBounds.Top, grid.RowHeadersWidth, e.RowBounds.Height - grid.Rows[e.RowIndex].DividerHeight);
                StringFormat centerFormat = new StringFormat();
                centerFormat.Alignment = StringAlignment.Far;
                centerFormat.LineAlignment = StringAlignment.Center;
                e.Graphics.DrawString(rowIdx, new Font("Tahoma", 8), SystemBrushes.ControlText, headerBounds, centerFormat);
                //if (FlDetails == 0)
                //{
                //    e.Graphics.DrawString(rowIdx, grid.Font, SystemBrushes.ControlText, headerBounds, centerFormat);
                //}
                //else
                //{
                //    e.Graphics.DrawString(rowIdx, new Font("Tahoma", 8), SystemBrushes.ControlText, headerBounds, centerFormat);
                //}
            }
        }


        //private DateTimePicker dateTimePiker = new();


        //private static void dateTimePiker_CloseUp(object? sender, EventArgs e)
        //{
        //    Dgv.CurrentCell.Value = dateTimePiker.Text.ToString();
        //}
        //private static void dateTimePiker_TextChanged(object? sender, EventArgs e)
        //{
        //    dateTimePiker.Visible = false;
        //}



        public static System.Drawing.Image EmptyImage()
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

        public static bool IsNullableType(Type type)
        {
            return type.IsGenericType && type.GetGenericTypeDefinition().Equals(typeof(Nullable<>));
        }

        private static void headerChk_Click(object? sender, EventArgs e)
        {
            DataGridView grid = sender as DataGridView;
            System.Windows.Forms.CheckBox headerCheckBox = (System.Windows.Forms.CheckBox)sender;
            if (headerCheckBox == null) return;
            HeaderModel? header = (HeaderModel?)headerCheckBox.Tag;
            foreach (DataGridViewRow row in grid.Rows)
            {
                DataGridViewCheckBoxCell chk = (DataGridViewCheckBoxCell)row.Cells[header.Name];
                chk.ReadOnly = false;
                chk.Value = headerCheckBox.Checked;
            }
        }


        public static Delegate AddDynamicEventHandler<T1, T2>(
            this T1 target,
            string eventName,
            string handlerName,
            T2 handlerSource) where T1 : class where T2 : class
        {
            EventInfo? eventInfo = target.GetType().GetEvent(eventName);
            Delegate handler = null;
            if (eventInfo == null || eventInfo.EventHandlerType == null)
            {
                return handler;
                //throw new MissingMemberException($"Could not get event named '{eventName}'");
            }

            MethodInfo? methodInfo = handlerSource.GetType().GetMethod(
                handlerName,
                BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Instance);

            if (methodInfo == null)
            {
                return handler;
                //throw new MissingMethodException($"Could not get method named '{eventName}'");
            }

            handler = Delegate.CreateDelegate(
               eventInfo.EventHandlerType,
               handlerSource,
               methodInfo);

            eventInfo.AddEventHandler(target, handler);

            return handler;
        }

        public static void RemoveDynamicEventHandler<T>(
            this T target,
            string eventName,
            Delegate handler) where T : class
        {
            EventInfo? eventInfo = target.GetType().GetEvent(eventName);

            if (eventInfo == null)
            {
                throw new MissingMemberException($"Could not get event named '{eventName}'");
            }

            eventInfo.RemoveEventHandler(target, handler);
        }





    }
}

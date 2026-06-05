using System.Collections;
using System.Reflection;

using Mozo.Comun.Helper.Global;

using static Mozo.Control.GridModel;
using static Mozo.Control.GridModel.HeaderModel;

namespace Mozo.Control
{
    public class GridEvent
    {
        private DataGridView Grid;
        public GridEventModel Event;

        public EventHandler<GridEventArgs>? Row_Paint;
        public EventHandler<GridEventArgs>? Tooltip_Paint;
        public EventHandler? Checked_Changed;
        public GridEvent(DataGridView grid, GridEventModel gridEvent)
        {
            Row_Paint = gridEvent.Row_Paint;
            Tooltip_Paint = gridEvent.Tooltip_Paint;
            Checked_Changed = gridEvent.Checked_Changed;
            Grid = grid;
        }


        public void Dgv_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;
            if (e.ColumnIndex == -1) return;
            object? col = Grid.CurrentCell;

            HeaderModel? header = (HeaderModel?)Grid.Columns[e.ColumnIndex].Tag;
            if (header == null) return;

            object? model = Grid.CurrentRow.DataBoundItem;
            if (model == null) return;
            int? flFooter = null;
            //PropertyInfo footer=  model.GetType().GetProperties().Single(pi => pi.Name == "FlFooter").GetValue(model, null)??null;
            PropertyInfo? footer = model.GetType().GetProperties().FirstOrDefault(x => x.Name == "FlFooter");
            if (footer != null)
            {
                flFooter = (int?)footer.GetValue(model, null);
            }


            //if (header.TypeControl == eGrid.TypeControl.Date)
            //{
            //    grid.Controls.Add(dateTimePiker);
            //    dateTimePiker.Format = DateTimePickerFormat.Custom;
            //    dateTimePiker.CustomFormat = "dd/MM/yyyy";
            //    Rectangle rectangle = grid.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
            //    dateTimePiker.Size = new Size(rectangle.Width, rectangle.Height);
            //    dateTimePiker.Location = new Point(rectangle.X, rectangle.Y);
            //    dateTimePiker.CloseUp += new EventHandler(dateTimePiker_CloseUp);
            //    dateTimePiker.TextChanged += new EventHandler(dateTimePiker_TextChanged);
            //    dateTimePiker.Visible = true;
            //}
            //else

            //public static bool IsValid(object value)
            //{
            //    Array array = value as Array;
            //    return array != null && array.Length > 0;
            //}

            if (header.TypeControl == eGrid.TypeControl.ComboBox)
            {
                //object? model = Dgv.CurrentRow.DataBoundItem;
                //if (model == null) return;

                if (flFooter != 1) return;


                DataGridViewCell cell = Grid.CurrentRow.Cells[e.ColumnIndex];
                if (cell is not DataGridViewComboBoxCell)
                {
                    ComboBoxSettingModel st = header.GetCombo();

                    IList? array = (IList?)st.DataSource;
                    if (array != null && array.Count > 0)
                    {
                        Type? t = array[0].GetType();
                        object? newItem = Activator.CreateInstance(t);
                        array.Insert(0, newItem);
                    }
                    else { return; }

                    DataGridViewComboBoxCell c = new DataGridViewComboBoxCell();
                    c.DisplayMember = st.DisplayMember;
                    c.ValueMember = st.ValueMember;
                    c.DataSource = st.DataSource;
                    c.Style = new DataGridViewCellStyle() { Font = new Font(new FontFamily("Courier New"), 9, FontStyle.Regular) };
                    c.DropDownWidth = 350;
                    c.ReadOnly = false;
                    c.DisplayStyle = DataGridViewComboBoxDisplayStyle.DropDownButton;

                    Grid[e.ColumnIndex, e.RowIndex] = c;
                    DataGridViewCell d = Grid.CurrentRow.Cells[e.ColumnIndex];// = c;
                    d.ReadOnly = false;
                }
            }


            if (flFooter == 1) return;
            if (header.TypeControl == eGrid.TypeControl.EstRegButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }//header.TypeControl == eGrid.TypeControl.NewButton
            else if (header.TypeControl == eGrid.TypeControl.NewButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.DeleteButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (MessageBox.Show("¿Esta seguro de eliminar el registro?", "Eliminar", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        if (header.Event_Click != null) header.Event_Click(model, e);
                    }
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.EditButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.SelectButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.PreviewButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.DownloadButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.UndoButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.UploadButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.UndoButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.DisarmButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.SettingButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }
            else if (header.TypeControl == eGrid.TypeControl.ReplaceButton)
            {
                if (e.ColumnIndex == Grid.Columns[header.Name]?.Index)
                {
                    if ((string?)((DataGridViewImageCell?)col)?.Tag == "EventNull") return;
                    if (header.Event_Click != null) header.Event_Click(model, e);
                }
            }




        }
        public void Dgv_CellValueChanged(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex == -1) return;
            if (Grid.CurrentRow == null) return;

            object? model = Grid.CurrentRow.DataBoundItem;
            if (model == null) return;

            DataGridViewColumn col = Grid.Columns[e.ColumnIndex];
            HeaderModel? header = (HeaderModel?)col.Tag;
            if (header == null) return;

            if (header.TypeControl == eGrid.TypeControl.CheckBoxAndHeader || header.TypeControl == eGrid.TypeControl.CheckBox)
            {
                DataGridViewCheckBoxCell checkCell = (DataGridViewCheckBoxCell)Grid.Rows[e.RowIndex].Cells[col.Name];
                if (Checked_Changed != null)
                {
                    header.Tag = model;
                    header.Value = checkCell.Value;
                    Checked_Changed(header, e);
                }
                Grid.Invalidate();
            }
        }
        public void Dgv_EditingControlShowing(object? sender, DataGridViewEditingControlShowingEventArgs e)
        {
            if (Grid.CurrentCell == null) return;
            //   model = row.DataBoundItem;

            object modelParent = Grid.CurrentRow.DataBoundItem;
            DataGridViewColumn col = Grid.Columns[Grid.CurrentCell.ColumnIndex];
            HeaderModel? header = (HeaderModel?)col.Tag;
            if (header == null) return;

            if (header.TypeControl == eGrid.TypeControl.ComboBox)
            {
                if (Grid.Columns[Grid.CurrentCell.ColumnIndex].Name == header.Name)
                {
                    if (e != null)
                    {
                        if (e.Control.GetType().Name == "DataGridViewComboBoxEditingControl")
                        {
                            ComboBox cbo = (ComboBox)e.Control;
                            if (cbo != null)
                            {
                                cbo.Tag = new object[] { header, modelParent };// header;

                                cbo.SelectionChangeCommitted -= cbo_SelectionChangeCommitted;
                                cbo.SelectionChangeCommitted += cbo_SelectionChangeCommitted;
                                //cbo.SelectedValueChanged -= (sender2, e2) => cbo_SelectionChangeCommitted(sender2, e2, modelParent);
                                //cbo.SelectedValueChanged += (sender2, e2) => cbo_SelectionChangeCommitted(sender2, e2, modelParent);
                                //cbo.MouseClick -= cbo_MouseClick;
                                //cbo.MouseClick += cbo_MouseClick;
                            }
                        }
                    }
                }
            }
        }

        //public bool IsEventHandlerRegistered(Delegate prospectiveHandler)
        //{
        //    if (cbo_SelectionChangeCommitted != null)
        //    {
        //        foreach (Delegate existingHandler in cbo.GetInvocationList())
        //        {
        //            if (existingHandler == prospectiveHandler)
        //            {
        //                return true;
        //            }
        //        }
        //    }
        //    return false;
        //}

        public void cbo_SelectionChangeCommitted(object? modelCombo, EventArgs e)
        {
            ComboBox? cbo = (ComboBox?)modelCombo;
            if (cbo != null)
            {
                object model = cbo.SelectedItem;
                if (model == null) return;
                //   cbo.Tag = new object[] { header, modelParent };// header;
                object[]? arr = (object[]?)cbo.Tag;

                HeaderModel? header = (HeaderModel?)arr[0];
                object? modelParent = (object?)arr[1];
                if (header?.Event_SelectionChange != null) header.Event_SelectionChange(cbo, new() { ModelParent = modelParent, Model = model });
            }
        }
        public void Dgv_CellToolTipTextNeeded(object? sender, DataGridViewCellToolTipTextNeededEventArgs e)
        {
            //if (e.RowIndex == -1) return;
            //if (e.ColumnIndex == -1) return;
            //object? col = Grid.CurrentCell;

            //HeaderModel? header = (HeaderModel?)Grid.Columns[e.ColumnIndex].Tag;
            //if (header == null) return;

            //object? model = Grid.CurrentRow.DataBoundItem;
            //if (model == null) return;
            //int? flFooter = (int?)model.GetType().GetProperties().Single(pi => pi.Name == "FlFooter").GetValue(model, null);


            if (e.RowIndex == -1 || e.ColumnIndex == -1) return;
            object model = Grid.Rows[e.RowIndex].DataBoundItem;
            if (model == null) return;
            //object? col = Grid.CurrentCell;
            HeaderModel? header = (HeaderModel?)Grid.Columns[e.ColumnIndex].Tag;

            if (e.ColumnIndex == Grid.Columns["New"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Nuevo" : header.ToolTip; }
            else if (e.ColumnIndex == Grid.Columns["Delete"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Eliminar" : header.ToolTip; }
            else if (e.ColumnIndex == Grid.Columns["Edit"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Editar" : header.ToolTip; }
            else if (e.ColumnIndex == Grid.Columns["Preview"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Visualizar" : header.ToolTip; }
            else if (e.ColumnIndex == Grid.Columns["Select"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Seleccionar" : header.ToolTip; }
            else if (e.ColumnIndex == Grid.Columns["Download"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Descargar" : header.ToolTip; }
            else if (e.ColumnIndex == Grid.Columns["CoEstReg"]?.Index)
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
            else if (e.ColumnIndex == Grid.Columns["Undo"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Deshacer" : header.ToolTip; }
            else if (e.ColumnIndex == Grid.Columns["Upload"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Cargar" : header.ToolTip; }
            else if (e.ColumnIndex == Grid.Columns["Disarm"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Remover" : header.ToolTip; }
            else if (e.ColumnIndex == Grid.Columns["Setting"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Configuración" : header.ToolTip; }
            else if (e.ColumnIndex == Grid.Columns["New"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Nuevo" : header.ToolTip; }
            else if (e.ColumnIndex == Grid.Columns["Replace"]?.Index) { e.ToolTipText = header.ToolTip == null ? "Reemplazar" : header.ToolTip; }

        }

        bool bindingCompleted = false;
        public void Dgv_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            bindingCompleted = true;

        }
        private void Dgv_Paint2()
        {
            DataGridViewRowCollection rows = Grid.Rows;
            int qtRow = rows.Count;

            DataGridViewRow? row = null;
            object? model = null;
            for (int i = 0; i < qtRow; i++)
            {
                row = rows[i];
                model = row.DataBoundItem;
                int? flFooter = null;
                int? coEstReg = null;

                if (model == null) break;
                DataGridViewColumnCollection columns = Grid.Columns;
                int qtColumn = columns.Count;

                flFooter = (int?)model.GetType().GetProperties().FirstOrDefault(pi => pi.Name == "FlFooter")?.GetValue(model, null);

                DataGridViewColumn? col = null;
                HeaderModel? header = null;

                DataGridViewImageCell? BtnImage = null;


                if (flFooter == 1)
                {
                    row.DefaultCellStyle.BackColor = Color.LightGray;
                    for (int j = 0; j < qtColumn; j++)
                    {
                        col = columns[j];
                        header = (HeaderModel?)col.Tag;
                        if (header.TypeControl == eGrid.TypeControl.EstRegButton ||
                            header.TypeControl == eGrid.TypeControl.NewButton ||
                            header.TypeControl == eGrid.TypeControl.EditButton ||
                            header.TypeControl == eGrid.TypeControl.DeleteButton ||
                            header.TypeControl == eGrid.TypeControl.SelectButton ||
                            header.TypeControl == eGrid.TypeControl.DownloadButton ||
                            header.TypeControl == eGrid.TypeControl.UndoButton ||
                            header.TypeControl == eGrid.TypeControl.DisarmButton ||
                            header.TypeControl == eGrid.TypeControl.SettingButton ||
                            header.TypeControl == eGrid.TypeControl.CheckBox ||
                            header.TypeControl == eGrid.TypeControl.CheckBoxAndHeader ||
                            header.TypeControl == eGrid.TypeControl.PreviewButton ||
                            header.TypeControl == eGrid.TypeControl.ReplaceButton
                            )
                        {
                            BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                            BtnImage.Value = GridUtil.EmptyImage();

                        }
                        else
                        {
                            if (col.Name.Contains("."))
                            {
                                DataGridViewCell cell = row.Cells[col.Index];
                                cell.Value = BindProperty(row.DataBoundItem, col.Name);
                            }
                        }
                    }
                    break;
                }

                coEstReg = (int?)model.GetType().GetProperties().FirstOrDefault(pi => pi.Name == "CoEstReg")?.GetValue(model, null);
                if (Row_Paint != null)
                {
                    GridEventArgs row_Paint = new();
                    row_Paint.Row = row;
                    row_Paint.Model = model;
                    OnRow_Paint(row_Paint);
                }



                for (int j = 0; j < qtColumn; j++)
                {
                    col = columns[j];
                    header = (HeaderModel?)col.Tag;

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
                            BtnImage.Value = GridUtil.EmptyImage();
                        }
                    }
                    else if (header.TypeControl == eGrid.TypeControl.NewButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                    }
                    else if (header.TypeControl == eGrid.TypeControl.EditButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                    }
                    else if (header.TypeControl == eGrid.TypeControl.DeleteButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                    }
                    else if (header.TypeControl == eGrid.TypeControl.SelectButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                    }
                    else if (header.TypeControl == eGrid.TypeControl.DownloadButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                    }
                    else if (header.TypeControl == eGrid.TypeControl.UndoButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                    }
                    else if (header.TypeControl == eGrid.TypeControl.DisarmButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                    }
                    else if (header.TypeControl == eGrid.TypeControl.SettingButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                    }
                    else if (header.TypeControl == eGrid.TypeControl.ReplaceButton)
                    {
                        BtnImage = (DataGridViewImageCell)row.Cells[header.Name];
                        if (header.Event_Paint != null) header.Event_Paint.Invoke(this, new() { Button = BtnImage, Model = model });
                    }
                    else if (header.TypeControl == eGrid.TypeControl.CheckBox || header.TypeControl == eGrid.TypeControl.CheckBoxAndHeader)
                    {
                        if (model == null)
                        {
                            DataGridViewCheckBoxCell BtnImage2 = (DataGridViewCheckBoxCell)row.Cells[header.Name];
                            BtnImage2.Value = GridUtil.EmptyImage();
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
                        if (Fe.NoNulo())
                        {
                            if (Fe.IndexOf(char.Parse("/")) == -1)
                            {
                                cell.Value = Fe.FechaHora();
                            }
                        }
                    }

                }

            }
        }
        public void Dgv_Paint(object? sender, PaintEventArgs e)
        {
            if (!bindingCompleted) { return; }
            bindingCompleted = false;
            Dgv_Paint2();
        }
        protected virtual void OnRow_Paint(GridEventArgs e)
        {
            Row_Paint?.Invoke(this, e);
        }
        protected virtual void OnTooltip_Paint(GridEventArgs e)
        {
            Tooltip_Paint?.Invoke(this, e);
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

                    var targetType = GridUtil.IsNullableType(propertyTypeData)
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

    }
}

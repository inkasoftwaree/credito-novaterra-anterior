using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Windows;
using System.Windows.Controls;

namespace Mozo.Logistica.Controls
{
    /// <summary>
    /// Lógica de interacción para MzDataGrid.xaml
    /// </summary>
    public partial class MzDataGrid : UserControl
    {
        public MzDataGrid()
        {
            InitializeComponent();
        }


        public DataGrid Bind<T>(SettingDvModel<T> setting)
        {
            //heightRow = Dgv.RowTemplate.Height;
            //Dgv.DefaultCellStyle.Font = setting.Font ?? new System.Drawing.Font("Verdana", 11);
            //Dgv.RowHeadersVisible = false;
            List<HeaderModel>? headerLst = setting.HeaderLst;

            //AddFormButton(setting.Formulario);
            //CreateButton(setting.ButtonLst);

            setting.RowsCount = setting.Source.Count;



            if (setting.Pagging)
            {
                //BtnFirst.Visible = true;
                //BtnPrevius.Visible = true;
                //BtnNext.Visible = true;
                //BtnLast.Visible = true;
                //LblPage.Visible = true;
            }

            Grd.ItemsSource = null;


            if (setting.Source.Count > 0)
            {
                if (setting.Pagging)
                {
                    if (setting.RowsCount.Equals(0))
                    {
                    }
                    else
                    {
                        T? Item = setting.Source.First();
                        Type? type = Item.GetType();
                        PropertyInfo? pRowsCount = type.GetProperty("RowsCount");

                        if (pRowsCount != null)
                        {
                            object? Value = pRowsCount.GetValue(Item, null);
                            if (Value != null)
                            {
                                setting.RowsCount = (int)Value;
                                setting.PageCount = (int)Math.Ceiling((decimal)(setting.RowsCount ?? 0) / (setting.PageSize ?? 0));
                            }
                        }
                        PropertyInfo? pPageIndex = type.GetProperty("PageIndex");
                        if (pPageIndex != null)
                        {
                            object? Value = pPageIndex.GetValue(Item, null);
                            if (Value != null)
                            {
                                setting.PageIndex = (int)Value;
                                //setting.PageCount = (int)Math.Ceiling((decimal)(setting.RowsCount ?? 0) / (setting.PageSize ?? 0));
                            }
                        }
                        //LblPage.Text = "página " + (setting.PageIndex + 1) + " de " + setting.PageCount;


                        //BtnFirst.Enabled = setting.PageIndex - 1 < 0 ? false : true;
                        //BtnPrevius.Enabled = setting.PageIndex - 1 < 0 ? false : true;

                        //BtnNext.Enabled = setting.PageIndex == (setting.PageCount - 1) ? false : true;
                        //BtnLast.Enabled = setting.PageIndex == (setting.PageCount - 1) ? false : true;

                        //BtnFirst.Tag = 0;
                        //BtnPrevius.Tag = setting.PageIndex - 1;
                        //BtnNext.Tag = setting.PageIndex + 1;
                        //BtnLast.Tag = setting.PageCount - 1;

                    }
                }
                Grd.ItemsSource = setting.Source;
            }

            if (setting.ShowRowCount)
            {
               // LblRowCount.Text = setting.RowsCount.Text() + " registro(s).";
            }
            else
            {
                //PnFooter.Visible = false;
                //Dgv.Height = Dgv.Height + 30;
            }

            Grd.Columns.Clear(); //Dgv.Columns.Clear();
            Grd.AutoGenerateColumns = false;
            //Dgv.SelectionMode = DataGridViewSelectionMode.CellSelect;            
            //Dgv.EnableHeadersVisualStyles = false;

            //Action<DataGridViewImageColumn> add = o =>
            //{
            //    o.HeaderText = "";
            //    o.Width = heightRow;
            //    o.DefaultCellStyle = new DataGridViewCellStyle() { Padding = new Padding(1) };
            //    o.ImageLayout = DataGridViewImageCellLayout.Zoom;
            //};

            //Action<DataGridViewImageCell> add2 = o =>
            //{
            //    //o.HeaderText = "";
            //    //o.Width = heightRow;
            //    //o.Size = new Size(heightRow, heightRow);
            //    o.Style = new DataGridViewCellStyle() { Padding = new Padding(1) };
            //    o.ImageLayout = DataGridViewImageCellLayout.Zoom;
            //};

            //if (setting.Botones.BtnEstReg)
            //{
            //    DataGridViewImageColumn BtnEstRegColumn = new()
            //    {
            //        Name = "CoEstReg",
            //        Image = Properties.Resources.Activo,
            //    };
            //    add(BtnEstRegColumn);
            //    Dgv.Columns.Add(BtnEstRegColumn);
            //}


            int indexHeader = headerLst.Count() - 1;

            int widthCheckBoxAll = headerLst.FindAll(x => x.TypeControl == MzGridTypeControl.CheckBox || x.TypeControl == MzGridTypeControl.CheckBoxRow || x.TypeControl == MzGridTypeControl.DeleteButton).Count() * 40;
            double widthDgv = Grd.Width ;// - (setting.widthButtonAll + widthCheckBoxAll);
            int? nCol = headerLst.Sum(x => x.Col ?? 0);
            double widthCol = widthDgv / (nCol ?? 0);
            for (int i = 0; i < indexHeader + 1; i++)
            {
                HeaderModel header = headerLst[i];

//                < DataGridTemplateColumn Header = "ColumnHeader" >
//     < DataGridTemplateColumn.CellTemplate >
//           < DataTemplate >
//                 < local:CustomisedUIElement Text = "{Binding Path=PropertyToBindTo}" />
//           </ DataTemplate >
//     </ DataGridTemplateColumn.CellTemplate >
//</ DataGridTemplateColumn >

                DataGridTemplateColumn col = new();
                col.Header = "dddd";
                if (header.TypeControl == MzGridTypeControl.Column)
                {
                    DataTemplate dt = new();
                    TextBlock tx = new TextBlock();
                    tx.Text = "{Binding  }";
                    dt.DataType = tx;
                    col.CellTemplate = dt;
                }
                //else if (header.TypeControl == MzGridTypeControl.TextBox)
                //{
                //    col = new DataGridTextColumn();
                //    //cell.ReadOnly = false;
                //}
                //else if (header.TypeControl == MzGridTypeControl.Date)
                //{
                //    col = new DataGridTextColumn();
                //    header.TypeData = MzGridTypeData.Date;
                //}
                //else if (header.TypeControl == MzGridTypeControl.Combo)
                //{
                //    col = new DataGridComboBoxColumn();
                //}
                //else if (header.TypeControl == MzGridTypeControl.CheckBox || header.TypeControl == MzGridTypeControl.CheckBoxRow)
                //{
                //    col = new DataGridCheckBoxColumn();                    
                //    header.TypeData = MzGridTypeData.Bool;                    
                //    //cell.ReadOnly = false;
                //}
                //else if (header.TypeControl == MzGridTypeControl.DeleteButton)
                //{                   
                //    col2.CellTemplate = null;
                //    DataTemplate dt = new();
                //    Button btn = new();

                //    dt.cel = btn;

                //    col.CellTemplate = new DataGridViewImageCell();
                //    col.Name = "Delete";
                //    ((DataGridViewImageColumn)col).Image = Properties.Resources.Delete;
                //    add((DataGridViewImageColumn)col);
                //}

                //col.CellTemplate = cell;
                if (header.FlMonoSpace)
                {
                    col.DefaultCellStyle = new DataGridViewCellStyle() { Font = new System.Drawing.Font(new System.Drawing.FontFamily("Courier New"), (setting.Font == null ? 9 : setting.Font.Size), System.Drawing.FontStyle.Regular) };
                }
                //col.CellTemplate = cell;
                if (header.TypeData == MzGridTypeData.String && header.TypeControl != MzGridTypeControl.DeleteButton)
                {
                    col.ValueType = typeof(string);
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopLeft;
                }
                else if (header.TypeData == MzGridTypeData.Number)
                {
                    col.ValueType = typeof(int);
                    col.DefaultCellStyle.Format = header.FormatNumber == null ? "0" : header.FormatNumber;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopRight;
                }
                else if (header.TypeData == MzGridTypeData.Decimal)
                {
                    col.ValueType = typeof(decimal);
                    col.DefaultCellStyle.Format = header.FormatNumber == null ? "0.00" : header.FormatNumber;
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopRight;
                }
                else if (header.TypeData == MzGridTypeData.Date)
                {
                    col.ValueType = typeof(string);
                    col.DefaultCellStyle.Format = "dd/MM/yyyy";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter;
                }
                else if (header.TypeData == MzGridTypeData.Bool)
                {
                    col.ValueType = typeof(bool);
                    //col.DefaultCellStyle.Format = "dd/MM/yyyy";
                    col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.TopCenter;
                }
                else if (header.TypeData == MzGridTypeData.Image)
                {
                    //col.ValueType = typeof(string);
                }

                col.HeaderText = header.Title;
                col.Name = header.Name;
                col.DataPropertyName = header.Name;
                col.Visible = true;
                col.Tag = header;

                if (header.TypeControl == MzGridTypeControl.CheckBox || header.TypeControl == MzGridTypeControl.CheckBoxRow)
                {
                    col.Width = 40;
                }
                else if (header.TypeControl != MzGridTypeControl.DeleteButton)
                {
                    col.Width = widthCol * (header.Col ?? 0);
                }


                if (header.BackColor != null)
                {
                    col.HeaderCell.Style.BackColor = header.BackColor ?? System.Drawing.Color.White;
                }
                if (header.Alignment != null)
                {
                    col.DefaultCellStyle.Alignment = header.Alignment ?? DataGridViewContentAlignment.TopLeft;
                }


                Dgv.Columns.Add(col);

                if (header.TypeControl == MzGridTypeControl.CheckBox)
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

            //if (setting.Botones.BtnDelete)
            //{
            //    DataGridViewColumn? col = null;
            //    col = new();
            //    col.CellTemplate = new DataGridViewImageCell() {  Value= Properties.Resources.Delete };
            //    //    col.Name = "Delete";
            //    //{
            //    //    Name = "Delete",
            //    //    Image = Properties.Resources.Delete,
            //    //};
            //    DataGridViewImageColumn BtnDeleteColumn = new DataGridViewImageColumn()
            //    {
            //        Name = "Delete",
            //        Image = Properties.Resources.Delete,
            //    };
            //    add(BtnDeleteColumn);
            //    Dgv.Columns.Add(BtnDeleteColumn);
            //}

            if (setting.Botones.BtnEdit)
            {
                DataGridViewImageColumn BtnEditColumn = new DataGridViewImageColumn()
                {
                    Name = "Edit",
                    Image = Properties.Resources.Edit,
                };
                add(BtnEditColumn);
                Dgv.Columns.Add(BtnEditColumn);
            }

            if (setting.Botones.BtnSelect)
            {
                DataGridViewImageColumn BtnSelectColumn = new();
                BtnSelectColumn.Name = "Select";
                BtnSelectColumn.Image = Properties.Resources.Select;
                add(BtnSelectColumn);
                Dgv.Columns.Add(BtnSelectColumn);
            }

            if (setting.Botones.BtnPreview)
            {
                indexHeader = indexHeader + 1;

                DataGridViewImageColumn BtnPreviewColumn = new();
                BtnPreviewColumn.Name = "Preview";
                BtnPreviewColumn.Image = Properties.Resources.Preview;
                add(BtnPreviewColumn);

                Dgv.Columns.Add(BtnPreviewColumn);
            }

            if (setting.Botones.BtnDownload)
            {

                DataGridViewImageColumn BtnDownloadColumn = new();
                BtnDownloadColumn.Name = "Download";
                BtnDownloadColumn.Image = Properties.Resources.Download;
                add(BtnDownloadColumn);
                Dgv.Columns.Add(BtnDownloadColumn);
            }

            if (setting.Botones.BtnUndo)
            {

                DataGridViewImageColumn BtnUndoColumn = new();
                BtnUndoColumn.Name = "Undo";
                BtnUndoColumn.Image = Properties.Resources.Undo;
                add(BtnUndoColumn);
                Dgv.Columns.Add(BtnUndoColumn);
            }

            if (setting.Botones.BtnUpload)
            {

                DataGridViewImageColumn BtnUploadColumn = new();
                BtnUploadColumn.Name = "Upload";
                BtnUploadColumn.Image = Properties.Resources.Download;
                add(BtnUploadColumn);
                Dgv.Columns.Add(BtnUploadColumn);
            }

            if (setting.Botones.BtnDisarm)
            {

                DataGridViewImageColumn BtnDisarmColumn = new();
                BtnDisarmColumn.Name = "Disarm";
                BtnDisarmColumn.Image = Properties.Resources.Quitar;
                add(BtnDisarmColumn);
                Dgv.Columns.Add(BtnDisarmColumn);
            }
            if (setting.Botones.BtnSetting)
            {

                DataGridViewImageColumn BtnSettingolumn = new();
                BtnSettingolumn.Name = "Setting";
                BtnSettingolumn.Image = Properties.Resources.Setting;
                add(BtnSettingolumn);
                Dgv.Columns.Add(BtnSettingolumn);
            }

            Dgv.CellClick -= Dgv_CellClick;
            Dgv.CellClick += Dgv_CellClick;

            Dgv.CellValueChanged -= Dgv_CellValueChanged;
            Dgv.CellValueChanged += Dgv_CellValueChanged;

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
            // label1.Text = PnHeader.Controls.Count.Text();

            return Dgv;
        }

    }
}

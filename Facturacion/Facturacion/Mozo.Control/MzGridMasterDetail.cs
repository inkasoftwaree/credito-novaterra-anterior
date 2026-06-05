using System.Reflection;

using Mozo.Comun.Helper.Global;

using static Mozo.Control.GridModel;

namespace Mozo.Control
{
    public partial class MzGridMasterDetail : UserControl
    {
        Label LblTitulo;
        TextBox Search;

        Label LblPage;
        Button BtnActualiza;
        public Button BtnFirst;
        public Button BtnPrevius;
        public Button BtnNext;
        public Button BtnLast;
        Label LblRowCount;


        public MzGridMaster? MasterGrid;


        private const int heighHeadMasterGrid = 55;
        private const int heighFooterMasterGrid = 28;

        private int topMasterGrid;
        private int heightMasterGrid;
        private int widthMasterGrid;

        public GridSettingModel? SettingMaster { get; set; }
        //private MzGridMaster? masterDetail;
        public MzGridMasterDetail()
        {
            InitializeComponent();
        }
        private void CreateHeadControl()
        {
            this.Controls.Add(LblTitulo = new()
            {
                Name = "LblTitulo",
                Size = new Size(26, 18),
                AutoSize = true,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point),
                ForeColor = Color.Gray,
                Location = new Point(0, 0)
            });
            LblTitulo.Click += Pepe2;
        }

        public void SetTitle(string title)
        {
            LblTitulo.Text = title;
        }

        //tempoal
        private void Pepe2(object? sender, EventArgs e)
        {
            return;
            LblTitulo.Font = new Font("Verdana", 10, FontStyle.Bold, GraphicsUnit.Point);
            MzGridMaster MzgriMas = (MzGridMaster)this.Controls[5];

            TabControl tabPage = (TabControl)MzgriMas.Controls[2];

            TabPage tabPageLote = (TabPage)tabPage.Controls[0];
            DataGridView dv = (DataGridView)tabPageLote.Controls[0];

            //LblTitulo.Text = "USerControl=>" + this.Width.Text() + "/ DataGridViewMaster=>" + MzgriMas.Width + "/ TabCOntrol=>" + tabPage.Width + "/ TabPage=>" + tabPageLote.Width + "/ Grid=>" + dv.Width;
        }

        private void CreateFooterControl(bool showPagging, bool showRefresh)
        {
            Font font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);

            this.Controls.Add(LblRowCount = new()
            {
                Font = font,
                Name = "LblRowCount",
                Size = new Size(100, 28),
                Text = "0",
                AutoSize = false,
                TextAlign = ContentAlignment.MiddleLeft
            });

            if (showPagging)
            {
                this.Controls.Add(BtnFirst = new()
                {
                    BackgroundImage = Properties.Resources.First,
                    BackgroundImageLayout = ImageLayout.Zoom,
                    Font = Font = font,
                    Margin = new Padding(0),
                    Name = "BtnFirst",
                    Size = new Size(28, 28),
                    TabIndex = 1001
                });
                BtnFirst.Click += OnFirst;

                this.Controls.Add(BtnPrevius = new()
                {
                    BackgroundImage = Properties.Resources.Previus,
                    BackgroundImageLayout = ImageLayout.Zoom,
                    Font = Font = font,
                    Margin = new Padding(0),
                    Name = "BtnPrevius",
                    Size = new Size(28, 28),
                    TabIndex = 1002
                });
                BtnPrevius.Click += OnPrevius;

                this.Controls.Add(BtnNext = new()
                {
                    BackgroundImage = Properties.Resources.Next,
                    BackgroundImageLayout = ImageLayout.Zoom,
                    Font = Font = font,
                    Margin = new Padding(0),
                    Name = "BtnNext",
                    Size = new Size(28, 28),
                    TabIndex = 1003
                });
                BtnNext.Click += OnNext;

                this.Controls.Add(BtnLast = new()
                {
                    BackgroundImage = Properties.Resources.Last,
                    BackgroundImageLayout = ImageLayout.Zoom,
                    Font = Font = font,
                    Margin = new Padding(0),
                    Name = "BtnLast",
                    Size = new Size(28, 28),
                    TabIndex = 1004
                });
                BtnLast.Click += OnLast;

                this.Controls.Add(LblPage = new()
                {
                    Font = font,
                    Name = "LblPage",
                    Size = new Size(120, 28),
                    TextAlign = ContentAlignment.MiddleLeft,
                });
            }

            if (showRefresh)
            {
                this.Controls.Add(BtnActualiza = new()
                {
                    BackgroundImage = Properties.Resources.Refresh,
                    BackgroundImageLayout = ImageLayout.Zoom,
                    Font = Font = font,

                    Margin = new Padding(0),
                    Name = "BtnActualiza",
                    Size = new Size(28, 28),
                    TabIndex = 1000,
                });
                BtnActualiza.Click += OnActualiza;
            }


        }
        public event EventHandler? Actualiza_Click;
        private void OnActualiza(object? sender, EventArgs e)
        {
            if (Actualiza_Click != null) Actualiza_Click(sender, e);
        }

        public event EventHandler? First_Click;
        private void OnFirst(object? sender, EventArgs e)
        {
            if (First_Click != null) First_Click(sender, e);
        }

        public event EventHandler? Previus_Click;
        private void OnPrevius(object? sender, EventArgs e)
        {
            if (Previus_Click != null) Previus_Click(sender, e);
        }

        public event EventHandler? Next_Click;
        private void OnNext(object? sender, EventArgs e)
        {
            if (Next_Click != null) Next_Click(sender, e);
        }

        public event EventHandler? Last_Click;
        private void OnLast(object? sender, EventArgs e)
        {
            if (Last_Click != null) Last_Click(sender, e);
        }


        private void ResizeControl()
        {

            topMasterGrid = 0;
            heightMasterGrid = this.Height;
            widthMasterGrid = this.Width;

            if (SettingMaster.ShowHead == true)
            {
                topMasterGrid = heighHeadMasterGrid;
                heightMasterGrid = heightMasterGrid - heighHeadMasterGrid;
            }

            if (SettingMaster.ShowFooter)
            {
                heightMasterGrid = heightMasterGrid - heighFooterMasterGrid;
            }

            int bottonFooter = this.Height - heighFooterMasterGrid;

            LblRowCount.Location = new Point(0, bottonFooter);
            if (BtnFirst != null)
            {
                int xLblPage = (widthMasterGrid / 2) + (LblPage.Width / 2);
                LblPage.Location = new Point(xLblPage, bottonFooter);


                BtnFirst.Location = new Point(xLblPage - 60, bottonFooter);
                BtnPrevius.Location = new Point(xLblPage - 30, bottonFooter);
                BtnNext.Location = new Point(xLblPage + 60 + 30, bottonFooter);
                BtnLast.Location = new Point(xLblPage + 60 + 30 + 30, bottonFooter);
            }

            if (BtnActualiza != null)
            {
                BtnActualiza.Location = new Point(widthMasterGrid - 28, bottonFooter);
            }

            MasterGrid.Location = new Point(0, topMasterGrid);
            MasterGrid.Size = new Size(widthMasterGrid, heightMasterGrid);

        }

        private void ClearFields()
        {
            this.Controls.Clear();
            MasterGrid = null;
            Refresh();
        }


        public void Setting(MasterDetailSettingModel? masterDetailSetting)
        {
            ClearFields();

            SettingMaster = masterDetailSetting.SettingMaster;
            MasterGrid = new MzGridMaster();
            MasterGrid.Margin = new Padding(0);
            MasterGrid.Name = "MasterGrid";

            if (SettingMaster.ShowHead == true)
            {

                CreateHeadControl();

                GridControl.InsertButton(SettingMaster.ButtonLst, this, this.DeviceDpi);

                if (SettingMaster.ShowSearch)
                {
                    this.Controls.Add(Search = new()
                    {
                        Font = new System.Drawing.Font("Verdana", 10),
                        Size = new Size() { Height = 26, Width = 150 },
                        PlaceholderText = "Buscar",
                        Location = new Point(5, 26),
                        Name = "Search",
                        TabIndex = 0
                    });
                    Search.KeyPress += OnSearch_KeyPress;

                }
                LblTitulo.Text = SettingMaster.Title;
            }
            //GridControl.AddForm(gridSetting.Formulario, PnHeader);

            if (SettingMaster.ShowFooter)
            {
                heightMasterGrid = heightMasterGrid - heighFooterMasterGrid;
                CreateFooterControl(SettingMaster.ShowPagging, SettingMaster.ShowRefresh);
            }

            ResizeControl();
            MasterGrid.Setting(SettingMaster);
            this.Controls.Add(MasterGrid);


            foreach (GridSettingModel item in masterDetailSetting.SettingDetailList)
            {
                //MasterGrid.ChildView.Dock = DockStyle.Fill;
                MasterGrid.ChildView.W = this.Width - MasterGrid.TopLeftHeaderCell.Size.Width - 25;
                MasterGrid.ChildView.Add(item);
            }


        }
        public void Bind<T>(IEnumerable<T> lst)
        {
            SettingMaster.RowsCount = lst.Count();
            if (SettingMaster.RowsCount > 0)
            {
                if (SettingMaster.ShowPagging)
                {
                    if (SettingMaster.RowsCount.Equals(0))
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
                                SettingMaster.RowsCount = (int)Value;
                                SettingMaster.PageCount = (int)Math.Ceiling((decimal)(SettingMaster.RowsCount ?? 0) / (SettingMaster.PageSize ?? 0));
                            }
                        }
                        PropertyInfo? pPageIndex = type.GetProperty("PageIndex");
                        if (pPageIndex != null)
                        {
                            object? Value = pPageIndex.GetValue(Item, null);
                            if (Value != null)
                            {
                                SettingMaster.PageIndex = (int)Value;
                                //setting.PageCount = (int)Math.Ceiling((decimal)(setting.RowsCount ?? 0) / (setting.PageSize ?? 0));
                            }
                        }
                        LblPage.Text = "página " + (SettingMaster.PageIndex + 1) + " de " + SettingMaster.PageCount;


                        BtnFirst.Enabled = SettingMaster.PageIndex - 1 < 0 ? false : true;
                        BtnPrevius.Enabled = SettingMaster.PageIndex - 1 < 0 ? false : true;

                        BtnNext.Enabled = SettingMaster.PageIndex == (SettingMaster.PageCount - 1) ? false : true;
                        BtnLast.Enabled = SettingMaster.PageIndex == (SettingMaster.PageCount - 1) ? false : true;

                        BtnFirst.Tag = 0;
                        BtnPrevius.Tag = SettingMaster.PageIndex - 1;
                        BtnNext.Tag = SettingMaster.PageIndex + 1;
                        BtnLast.Tag = SettingMaster.PageCount - 1;

                    }
                }
            }



            if (SettingMaster.ShowFooter)
            {
                LblRowCount.Text = SettingMaster.RowsCount.Text() + " registro(s).";
            }



            //masterDetail = new MzGridMaster(gridData);
            //this.Controls.Add(masterDetail);
            MasterGrid.Bind(lst);
            //foreach (KeyValuePair<string, string>? item in GridSetting.ChildLst)
            //{
            //    masterDetail.ChildView.Add(item.Value.Key, item.Value.Value);
            //}



        }

        //private void createMasterDetailView(SettingDvModel setting)
        //{
        //    masterDetail = new MzGridMaster(setting);
        //    this.Controls.Add(masterDetail);

        //    //masterDetail.setParentSource(NwindDataSet.Customers.TableName, "CustomerID")
        //    //masterDetail.childView.Add(NwindDataSet.OrderReports.TableName, "Orders")
        //    //masterDetail.childView.Add(NwindDataSet.Invoices.TableName, "Invoices")


        //}



        public event EventHandler? Search_KeyPress;

        public string SearchText
        {
            get
            {
                return Search.Text;
            }
        }
        public void OnSearch_KeyPress(object? sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)13)
            {
                TextBox? Search = (TextBox?)sender;
                if (Search_KeyPress != null) Search_KeyPress(Search.Text, e);
            }
        }
        private void MzGridMasterDetail_Resize(object sender, EventArgs e)
        {
            if (MasterGrid == null) return;
            ResizeControl();
            GridUtil.ResizeColumnGrid(MasterGrid, SettingMaster);
        }
    }

}
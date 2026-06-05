using Logistica.Helper;

using Mozo.Control;
using Mozo.InventarioBusiness;
using Mozo.Model;
using Mozo.Model.Inventario;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Inventario.Articulo.Control
{
    public partial class FrmArticuloSearch : Form
    {
        public int? CoProceso { get; set; }
        public int? CoCompra { get; set; }
        public event EventHandler? SetSelectArticulo;
        public FrmArticuloSearch(int? coProceso, int? coCompra)
        {
            InitializeComponent();
            ControlBox = false;
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            KeyPreview = true;
            ShowInTaskbar = false;
            StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Deactivate += new System.EventHandler(this.FrmArticuloSearch_Deactivate);
            this.KeyDown += new System.Windows.Forms.KeyEventHandler(this.FrmArticuloSearch_KeyDown);
            this.Leave += new System.EventHandler(this.FrmArticuloSearch_Leave);


            CoCompra = coCompra;
            CoProceso = coProceso;
        }

        private void FrmArticuloSearch_Deactivate(object sender, System.EventArgs e) => this.Close();
        private void FrmArticuloSearch_Leave(object sender, System.EventArgs e) => this.Close();
        private void FrmArticuloSearch_KeyDown(object sender, System.Windows.Forms.KeyEventArgs e)
        {
            if (e.KeyData == Keys.Escape)
            {
                this.Close();
            }
        }

        private void GrdArticuloConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.Pagging = false;
            st.ShowSearch = true;
            st.ButtonLst = new List<Button>();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += Articulo_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);



            if (CoProceso == 1)
            {
                st.HeaderLst = new List<HeaderModel> {
                 new HeaderModel() { Title="Nombre", Name= "NoArticuloCompletoCorto", Col=3 },
                 new HeaderModel() { Title="Moneda", Name= "NoMoneda", Col=1 },
                 new HeaderModel() { Title="Precio compra", Name= "SsPrecioCompra", Col=1, TypeData = eGrid.TypeData.Decimal },
                 new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Articulo_Edit_Click },
                 new HeaderModel() {Name = "Select",  TypeControl = eGrid.TypeControl.SelectButton, Event_Click= Articulo_Select_Click }
                };
            }
            else if (CoProceso == 2)
            {

                st.HeaderLst = new List<HeaderModel> {
                 new HeaderModel() { Title="Nombre", Name= "NoArticuloCompletoCorto", Col=3 },
                 new HeaderModel() { Title="Stock", Name= "Inventario.QtUnidadSalida", Col=1, TypeData = eGrid.TypeData.Number },
                 new HeaderModel() { Title="Cantidad", Name= "QtArticulo", Col=1, TypeData = eGrid.TypeData.Number },
                 new HeaderModel() { Title="Precio venta", Name= "SsPrecioCompra", Col=1, TypeControl=eGrid.TypeControl.ComboBox },
                 new HeaderModel() {Name = "Select",  TypeControl = eGrid.TypeControl.SelectButton, Event_Click = Articulo_Select_Click }
                };

            }

            GrdArticulo.Search_KeyPress -= Articulo_Search_KeyPress;
            GrdArticulo.Search_KeyPress += Articulo_Search_KeyPress;

            GrdArticulo.Titulo = "Listado de Productos";
            GrdArticulo.Config(st);

        }
        private void GetAll(string? noInputSearch = null)
        {

            ArticuloBusiness bArticulo = new();

            IEnumerable<ArticuloModel> lst = bArticulo.GetAllByCompra(new ArticuloModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa,
                    //CoSegmentoGrupo = CoSegmentoGrupo.SelectedValue.Text().Num(),
                    //CoSegmento = CoSegmento.SelectedValue.Text().Num(),
                    //CoFamilia = CoFamilia.SelectedValue.Text().Num(),
                    //CoClase = CoClase.SelectedValue.Text().Num(),
                    CoMarca = null,
                    NoInputSearch = noInputSearch,
                    CoCompra = CoCompra,
                    CoArticulo = null
                }
            });

            GrdArticulo.Bind(lst);
            GrdArticulo.Search.Focus();

        }
        private void Articulo_Search_KeyPress(object? sender, EventArgs e) => GetAll((string?)sender);
        private void Articulo_Edit_Click(object? sender, EventArgs e)
        {
            ArticuloModel? model = (ArticuloModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmArticuloGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void Articulo_Select_Click(object? sender, EventArgs e)
        {
            ArticuloModel? model = (ArticuloModel?)sender;
            ArticuloBusiness bArticulo = new();
            bArticulo.Delete(model);
            GetAll();
            MessageBox.Show("Se grabaron los cambios");
        }



        private void RefreshState(object? sender, EventArgs e)
        {
            BaseModel? model = (BaseModel)sender;
            ArticuloBusiness bArticulo = new();
            bArticulo.UpdateState(new ArticuloModel() { CoEmpresa = model.CoEmpresa, CoArticulo = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetAll();
        }

        public void Refresh(object? sender, EventArgs e) => GetAll();
        private void Articulo_Nuevo_Click(object? sender, EventArgs e)
        {
            ArticuloModel model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmArticuloGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }


        //private void FrmArticuloIndex_Load(object sender, EventArgs e)
        //{
        //    ControlLoad.CboTipo(CoSegmentoGrupo, EnuTipo.Inventario.ArticuloGrupoSegmento, ".:Todos:.", false);
        //}

        private void BtnArticuloBusca_Click(object sender, EventArgs e)
        {
            GetAll();
        }

        //private void CoSegmentoGrupo_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    InventarioControl.PopulateSegmento(CoSegmento, CoSegmentoGrupo.SelectedValue.Text().Num());
        //}

        //private void CoSegmento_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    InventarioControl.PopulateFamilia(CoFamilia, CoSegmentoGrupo.SelectedValue.Text().Num(), CoSegmento.SelectedValue.Text().Num());
        //}

        //private void CoFamilia_SelectedIndexChanged(object sender, EventArgs e)
        //{
        //    InventarioControl.PopulateClase(CoClase, CoSegmentoGrupo.SelectedValue.Text().Num(), CoSegmento.SelectedValue.Text().Num(), CoFamilia.SelectedValue.Text().Num());
        //}

        private void BtnArticuloSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

        private void FrmArticuloSearch_Load(object sender, EventArgs e)
        {
            GrdArticuloConfig();
            GetAll();
        }
    }
}

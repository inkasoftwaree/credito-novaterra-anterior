using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.ContabilidadBusiness;
using Mozo.Control;
using Mozo.InventarioBusiness;
using Mozo.Model;
using Mozo.Model.Inventario;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Inventario.Articulo
{
    public partial class FrmArticuloIndex : Form
    {
        public FrmArticuloIndex()
        {
            InitializeComponent();
        }
        private void BtnLast_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnNext_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnPrevius_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnFirst_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void GrdArticuloConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.Pagging = true;
            st.ButtonLst = new List<Button>();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += Articulo_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            GrdArticulo.BtnFirst.Click -= BtnFirst_Click;
            GrdArticulo.BtnFirst.Click += BtnFirst_Click;

            GrdArticulo.BtnPrevius.Click -= BtnPrevius_Click;
            GrdArticulo.BtnPrevius.Click += BtnPrevius_Click;

            GrdArticulo.BtnNext.Click -= BtnNext_Click;
            GrdArticulo.BtnNext.Click += BtnNext_Click;

            GrdArticulo.BtnLast.Click -= BtnLast_Click;
            GrdArticulo.BtnLast.Click += BtnLast_Click;


            st.HeaderLst = new List<HeaderModel> {
                    new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click= Articulo_EstReg_Click },
                    new HeaderModel() { Title="Nombres", Name= "NoArticuloCompletoCortoAndUnidad", Col=3 },
                    new HeaderModel() { Title="Impuesto", Name= "NoImpuestoSigla", Col=1 },
                    new HeaderModel() { Title="Moneda", Name= "NoMoneda", Col=1 },
                    new HeaderModel() { Title="Precio compra", Name= "SsPrecioCompra", Col=1, TypeData = eGrid.TypeData.Decimal },
                     new HeaderModel() { Title="Precio venta min.", Name= "SsPrecioVentaMinimo", Col=1, TypeData = eGrid.TypeData.Decimal },


                    new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=Articulo_Delete_Click },
                    new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=Articulo_Edit_Click },
            };

            GrdArticulo.Titulo = "Listado de Productos";
            GrdArticulo.Config(st);

        }
        private void GetAll(int? pageIndex = 0)
        {

            ArticuloBusiness bArticulo = new();
            TipoCambioBusiness bTipoCambio = new();

            IEnumerable<ArticuloModel> lst = bArticulo.GetAll(new ArticuloModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa,
                    CoSegmentoGrupo = CoSegmentoGrupo.SelectedValue.Text().Num(),
                    CoSegmento = CoSegmento.SelectedValue.Text().Num(),
                    CoFamilia = CoFamilia.SelectedValue.Text().Num(),
                    CoArticuloNorma = null,
                    CoProveedor = null,
                    CoMarca = null,
                    NoInputSearch = NoInputSearch.Text,
                    //PageSize = pageIndex,
                    PageIndex = pageIndex
                }
            });

            GrdArticulo.Bind(lst);

        }

        private void Articulo_Edit_Click(object? sender, EventArgs e)
        {
            ArticuloModel? model = (ArticuloModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmArticuloGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void Articulo_Delete_Click(object? sender, EventArgs e)
        {
            ArticuloModel? model = (ArticuloModel?)sender;
            ArticuloBusiness bArticulo = new();
            bArticulo.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }

        private void Articulo_EstReg_Click(object? sender, EventArgs e)
        {
            ArticuloModel? model = (ArticuloModel?)sender;
            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                CoEstReg = model.CoEstReg,
                Id = model.CoArticulo
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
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


        private void FrmArticuloIndex_Load(object sender, EventArgs e)
        {
            GrdArticuloConfig();
            ControlLoad.CboTipoGeneral(CoEstReg, EnuTipoGeneral.EstadoRegistro_, ".:Todos:.", false);
            ControlLoad.CboTipo(CoSegmentoGrupo, EnuTipo.Inventario.ArticuloGrupoSegmento, ".:Todos:.", false);
        }

        private void BtnArticuloBusca_Click(object sender, EventArgs e)
        {
            GetAll();
        }

        private void CoSegmentoGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            InventarioControl.PopulateSegmento(CoSegmento, CoSegmentoGrupo.SelectedValue.Text().Num());
        }

        private void CoSegmento_SelectedIndexChanged(object sender, EventArgs e)
        {
            InventarioControl.PopulateFamilia(CoFamilia, CoSegmentoGrupo.SelectedValue.Text().Num(), CoSegmento.SelectedValue.Text().Num());
        }

        private void CoFamilia_SelectedIndexChanged(object sender, EventArgs e)
        {
            InventarioControl.PopulateClase(CoClase, CoSegmentoGrupo.SelectedValue.Text().Num(), CoSegmento.SelectedValue.Text().Num(), CoFamilia.SelectedValue.Text().Num());
        }

        private void BtnArticuloSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }
    }
}

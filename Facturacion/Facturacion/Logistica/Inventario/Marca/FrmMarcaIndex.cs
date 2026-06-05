using Logistica.Helper;

using Mozo.Control;
using Mozo.InventarioBusiness;
using Mozo.Model;
using Mozo.Model.Inventario;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Inventario.Marca
{
    public partial class FrmMarcaIndex : Form
    {
        public FrmMarcaIndex()
        {
            InitializeComponent();
        }
        private void BtnLast_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnNext_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnPrevius_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnFirst_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void GrdMarcaConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.Pagging = true;
            st.ButtonLst = new List<Button>();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += Marca_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {
                    new() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click = Marca_EstReg_Click },
                    new() {Title = "Orden", Name = "NuOrden", Col = 1 },
                    new() {Title = "Nombre", Name = "NoMarca", Col = 5 },
                    new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = Marca_Delete_Click },
                    new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Marca_Edit_Click },
            };

            GrdMarca.BtnFirst.Click -= BtnFirst_Click;
            GrdMarca.BtnFirst.Click += BtnFirst_Click;

            GrdMarca.BtnPrevius.Click -= BtnPrevius_Click;
            GrdMarca.BtnPrevius.Click += BtnPrevius_Click;

            GrdMarca.BtnNext.Click -= BtnNext_Click;
            GrdMarca.BtnNext.Click += BtnNext_Click;

            GrdMarca.BtnLast.Click -= BtnLast_Click;
            GrdMarca.BtnLast.Click += BtnLast_Click;

            GrdMarca.Search_KeyPress -= Search_KeyPress;
            GrdMarca.Search_KeyPress += Search_KeyPress;

            GrdMarca.Titulo = "Listado de Marcas";

            GrdMarca.Config(st);
        }
        private void GetAll(int? pageIndex = 0, string? noInputSearch = null)
        {
            MarcaBusiness bMarca = new();
            IEnumerable<MarcaModel> lst = bMarca.GetAll(new MarcaModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                NoInputSearch = noInputSearch,
                PageIndex = pageIndex
            });

            GrdMarca.Bind(lst);
        }

        private void Search_KeyPress(object? sender, EventArgs e) => GetAll(null, (string?)sender);

        private void Marca_Edit_Click(object? sender, EventArgs e)
        {
            MarcaModel? model = (MarcaModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmMarcaGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void Marca_Delete_Click(object? sender, EventArgs e)
        {
            MarcaModel? model = (MarcaModel?)sender;
            MarcaBusiness bMarca = new();
            bMarca.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }

        private void Marca_EstReg_Click(object? sender, EventArgs e)
        {
            MarcaModel? model = (MarcaModel?)sender;
            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                CoEstReg = model.CoEstReg,
                Id = model.CoMarca
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            MarcaBusiness bMarca = new();
            bMarca.UpdateState(new MarcaModel() { CoEmpresa = model.CoEmpresa, CoMarca = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetAll();
        }

        public void Refresh(object? sender, EventArgs e) => GetAll();
        private void Marca_Nuevo_Click(object? sender, EventArgs e)
        {
            MarcaModel model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmMarcaGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }


        private void FrmMarcaIndex_Load(object sender, EventArgs e)
        {
            GrdMarcaConfig(); GetAll();
        }

        private void BtnArticuloBusca_Click(object sender, EventArgs e)
        {
            GetAll();
        }

        private void BtnArticuloSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }
    }
}

using Logistica.Helper;

using Mozo.Control;
using Mozo.InventarioBusiness;
using Mozo.Model;
using Mozo.Model.Inventario;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Inventario.Almacen
{
    public partial class FrmAlmacenIndex : Form
    {
        public FrmAlmacenIndex()
        {
            InitializeComponent();
        }
        private void BtnLast_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnNext_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnPrevius_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnFirst_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void GrdAlmacenConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.Pagging = true;
            st.ButtonLst = new List<Button>();
            st.ShowSearch = false;

            GrdAlmacen.BtnFirst.Click -= BtnFirst_Click;
            GrdAlmacen.BtnFirst.Click += BtnFirst_Click;

            GrdAlmacen.BtnPrevius.Click -= BtnPrevius_Click;
            GrdAlmacen.BtnPrevius.Click += BtnPrevius_Click;

            GrdAlmacen.BtnNext.Click -= BtnNext_Click;
            GrdAlmacen.BtnNext.Click += BtnNext_Click;

            GrdAlmacen.BtnLast.Click -= BtnLast_Click;
            GrdAlmacen.BtnLast.Click += BtnLast_Click;

            Button BtnNuevo = new Button();
            BtnNuevo.Click += Almacen_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {
                    new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click= Almacen_EstReg_Click },
                    new HeaderModel() { Title="Local", Name= "NoLocal", Col=1 },
                    new HeaderModel() { Title="Almacen", Name= "NoAlmacen", Col=1 },
                    new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=Almacen_Delete_Click },
                    new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Almacen_Edit_Click },
            };

            GrdAlmacen.Titulo = "Listado de Almacenes";
            GrdAlmacen.Search_KeyPress -= Search_KeyPress;
            GrdAlmacen.Search_KeyPress += Search_KeyPress;
            GrdAlmacen.Config(st);
        }

        private void GetAll(int? pageIndex = 0, string? noInputSearch = null)
        {
            AlmacenBusiness bAlmacen = new();

            IEnumerable<AlmacenModel> lst = bAlmacen.GetAll(new AlmacenModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa
            });
            GrdAlmacen.Bind(lst);
        }

        private void Search_KeyPress(object? sender, EventArgs e) => GetAll(null, (string?)sender);

        private void Almacen_Edit_Click(object? sender, EventArgs e)
        {
            AlmacenModel? model = (AlmacenModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmAlmacenGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void Almacen_Delete_Click(object? sender, EventArgs e)
        {
            AlmacenModel? model = (AlmacenModel?)sender;
            AlmacenBusiness bAlmacen = new();
            bAlmacen.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }

        private void Almacen_EstReg_Click(object? sender, EventArgs e)
        {
            AlmacenModel? model = (AlmacenModel?)sender;
            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                CoEstReg = model.CoEstReg,
                Id = model.CoAlmacen
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            AlmacenBusiness bAlmacen = new();
            bAlmacen.UpdateState(new AlmacenModel() { CoEmpresa = model.CoEmpresa, CoAlmacen = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetAll();
        }

        public void Refresh(object? sender, EventArgs e) => GetAll();
        private void Almacen_Nuevo_Click(object? sender, EventArgs e)
        {
            AlmacenModel model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmAlmacenGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }


        private void FrmMarcaIndex_Load(object sender, EventArgs e)
        {
            GrdAlmacenConfig();
            GetAll();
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

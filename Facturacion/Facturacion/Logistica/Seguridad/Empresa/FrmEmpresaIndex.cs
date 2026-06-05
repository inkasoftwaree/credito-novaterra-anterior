using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.Model;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Seguridad.Empresa
{
    public partial class FrmEmpresaIndex : Form
    {
        public FrmEmpresaIndex()
        {
            InitializeComponent();
        }
        private void FrmPersonaIndex_Load(object sender, EventArgs e)
        {
            GrdEmpresaConfig();
            GetAll();
        }



        private void GrdEmpresaConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.Pagging = true;
            st.ButtonLst = new List<Button>();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += Empresa_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);
            st.HeaderLst = new List<HeaderModel> {
                    new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click= Empresa_EstReg_Click },
                    new HeaderModel() { Title="Nombres", Name= "NoEmpresa", Col=1 },
                    new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click= Empresa_Delete_Click },
                    new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Empresa_Edit_Click }
                   // new HeaderModel() {Name = "Setting",  TypeControl = eGrid.TypeControl.SettingButton, Event_Click = Empresa_Setting_Click }
            };
            GrdEmpresa.Search_KeyPress -= Empresa_Search_KeyPress;
            GrdEmpresa.Search_KeyPress += Empresa_Search_KeyPress;
            GrdEmpresa.Titulo = "Listado de Empresas";
            GrdEmpresa.Config(st);

        }
        private void GetAll(int? pageIndex = 0, string? noInputSearch = null)
        {

            EmpresaBusiness bEmpresa = new();

            IEnumerable<EmpresaModel> lst = bEmpresa.GetAll(new EmpresaModel()
            {
                NoInputSearch = noInputSearch.Text(),
                PageIndex = pageIndex,
                PageSize = 20
            });


            GrdEmpresa.Bind(lst);
        }

        private void Empresa_Search_KeyPress(object? sender, EventArgs e) => GetAll(0, (string?)sender);

        public void Empresa_Nuevo_Click(object? sender, EventArgs e)
        {
            EmpresaModel model = new();
            model.CoEmpresa = -990000;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmEmpresaGetById frm = new(model);
            frm.Refresh += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        private void Empresa_EstReg_Click(object? sender, EventArgs e)
        {
            EmpresaModel? model = (EmpresaModel?)sender;

            BaseModel Base = new()
            {
                CoEstReg = model.CoEstReg,
                Id = model.CoEmpresa
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            EmpresaBusiness bEmpresa = new();
            bEmpresa.UpdateState(new EmpresaModel() { CoEmpresa = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetAll();
        }

        //private void Empresa_Setting_Click(object? sender, EventArgs e)
        //{
        //    EmpresaModel model = new();
        //    model.CoEmpresa = GlobalWin.Credential.CoEmpresa;           
        //    model.CoEstadoPagina = CoEstadoPagina.Nuevo;

        //    FrmEmpresaGetById frm = new(model);
        //    frm.Refresh += new EventHandler(Refresh);
        //    Formu.Show(frm, this.MdiParent);
        //}

        public void Empresa_Edit_Click(object? sender, EventArgs e)
        {
            EmpresaModel? model = (EmpresaModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmEmpresaGetById frm = new(model);
            frm.Refresh += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void Empresa_Delete_Click(object? sender, EventArgs e)
        {
            EmpresaModel? model = (EmpresaModel?)sender;
            EmpresaBusiness bEmpresa = new();
            bEmpresa.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }
        public void Refresh(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAll();
        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

        private void BtnPersonaBusca_Click(object sender, EventArgs e)
        {
            GetAll();
        }

        private void BtnPersonaSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }
    }
}

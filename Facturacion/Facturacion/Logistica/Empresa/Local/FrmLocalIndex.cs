using Logistica.Helper;

using Mozo.Control;
using Mozo.EmpresaBusiness;

using Mozo.Model;
using Mozo.Model.Empresa;

using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Empresa.Local
{
    public partial class FrmLocalIndex : Form
    {
        public FrmLocalIndex()
        {
            InitializeComponent();
        }
        private void BtnLast_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnNext_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnPrevius_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnFirst_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void GrdLocalConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.Pagging = true;
            st.ButtonLst = new List<Button>();
            st.ShowSearch = false;

            GrdLocal.BtnFirst.Click -= BtnFirst_Click;
            GrdLocal.BtnFirst.Click += BtnFirst_Click;

            GrdLocal.BtnPrevius.Click -= BtnPrevius_Click;
            GrdLocal.BtnPrevius.Click += BtnPrevius_Click;

            GrdLocal.BtnNext.Click -= BtnNext_Click;
            GrdLocal.BtnNext.Click += BtnNext_Click;

            GrdLocal.BtnLast.Click -= BtnLast_Click;
            GrdLocal.BtnLast.Click += BtnLast_Click;



            Button BtnNuevo = new Button();
            BtnNuevo.Click += Local_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {
                    new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click= Local_EstReg_Click },
                    new HeaderModel() { Title="Local", Name= "NoLocal", Col=1 },
                    new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=Local_Delete_Click },
                    new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Local_Edit_Click },
            };


            GrdLocal.Titulo = "Listado de Locales";
            GrdLocal.Search_KeyPress -= Search_KeyPress;
            GrdLocal.Search_KeyPress += Search_KeyPress;

            GrdLocal.Config(st);

        }

        private void GetAll(int? pageIndex = 0, string? noInputSearch = null)
        {
            LocalBusiness bLocal = new();
            IEnumerable<LocalModel> lst = bLocal.GetAll(new LocalModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa
            });
            GrdLocal.Bind(lst);
        }

        private void Search_KeyPress(object? sender, EventArgs e) => GetAll(null, (string?)sender);

        private void Local_Edit_Click(object? sender, EventArgs e)
        {
            LocalModel? model = (LocalModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmLocalGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void Local_Delete_Click(object? sender, EventArgs e)
        {
            LocalModel? model = (LocalModel?)sender;
            LocalBusiness bLocal = new();
            bLocal.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }

        private void Local_EstReg_Click(object? sender, EventArgs e)
        {
            LocalModel? model = (LocalModel?)sender;
            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                CoEstReg = model.CoEstReg,
                Id = model.CoLocal
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            LocalBusiness bLocal = new();
            bLocal.UpdateState(new LocalModel() { CoEmpresa = model.CoEmpresa, CoLocal = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetAll();
        }

        public void Refresh(object? sender, EventArgs e) => GetAll();
        private void Local_Nuevo_Click(object? sender, EventArgs e)
        {
            LocalModel model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmLocalGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }


        private void FrmMarcaIndex_Load(object sender, EventArgs e)
        {
            GrdLocalConfig();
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

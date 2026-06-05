using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.Model;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Seguridad.Perfil
{
    public partial class FrmPerfilIndex : Form
    {
        public FrmPerfilIndex()
        {
            InitializeComponent();
        }

        public void PopulateModulo()
        {
            ModuloBusiness bModulo = new();
            List<ModuloModel> lst = bModulo.GetAllActivoSinArea().ToList();
            lst.Insert(0, new ModuloModel() { NoModulo = ".:Seleccionar:." });
            CoModulo.DisplayMember = "NoModulo";
            CoModulo.ValueMember = "CoModulo";
            CoModulo.DataSource = lst;
            CoModulo.Refresh();
        }


        private void FrmPersonaIndex_Load(object sender, EventArgs e)
        {
            GrdPerfilConfig();
            PopulateModulo();

        }

        private void GrdPerfilConfig()
        {
            SettingDvModel st = new();
            st.ShowSearch = false;

            st.ButtonLst = new List<Button>();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += Perfil_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);



            st.HeaderLst = new List<HeaderModel> {
               new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click = Perfil_EstReg_Click },
               new HeaderModel() { Title="Nombre", Name= "NoPerfil", Col=1  } ,
                  new HeaderModel() { Title="", Name= "NoDefault", Col=0.4  } ,
               new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = Perfil_Delete_Click },
               new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Perfil_Edit_Click }
            };

            GrdPerfil.Titulo = "Listado de perfiles";

            GrdPerfil.Actualiza_Click -= Perfil_Actualiza_Click;
            GrdPerfil.Actualiza_Click += Perfil_Actualiza_Click;
            GrdPerfil.Config(st);
        }
        private void GetAll(int? pageIndex = 0, string? noInputSearch = null)
        {

            if (CoModulo.SelectedValue == null) { this.Warning("Seleccione Módulo"); return; }
            PerfilBusiness bPerfil = new();
            IEnumerable<PerfilModel> lst = bPerfil.GetAll(new PerfilModel()
            {
                CoModulo = CoModulo.SelectedValue.Text().Num()
            });

            GrdPerfil.Bind(lst);
        }

        private void Perfil_Actualiza_Click(object? sender, EventArgs e) => GetAll();

        public void Perfil_Nuevo_Click(object? sender, EventArgs e)
        {
            if (CoModulo.SelectedValue.Text().Num() is null)
            {
                MessageBox.Show("Seleccione el Módulo");
                return;
            }
            PerfilModel model = new();
            model.CoModulo = CoModulo.SelectedValue.Text().Num();
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmPerfilGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        private void Perfil_EstReg_Click(object? sender, EventArgs e)
        {
            PerfilModel? model = (PerfilModel?)sender;

            BaseModel Base = new()
            {
                CoEstReg = model.CoEstReg,
                Id = model.CoPerfil
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            PerfilBusiness bPerfil = new();
            bPerfil.UpdateState(new PerfilModel() { CoModulo = CoModulo.SelectedValue.Text().Num(), CoPerfil = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetAll();
        }



        public void Perfil_Edit_Click(object? sender, EventArgs e)
        {
            PerfilModel? model = (PerfilModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmPerfilGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void Perfil_Delete_Click(object? sender, EventArgs e)
        {
            PerfilModel? model = (PerfilModel?)sender;
            PerfilBusiness bPerfil = new();
            bPerfil.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }
        public void Refresh(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAll();
        }

        private void BtnSale_Click(object sender, EventArgs e) =>
            this.Hide2();

        private void BtnPersonaBusca_Click(object sender, EventArgs e)
        {
            GetAll();
        }

        private void BtnPersonaSale_Click(object sender, EventArgs e) =>
            this.Hide2();






    }
}

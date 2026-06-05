using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Seguridad.ModuloUsuario
{
    public partial class FrmModuloUsuarioGetById : Form
    {
        public ModuloUsuarioModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmModuloUsuarioGetById(ModuloUsuarioModel? model)
        {
            InitializeComponent();
            Model = model;
        }
        private void GetById()
        {
            ModuloUsuarioBusiness bModuloUsuario = new();
            ModuloUsuarioModel? model = bModuloUsuario.GetById(Model);
            if (model != null)
            {
                Model = model;
                CoModulo.SelectedValue = Model.CoModulo;
                PopulatePerfil();
                CoPerfil.SelectedValue = Model.CoPerfil;
                model.FeExpiracion.GetFecha(FeExpiracion);
            }
            else
            {
                FeExpiracion.Value = DateTime.Now.AddDays(30);
            }
        }
        private void FrmModuloUsuarioGetById_Load(object sender, EventArgs e)
        {
            FeExpiracion.Format = DateTimePickerFormat.Custom;
            FeExpiracion.CustomFormat = "dd/MM/yyyy";
            PopulateModulo();
            GetById();

        }

        private void BtnModuloUsuarioGraba_Click(object sender, EventArgs e)
        {
            ModuloUsuarioBusiness bModuloUsuario = new();

            Model.CoModulo = CoModulo.SelectedValue.Text().Num();
            Model.CoPerfil = CoPerfil.SelectedValue.Text().Num();
            Model.FeExpiracion = FeExpiracion.SetFecha();

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoModuloUsuario = bModuloUsuario.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bModuloUsuario.Update(Model);
            }

            if (RefreshPadre != null) RefreshPadre(Model, e);
            this.Success("Se actualizo el registro.");
            this.Hide2();
        }
        public void PopulateModulo()
        {
            EmpresaModuloBusiness bEmpresaModulo = new();
            List<EmpresaModuloModel> lst = bEmpresaModulo.GetAllActivo(new EmpresaModuloModel() { CoEmpresa = Model.CoEmpresa }).ToList();

            lst.Insert(0, new EmpresaModuloModel() { NoModulo = ".:Seleccionar:." });
            CoModulo.DisplayMember = "NoModulo";
            CoModulo.ValueMember = "CoModulo";
            CoModulo.DataSource = lst;
            CoModulo.Refresh();
        }

        public void PopulatePerfil()
        {
            PerfilBusiness bPerfil = new();
            List<PerfilModel> lst = bPerfil.GetAllActivo(new PerfilModel() { CoModulo = CoModulo.SelectedValue.Text().Num() }).ToList();
            lst.Insert(0, new PerfilModel() { NoPerfil = ".:Seleccionar:." });
            CoPerfil.DisplayMember = "NoPerfil";
            CoPerfil.ValueMember = "CoPerfil";
            CoPerfil.DataSource = lst;
            CoPerfil.Refresh();
        }
        private void BtnModuloUsuarioSale_Click(object sender, EventArgs e) =>
            this.Hide2();

        private void CoModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulatePerfil();
        }
    }
}

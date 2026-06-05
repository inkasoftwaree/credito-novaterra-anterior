using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.EmpresaBusiness;
using Mozo.Model.ConfigModule;
using Mozo.Model.Empresa;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

namespace Logistica.Seguridad.ConfigModulo
{
    public partial class FrmFacturacionConfig : Form
    {
        public ModuloUsuarioModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmFacturacionConfig(ModuloUsuarioModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            ModuloUsuarioBusiness bModuloUsuario = new();
            Model = bModuloUsuario.GetById(Model);
            if (Model.TxConfiguracion.NoNulo())
            {
                FacturacionConfigModel config = Model.TxConfiguracion.Deserializa<FacturacionConfigModel>();
                CoLocal.SelectedValue = config.CoLocal;
            }

        }

        public void PopulateLocal()
        {
            LocalBusiness bLocal = new();
            List<LocalModel> lst = bLocal.GetAllActivo(new LocalModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();
            lst.Insert(0, new LocalModel() { NoLocal = ".:Seleccionar:." });
            CoLocal.DisplayMember = "NoLocal";
            CoLocal.ValueMember = "CoLocal";
            CoLocal.DataSource = lst;
            CoLocal.Refresh();
        }

        private void FrmFacturacionConfig_Load(object sender, EventArgs e)
        {
            PopulateLocal();
            GetById();
        }

        private void BtnModuloUsuarioGraba_Click(object sender, EventArgs e)
        {
            ModuloUsuarioBusiness bModuloUsuario = new();
            FacturacionConfigModel model = new();
            model.CoLocal = CoLocal.SelectedValue.Text().Num();
            Model.TxConfiguracion = model.Serializa();
            bModuloUsuario.UpdateConfiguracion(Model);
            this.Success("Se actualizo el registro.");
            this.Hide2();
        }

        private void BtnModuloUsuarioSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }
    }
}

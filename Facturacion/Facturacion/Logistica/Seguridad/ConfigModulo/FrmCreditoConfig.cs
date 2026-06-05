using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.ConfigModule;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;
using Mozo.SeguridadBusiness;

namespace Logistica.Seguridad.ConfigModulo
{
    public partial class FrmCreditoConfig : Form
    {
        public ModuloUsuarioModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmCreditoConfig(ModuloUsuarioModel? model)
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
                CreditoConfigModel config = Model.TxConfiguracion.Deserializa<CreditoConfigModel>();
                CoProyecto.SelectedValue = config.CoProyecto;
            }

        }
        public void PopulateProyecto()
        {
            ProyectoBusiness bProyecto = new();
            List<ProyectoModel> Lst = bProyecto.GetAllActive(new ProyectoModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();
            Lst = Lst.OrderBy(x => x.CoProyecto).ToList();
            Lst.Insert(0, new ProyectoModel() { NoProyecto = ".:Seleccionar:." });
            CoProyecto.DisplayMember = "NoProyecto";
            CoProyecto.ValueMember = "CoProyecto";
            CoProyecto.DataSource = Lst;
            CoProyecto.Refresh();
        }

        private void FrmFacturacionConfig_Load(object sender, EventArgs e)
        {
            PopulateProyecto();
            GetById();
        }

        private void BtnModuloUsuarioGraba_Click(object sender, EventArgs e)
        {
            ModuloUsuarioBusiness bModuloUsuario = new();
            CreditoConfigModel model = new();
            model.CoProyecto = CoProyecto.SelectedValue.Text().Num();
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

using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model;

namespace Logistica.Maestro.TelCor
{
    public partial class FrmTelCorGetById : Form
    {
        TelCorModel? Model { get; set; }
        public event EventHandler Refresh;
        public FrmTelCorGetById(TelCorModel? model)
        {
            InitializeComponent();
            Model = model;

            ControlLoad.CboTipoGeneral(CoTipo, EnuTipoGeneral.Maestro.TipoTelCor);
            LblCoClasificacion.Text = Model.CoClasificacion == 1 ? "Teléfono movil:" : (Model.CoClasificacion == 2 ? "Email eléctronico:" : "Teléfono fijo:");
        }


        private void GetById()
        {
            FlWhatsapp.Visible = false;
            FlTelegram.Visible = false;
            TelCorBusiness bTelCor = new();
            TelCorModel model = bTelCor.GetById(Model);
            if (model != null)
            {
                Model = model;
                CoTipo.SelectedValue = model.CoTipo;
                NoTelCor.Text = model.NoTelCor;
                FlWhatsapp.Checked = model.FlWhatsapp == 1 ? true : false;
                FlTelegram.Checked = model.FlTelegram == 1 ? true : false;
            }
            else
            {
            }

            if (Model.CoClasificacion == 1 || Model.CoClasificacion == 3)
            {
                FlWhatsapp.Visible = true;
                FlTelegram.Visible = true;
            }

        }

        private void BtnSale_Click(object sender, EventArgs e) => this.Hide2();


        private void BtnGraba_Click(object sender, EventArgs e)
        {
            TelCorBusiness bTelCor = new();
            Model.CoTipo = CoTipo.SelectedValue.Text().Num();
            Model.NoTelCor = NoTelCor.Text;

            Model.FlWhatsapp = FlWhatsapp.Checked == true ? 1 : 0;
            Model.FlTelegram = FlTelegram.Checked == true ? 1 : 0;

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                Model.CoTelCor = bTelCor.Insert(Model);
            }
            else if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Edicion)
            {
                bTelCor.Update(Model);
            }
            Refresh(Model, null);
            this.Success("Se grabo el regisro.");
            this.Hide2();
        }

        private void FrmTelCorGetById_Load(object sender, EventArgs e)
        {
            GetById();
        }
    }
}

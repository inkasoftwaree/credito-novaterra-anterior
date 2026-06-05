using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Rrhh;
using Mozo.Mozo.RrhhBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Rrhh.Contrato
{
    public partial class FrmContratoGetById : Form
    {
        public ContratoModel? Model { get; set; }
        public event EventHandler? Refresh;
        public FrmContratoGetById(ContratoModel? model)
        {
            InitializeComponent();
            Model = model;

        }
        private void GetById()
        {
            ContratoBusiness bContrato = new();
            ContratoModel model = bContrato.GetById(Model);
            if (model != null)
            {
                Model = model;
                CoPerfil.SelVal(model.CoPerfil);
                model.FeContrato.GetFecha(FeContrato);
                model.FeInicio.GetFecha(FeInicio);
                model.FeFinal.GetFecha(FeFinal);
                SsMontoBruto.Text = model.SsMontoBruto.NumFormatExcel(0).Text();


                FlComisionistaVenta.Checked = model.FlComisionistaVenta == 1 ? true : false;
                GrpComision.Visible = FlComisionistaVenta.Checked;

                SsMonto1.Text = model.SsMonto1.NumFormatExcel(0).Text();
                SsMonto2.Text = model.SsMonto2.NumFormatExcel(0).Text();
                TxDescripcion.Text = model.TxDescripcion;
            }
            else
            {

            }
        }
        private void BtnLoteGraba_Click(object sender, EventArgs e)
        {
            ContratoBusiness bContrato = new();

            Model.CoPerfil = CoPerfil.SelectedValue.Text().Num();
            Model.FeContrato = FeContrato.SetFecha();
            Model.FeInicio = FeInicio.SetFecha();
            Model.FeFinal = FeFinal.SetFecha();
            Model.SsMontoBruto = SsMontoBruto.Text.Deci();

            Model.TxDescripcion = TxDescripcion.Text;

            Model.FlComisionistaVenta = FlComisionistaVenta.Checked ? 1 : 0;
            Model.SsMonto1 = SsMonto1.Text.Deci();
            Model.SsMonto2 = SsMonto2.Text.Deci();

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoContrato = bContrato.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bContrato.Update(Model);
            }

            Refresh(Model, null);
            this.Success("Se actualizo el registro.");
            this.Hide2();

        }

        private void BtnLoteSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

        private void FrmLoteGetById_Load(object sender, EventArgs e)
        {
            SsMontoBruto.KeyPress += Numeric.ValidateDecimal;
            SsMonto1.KeyPress += Numeric.ValidateDecimal;
            SsMonto2.KeyPress += Numeric.ValidateDecimal;

            FeContrato.Format = DateTimePickerFormat.Custom;
            FeContrato.CustomFormat = "dd/MM/yyyy";

            FeInicio.Format = DateTimePickerFormat.Custom;
            FeInicio.CustomFormat = "dd/MM/yyyy";

            FeFinal.Format = DateTimePickerFormat.Custom;
            FeFinal.CustomFormat = "dd/MM/yyyy";

            ControlLoad.CboTipo(CoPerfil, EnuTipo.Rrhh.PerfilPuesto, ".:Seleccionar:.");
            GrpComision.Visible = false;
            GetById();
        }

        private void FlComisionistaVenta_CheckedChanged(object sender, EventArgs e) => GrpComision.Visible = FlComisionistaVenta.Checked;

    }
}

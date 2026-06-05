using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Credito.Comision
{
    public partial class FrmComisionGetById : Form
    {
        public ComisionModel? Model { get; set; }
        public event EventHandler? Refresh;
        public FrmComisionGetById(ComisionModel? model)
        {
            InitializeComponent();
            Model = model;

        }
        private void GetById()
        {
            ComisionBusiness bComision = new();
            ComisionModel model = bComision.GetById(Model);
            if (model != null)
            {
                Model = model;
                model.FePago.GetFecha(FePago);
                SsMonto.Text = model.SsMonto.NumFormatExcel(0).Text();
                TxDescripcion.Text = model.TxDescripcion;
            }
            else
            {

            }
        }
        private void BtnLoteGraba_Click(object sender, EventArgs e)
        {
            ComisionBusiness bComision = new();

            if (FePago.Checked)
            {
                Model.FlPagado = 1;
                Model.FePago = FePago.SetFecha();
            }
            else
            {
                Model.FlPagado = 0;
                Model.FePago = null;
            }

            Model.SsMonto = SsMonto.Text.Deci();
            Model.TxDescripcion = TxDescripcion.Text;

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoComision = bComision.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bComision.Update(Model);
            }

            ///MessageBox.Show("Se grabaron los cambios");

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
            SsMonto.KeyPress += Numeric.ValidateDecimal;
            FePago.Format = DateTimePickerFormat.Custom;
            FePago.CustomFormat = "dd/MM/yyyy";
            FePago.Checked = false;
            GetById();
        }

    }
}

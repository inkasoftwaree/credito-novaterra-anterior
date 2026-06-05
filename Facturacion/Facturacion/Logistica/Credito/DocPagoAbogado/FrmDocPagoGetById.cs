using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Credito.DocPagoAbogado
{
    public partial class FrmDocPagoGetById : Form
    {
        public DocPagoModel? Model { get; set; }

        public event EventHandler? eRefresh;
        public FrmDocPagoGetById(DocPagoModel? model)
        {
            InitializeComponent();
            this.Load += FrmDocPagoGetById_Load;
            this.BtnDocPagoGraba.Click += this.BtnDocPagoGraba_Click;
            this.BtnDocPagoSale.Click += BtnDocPagoSale_Click;
            Model = model;
        }



        private void BtnDocPagoSale_Click(object sender, EventArgs e) { this.Hide(); this.Dispose(); }

        public void GetById()
        {
            DocPagoBusiness bDocPago = new();
            DocPagoModel model = bDocPago.GetById(Model);
            if (model != null)
            {
                Model = model;

                CoMedioPago.SelectedValue = Model.CoMedioPago;
                Model.FeOperacion.GetFecha(FeOperacion);

                CoBanco.SelectedValue = Model.CoBanco;
                NuOperacion.Text = Model.NuOperacion;
                NuOperacion2.Text = Model.NuOperacion2;
                SsMontoDocPago.Text = Model.SsMonto.NumFormatExcel(2);

                TxDescripcionDocPago.Text = Model.TxDescripcion;
            }
            else
            {
                FeOperacion.Value = DateTime.Now;///.ToString("yyyyMMdd")

                //Model.FeOperacion = DateTime.Now.ToString("yyyyMMdd");

            }
        }

        private void BtnDocPagoGraba_Click(object sender, EventArgs e)
        {
            DocPagoBusiness bDocPago = new();

            Model.CoMedioPago = CoMedioPago.SelectedValue.Text().Num();
            Model.FeOperacion = FeOperacion.SetFecha();

            Model.CoBanco = CoBanco.SelectedValue.Text().Num();
            Model.NuOperacion = NuOperacion.Text;
            Model.NuOperacion2 = NuOperacion2.Text;
            Model.SsMonto = SsMontoDocPago.Text.Deci();

            Model.TxDescripcion = TxDescripcionDocPago.Text;

            if (!Formu.IsModelValid(Model)) { return; }

            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoDocPago = bDocPago.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                Model.CoDocPago = bDocPago.Update(Model);
            }

            if (Model.CoDocPago == -1)
            {
                MessageBox.Show("Operación ya existe");
                return;
            }

            if (eRefresh != null)
            {
                eRefresh(Modal, e);
            }

            this.Success("Se actualizo el registro.");
            this.Hide2();
        }

        private void FrmDocPagoGetById_Load(object sender, EventArgs e)
        {
            SsMontoDocPago.KeyPress += Numeric.ValidateDecimal;
            ControlLoad.CboTipoGeneral(CoMedioPago, EnuTipoGeneral.Contabilidad.MedioPago_);
            ControlLoad.CboTipo(CoBanco, EnuTipo.Contabilidad.Banco);

            CoMedioPago.Enabled = false;

            FeOperacion.Format = DateTimePickerFormat.Custom;
            FeOperacion.CustomFormat = "dd/MM/yyyy";
            FeOperacion.MaxDate = DateTime.Today.AddDays(1);
            GetById();
        }


    }
}

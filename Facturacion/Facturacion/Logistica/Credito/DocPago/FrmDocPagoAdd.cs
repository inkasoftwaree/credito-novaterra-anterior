using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuTipoGeneral.Contabilidad;

namespace Logistica.Credito.DocPago
{
    public partial class FrmDocPagoAdd : Form
    {
        private DocPagoModel? Model { get; set; }

        public event EventHandler? Refresh;
        private void PopulateDocPago()
        {
            DocPagoBusiness bDocPago = new();
            List<DocPagoModel> lst = bDocPago.GetAllByCreditoSinUso(new DocPagoModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoCreditoRef = Model.CoCreditoRef,
            }).ToList();
            lst = lst.OrderBy(x => x.CoProyecto).ToList();

            lst.Insert(0, new DocPagoModel() { });
            CoDocPago.DisplayMember = "NoDocPagoMonoSpace";
            CoDocPago.ValueMember = "CoDocPago";
            CoDocPago.DataSource = lst;
            CoDocPago.Refresh();
        }
        public FrmDocPagoAdd(DocPagoModel model)
        {
            InitializeComponent();
            Model = model;

        }

        private void FrmDocPagoAdd_Load(object sender, EventArgs e)
        {
            PopulateDocPago();
        }

        private void CoDocPago_SelectedIndexChanged(object sender, EventArgs e)
        {
            DocPagoModel? itemSelect = CoDocPago.SelectedItem as DocPagoModel;
            if (itemSelect.CoDocPago == null) return;
            DocPagoBusiness bDocPago = new();
            CuotaVentaBusiness bCuotaDocPago = new();
            DocPagoModel? model = bDocPago.GetById(itemSelect);
            if (model == null)
            {

                "Comprobante no encontrado".showInformation();

                //SsMontoDisponible.Text = null;

            }
            else
            {
                Model = model;
            }
        }

        private void BtnDocPagoGraba_Click(object sender, EventArgs e)
        {
            DocPagoModel itemSelect = CoDocPago.SelectedItem as DocPagoModel;
            if (itemSelect.CoDocPago == null) return;
            if (itemSelect == null)
            {
                MessageBox.Show("Seleccione el Comprobante de Pago"); return;
            }

            if (Model == null)
            {
                MessageBox.Show("Seleccione el Comprobante de Pago"); return;
            }

            Refresh(Model, null);
            this.Hide();
        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Dispose();
        }
       

    }
}

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Urbano;
using Mozo.UrbanoBusiness;
using Recaudacion.Helper;
using System.Data;
using System.Windows.Forms;

namespace Recaudacion
{
    public partial class FrmPagoNuevo : Form
    {
        public event EventHandler SetPago;
        public int? CoCredito { get; set; }
        public int? CoDocPago { get; set; }
        public FrmPagoNuevo(int? coCredito, int? coDocPago)
        {
            InitializeComponent();
            CoCredito = coCredito;
            CoDocPago = coDocPago;
        }
        

        private void GetById()
        {
            ControlLoad.CboTipo(CboBanco, EnuTipo.Contabilidad.Banco.CoGrupo, ".:Seleccionar:.");
            ControlLoad.CboTipoGeneral(CboTipoPago, EnuTipoGeneral.Urbano.TipoPagoDocumento, ".:Seleccionar:.");
            ControlLoad.CboTipoGeneral(CboCoEstReg, EnuTipoGeneral.Urbano.EstadoPago, ".:Seleccionar:.");

            DocPagoBusiness docPagoBusiness = new();
            DocPagoModel? DocPago = null;

            DateTime FeOperacion = DateTime.Now;
            DateTime FeDocumento = DateTime.Now;
            DateTime FeDocumentoCredito = DateTime.Now;

            DtpFeOperacion.Format = DateTimePickerFormat.Custom;
            DtpFeOperacion.CustomFormat = "dd/MM/yyyy";
            DtpFeOperacion.MaxDate = DateTime.Today;


            DtpFeDocumento.Format = DateTimePickerFormat.Custom;
            DtpFeDocumento.CustomFormat = "dd/MM/yyyy";

            DtpFeDocumentoCredito.Format = DateTimePickerFormat.Custom;
            DtpFeDocumentoCredito.CustomFormat = "dd/MM/yyyy";

            GrbBoleta.Visible = false;


            if (CoDocPago > 0)
            {

                DocPago = docPagoBusiness.GetById(new DocPagoModel() { CoCredito = CoCredito, CoDocPago = CoDocPago });

                CboTipoPago.SelectedValue = DocPago.CoTipoPago;
                TxtNuPagoInicial.Text = DocPago.NuPagoInicial.Text();
                TxtNuPagoFinal.Text = DocPago.NuPagoFinal.Text();

                if (DocPago.FeOperacion.NoNulo())
                {
                    if (DocPago.FeOperacion.Length == 8)
                    {
                        int year = DocPago.FeOperacion.Substring(0, 4).Num() ?? 0;
                        int month = DocPago.FeOperacion.Substring(4, 2).Num() ?? 0;
                        int day = DocPago.FeOperacion.Substring(6, 2).Num() ?? 0;

                        FeOperacion = new DateTime(year, month, day);
                    }
                }

                if (DocPago.FeDocumento.NoNulo())
                {
                    if (DocPago.FeDocumento.Length == 8)
                    {
                        int year = DocPago.FeDocumento.Substring(0, 4).Num() ?? 0;
                        int month = DocPago.FeDocumento.Substring(4, 2).Num() ?? 0;
                        int day = DocPago.FeDocumento.Substring(6, 2).Num() ?? 0;

                        FeDocumento = new DateTime(year, month, day);
                    }
                }

                DtpFeOperacion.Value = FeOperacion;
                DtpFeDocumento.Value = FeDocumento;

                CboBanco.SelectedValue = DocPago.CoBanco;

                TxtNuOperacion.Text = DocPago.NuOperacion;


                TxtNuDocumento.Text = DocPago.NuDocumento;

                if (DocPago.NuDocumentoCredito.NoNulo())
                {
                    if (DocPago.FeDocumentoCredito.NoNulo())
                    {
                        if (DocPago.FeDocumentoCredito.Length == 8)
                        {
                            int year = DocPago.FeDocumentoCredito.Substring(0, 4).Num() ?? 0;
                            int month = DocPago.FeDocumentoCredito.Substring(4, 2).Num() ?? 0;
                            int day = DocPago.FeDocumentoCredito.Substring(6, 2).Num() ?? 0;

                            FeDocumentoCredito = new DateTime(year, month, day);
                        }
                    }
                    TxtNuDocumentoCredito.Text = DocPago.NuDocumentoCredito;
                    DtpFeDocumentoCredito.Value = FeDocumentoCredito;
                    GrbBoleta.Visible = true;
                }
                else
                {
                    GrbBoleta.Visible = false;
                }

                TxtSsMonto.Text = DocPago.SsMonto.NumFormatExcel().Text();
                TxtDescripcion.Text = DocPago.TxDescripcion;
                CboCoEstReg.SelectedValue = DocPago.CoEstReg;
            }
            else
            {
            }

        }

        private void FrmPagoNuevo_Load(object sender, EventArgs e)
        {
            GetById();
        }

        private void BtnGraba_Click(object sender, EventArgs e)
        {

            DocPagoBusiness bDocPagoBusiness = new();
            DocPagoModel DocPago = new();

            DocPago.CoProyecto = EnuCommon.PROYECTO_DEFAULT;
            DocPago.CoCredito = CoCredito;
            DocPago.CoDocPago = CoDocPago;

            // CboVendedor.SelectedValue = Credito.CoVendedor;

            DocPago.FeOperacion = DtpFeOperacion.Value.ToString("yyyyMMdd");
            DocPago.CoBanco = CboBanco.SelectedValue.Text().Num();
            DocPago.NuOperacion = TxtNuOperacion.Text;
            DocPago.SsMonto = TxtSsMonto.Text.Deci();

            DocPago.FeDocumento = DtpFeDocumento.Value.ToString("yyyyMMdd");
            DocPago.NuDocumento = TxtNuDocumento.Text;
            DocPago.NuDocumentoCredito = TxtNuDocumentoCredito.Text;
            DocPago.FeDocumentoCredito = DtpFeDocumentoCredito.Value.ToString("yyyyMMdd");
            DocPago.TxDescripcion = TxtDescripcion.Text;

            DocPago.CoDocumentoTributario = 3;//BOleta

            DocPago.CoDocPago = CoDocPago;
            DocPago.CoTipoPago = CboTipoPago.SelectedValue.Text().Num();
            DocPago.NuPagoInicial = TxtNuPagoInicial.Text.Num() ?? 0;
            DocPago.NuPagoFinal = TxtNuPagoFinal.Text.Num() ?? 0;
            DocPago.CoEstReg = CboCoEstReg.SelectedValue.Text().Num();

            if (DocPago.NuPagoInicial > 0 && DocPago.NuPagoFinal == 0)
            {
                DocPago.NuPagoFinal = DocPago.NuPagoInicial;
            }
            else if (DocPago.NuPagoInicial == 0 && DocPago.NuPagoFinal > 0)
            {
                DocPago.NuPagoInicial =  0;
                DocPago.NuPagoFinal = 0;
            }

            if (DocPago.FeOperacion is null)
            {
                MessageBox.Show("Ingrese fecha operación");
                return;
            }

            if (DocPago.CoBanco is null || DocPago.CoBanco < 0)
            {
                MessageBox.Show("Seleccione el Banco");
                return;
            }

            if (DocPago.NuOperacion is null)
            {
                MessageBox.Show("Ingrese la Operación");
                return;
            }


            if (DocPago.SsMonto is null || DocPago.SsMonto < 0)
            {
                MessageBox.Show("Ingrese el monto");
                return;
            }

            if (DocPago.CoEstReg is null || DocPago.CoEstReg < 0)
            {
                MessageBox.Show("Seleccione el estado del registro");
                return;
            }

            DocPagoModel tmp = bDocPagoBusiness.GetByOperacion(DocPago);

            if (tmp != null)
            {
                if (tmp.CoDocPago == CoDocPago)
                {

                }
                else
                {
                    MessageBox.Show("Operación ya existe");
                    return;
                }
            }


            if (DocPago.CoDocPago > 0)
            {
                bDocPagoBusiness.Update(DocPago);
            }
            else
            {
                DocPago.CoDocPago = bDocPagoBusiness.Insert(DocPago);
                CoDocPago = DocPago.CoDocPago;
            }


            SetPago(null, null);
            this.Hide();
            MessageBox.Show("Se grabo el registro");
        }

        private void BtbSale_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void TxtNuSubOperacion_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtSsMonto_TextChanged(object sender, EventArgs e)
        {

        }

        private void TxtSsMonto_KeyPress(object sender, KeyPressEventArgs e)
        {
            Numeric.ValidateDecimal(sender, e);
        }

        private void TxtNuTipoPago_KeyPress(object sender, KeyPressEventArgs e)
        {
            Numeric.ValidateDecimal(sender, e);
        }

        private void BtnDocTipoPagoNew_Click(object sender, EventArgs e)
        {
            FrmDocTipoPagoNew frmDocTipoPagoNew = new();
            //frmSearchPersona.MdiParent = ActiveForm;
            frmDocTipoPagoNew.StartPosition = FormStartPosition.CenterScreen;
            frmDocTipoPagoNew.SeTipoPago += new EventHandler(this.SeTipoPago);
            frmDocTipoPagoNew.Show(this.MdiParent);
        }

        public void SeTipoPago(object sender, EventArgs e)
        {
            DocTipoPagoModel? DocTipoPago = sender as DocTipoPagoModel;
            DocTipoPagoBusiness bDocTipoPago = new DocTipoPagoBusiness();
            DocTipoPago.CoDocPago = CoDocPago;
            bDocTipoPago.Insert(DocTipoPago);
        }





        private void TxtNuTipoPago_TextChanged(object sender, EventArgs e)
        {

        }

        private void ChkBoletaCredito_CheckedChanged(object sender, EventArgs e)
        {
            GrbBoleta.Visible = ChkBoletaCredito.Checked;
        }
    }
}

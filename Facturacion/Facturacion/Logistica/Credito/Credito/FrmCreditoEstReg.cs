using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

namespace Logistica.Credito.Credito
{
    public partial class FrmCreditoEstReg : Form
    {
        public CreditoModel Model { get; set; }
        public event EventHandler? Refresh;

        public FrmCreditoEstReg(CreditoModel model)
        {
            InitializeComponent();
            Model = model;
        }

        private void FrmVentaEstReg_Load(object sender, EventArgs e)
        {
            ControlLoad.CboTipoGeneral(CoEstReg, EnuTipoGeneral.EstadoRegistro_);
            ControlLoad.CboTipoGeneral(CoMotivoAnulacion, EnuTipoGeneral.Urbano.MotivoAnulacionCredito_, ".:Seleccionar:.");
            CoEstReg.SelectedValue = Model.CoEstReg;
            CoMotivoAnulacion.SelectedValue = Model.CoMotivoAnulacion ?? 0;
        }

        private void CoEstReg_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (CoEstReg.SelectedValue.Text().Num() == 1)
            {
                LblCoMotivoAnulacion.Visible = false;
                CoMotivoAnulacion.Visible = false;
            }
            else
            {
                LblCoMotivoAnulacion.Visible = true;
                CoMotivoAnulacion.Visible = true;
            }
        }

        private void BtnDocPagoGraba_Click(object sender, EventArgs e)
        {
            LoteBusiness bLote = new();




            if (CoEstReg.SelectedValue.Text().Num() == 0)
            {
                if (CoMotivoAnulacion.SelectedValue == null)
                {
                    this.Warning("Por favor, seleccione el motivo de la Anulación"); return;
                }
            }
            else
            {
                LoteModel Lote = bLote.GetById(new LoteModel() { CoEmpresa = Model.CoEmpresa, CoLote = Model.Lote.CoLote });
                if (Lote != null)
                {
                    if (Lote.CoCredito != null)
                    {
                        if (Lote.CoCredito != Model.CoCredito)
                        {
                            this.Info("Ya existe un Crédito activo con el lote de este Crédito anulado"); return;

                        }
                    }
                }
            }

            CreditoBusiness bCredito = new();

            Model.CoEstReg = CoEstReg.SelectedValue.Text().Num();
            Model.CoMotivoAnulacion = CoMotivoAnulacion.SelectedValue.Text().Num();

            if (Model.CoEstReg == 1)
            {
                Model.CoMotivoAnulacion = null;
            }

            bCredito.UpdateState(Model);

            MessageBox.Show("Se grabaron los cambios");
            Refresh(Model, null);
            this.Hide();
        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}

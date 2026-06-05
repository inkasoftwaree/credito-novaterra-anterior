using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Urbano;
using Recaudacion.Helper;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Recaudacion
{
    public partial class FrmDocTipoPagoNew : Form
    {
        public event EventHandler SeTipoPago;
        public FrmDocTipoPagoNew()
        {
            InitializeComponent();
        }

        private void FrmDocTipoPagoNew_Load(object sender, EventArgs e)
        {
            this.ActiveControl = CboTipoPago;
            LoadTipoPago();
        }

        private void BtnDocTipoPagoNew_Click(object sender, EventArgs e)
        {


            DocTipoPagoModel? DocTipoPago = new();
            DocTipoPago.CoTipoPago = CboTipoPago.SelectedValue.Text().Num();
            DocTipoPago.NuTipoPago = TxtNuTipoPago.Text.Num();
                if (SeTipoPago != null)
                {
                SeTipoPago(DocTipoPago, null);
                }

                //CoCliente.Text = Persona.CoPersona.Text();
                this.Hide();
           
        }

        private void LoadTipoPago()
        {
            TipoGeneralBusiness tipoBusiness = new();
            List<TipoGeneralModel> TipoPagoLst = tipoBusiness.GetAllActive(new TipoGeneralModel() { CoGrupo = EnuTipoGeneral.Urbano.TipoPagoDocumento });
            TipoPagoLst = TipoPagoLst.OrderBy(x => x.NuOrden).ToList();
            TipoPagoLst.Insert(0, new TipoGeneralModel() { NoTipo = ".:Seleccionar:." });
            CboTipoPago.DisplayMember = "NoTipo";
            CboTipoPago.ValueMember = "CoTipo";
            CboTipoPago.DataSource = TipoPagoLst;
            CboTipoPago.Refresh();
        }

        private void TxtNuTipoPago_KeyPress(object sender, KeyPressEventArgs e)
        {
            Numeric.ValidateDecimal(sender, e);
        }
    }
}

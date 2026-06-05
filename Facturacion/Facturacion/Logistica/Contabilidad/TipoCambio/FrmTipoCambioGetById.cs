using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.ContabilidadBusiness;
using Mozo.Model.Contabilidad;

using static Mozo.Comun.Helper.Enu.EnuCommon;


namespace Logistica.Contabilidad.TipoCambio
{
    public partial class FrmTipoCambioGetById : Form
    {
        public TipoCambioModel? Model { get; set; }


        public event EventHandler? eRefresh;
        public FrmTipoCambioGetById(TipoCambioModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        private void FrmTipoGetById_Load(object sender, EventArgs e)
        {
            FeTipoCambio.Format = DateTimePickerFormat.Custom;
            FeTipoCambio.CustomFormat = "dd/MM/yyyy";
            //DtpFeInicial.MaxDate = DateTime.Today;
            //DtpFeInicial.Checked = false;
            //DtpFeInicial.Visible = false;

            SsTipoCambioCompra.KeyPress += Numeric.ValidateDecimal;
            SsTipoCambioVenta.KeyPress += Numeric.ValidateDecimal;
            GetById();
        }
        private void GetById()
        {


            TipoCambioBusiness bTipoCambio = new();
            TipoCambioModel? model = bTipoCambio.GetById(Model);
            if (model != null)
            {
                Model = model;
                //Model.FeTipoCambio = FeTipoCambio.SetFecha();
                Model.FeTipoCambio.GetFecha(FeTipoCambio);
                SsTipoCambioCompra.Text = Model.SsTipoCambioCompra.NumFormatExcel();
                SsTipoCambioVenta.Text = Model.SsTipoCambioVenta.NumFormatExcel();
            }
            else
            {
                FeTipoCambio.Value = DateTime.Now;
            }
        }

        private void BtnTipoGraba_Click(object sender, EventArgs e)
        {
            TipoCambioBusiness bTipoCambio = new();

            Model.SsTipoCambioCompra = SsTipoCambioCompra.Text.Deci();
            Model.SsTipoCambioVenta = SsTipoCambioVenta.Text.Deci();
            Model.FeTipoCambio = FeTipoCambio.SetFecha();

            //Model.FlDefault = FlDefault.Checked == true ? 1 : 0;

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoTipoCambio = bTipoCambio.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bTipoCambio.Update(Model);
            }

            eRefresh(Model, null);
            this.Success("Se actualizo el registro.");
            this.Hide2();
        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }


    }
}

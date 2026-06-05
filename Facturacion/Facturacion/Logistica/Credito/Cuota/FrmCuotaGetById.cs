using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Credito.Cuota
{
    public partial class FrmCuotaGetById : Form
    {
        public CuotaModel Model { get; set; }
        public event EventHandler? Refresh;

        public FrmCuotaGetById(CuotaModel model)
        {
            InitializeComponent();
            Model = model;

        }

        private void GetById()
        {
            CuotaBusiness bCuota = new();
            TipoGeneralBusiness bTipoGeneral = new();
            CuotaModel model = bCuota.GetById(Model);
            FlPagado.Visible = false;

            TipoGeneralModel TipoCuota = bTipoGeneral.GetById(new TipoGeneralModel() { CoGrupo = EnuTipoGeneral.Urbano.TipoCuota_, CoTipo = Model.CoTipoCuota });
            if (TipoCuota != null)
            {
                NoTipoCuota.Text = TipoCuota.NoTipo;
            }

            if (model != null)
            {

                Model = model;

                SsCuota.Text = model.SsCuota.NumFormatExcel().Text();
                SsInteres.Text = model.SsInteres.NumFormatExcel().Text();
                SsMora.Text = model.SsMora.NumFormatExcel().Text();
                SsAmortizacion.Text = model.SsAmortizacion.NumFormatExcel().Text();


                model.FeVencimiento.GetFecha(FeVencimiento);
                NuPeriodo.Text = model.NuPeriodo.NumFormatExcel(0);

                TxDescripcion.Text = model.TxDescripcion;

                SetVisibleControl();

                SsCuotaDebe.Text = model.SsCuotaDebe.NumFormatExcel(2);


                if (model.FlPagado == 1)
                {
                    FlPagado.ForeColor = System.Drawing.Color.Blue;
                    FlPagado.Text = "Cancelado";


                    //BtnDocPagoGraba.Enabled = false;
                    //GrdVenta.GetButton("BtnVentaNuevo").Enabled = false;
                    //GrdVenta.BtnNuevoEnabled = false;
                    //GrdVenta.BtnBuscaEnabled = false;


                    SsInteres.Enabled = false;
                    SsMora.Enabled = false;
                    SsAmortizacion.Enabled = false;

                    FeVencimiento.Enabled = false;
                    NuPeriodo.Enabled = false;
                }
                else
                {

                    FlPagado.ForeColor = System.Drawing.Color.Red;
                    FlPagado.Text = "Debe";


                    //GrdVenta.GetButton("BtnVentaNuevo").Enabled=true;
                }
                FlPagado.Visible = true;
            }
            else
            {
                SetVisibleControl();
            }
        }

        private void BtnCuotaGraba_Click(object sender, EventArgs e)
        {
            CuotaBusiness bCuota = new();

            Model.SsAmortizacion = SsAmortizacion.Text.Deci();
            Model.SsInteres = SsInteres.Text.Deci();
            Model.SsMora = SsMora.Text.Deci();
            //Model.SsAmortizacion = SsAmortizacion.Text.Deci();

            Model.TxDescripcion = TxDescripcion.Text;
            Model.FeVencimiento = FeVencimiento.SetFecha();
            Model.NuPeriodo = NuPeriodo.Text.Num();
            Model.TxDescripcion = TxDescripcion.Text;


            Model.TxDescripcion = TxDescripcion.Text;

            if (!Formu.IsModelValid(Model)) { return; }

            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Inicial)
                {
                    Model.CoCuota = bCuota.InsertTipo1(Model);
                }
                else if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Separación)
                {
                    Model.CoCuota = bCuota.InsertTipo2(Model);
                }
                else if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Penalidad)
                {
                    Model.CoCuota = bCuota.InsertTipo3(Model);
                }
                else if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Abono)
                {
                    Model.CoCuota = bCuota.InsertTipo4(Model);
                    bCuota.UpdateTipo4Cronograma(Model);
                }
                Model.CoEstadoPagina = CoEstadoPagina.Edicion;
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Inicial)
                {
                    bCuota.UpdateTipo1(Model);
                }
                else if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Separación)
                {
                    bCuota.UpdateTipo2(Model);
                }
                else if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Penalidad)
                {
                    bCuota.UpdateTipo3(Model);
                }
                else if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Cuota)
                {
                    bCuota.UpdateTipo5(Model);
                }
                else if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Abono)
                {
                    bCuota.UpdateTipo4(Model);
                    bCuota.UpdateTipo4Cronograma(Model);
                }
            }

            this.Success("Se grabaron los cambios");
            GetById();
            Refresh(Model, null);

            //this.Hide();
        }

        private void BtnSale_Click(object sender, EventArgs e) => this.Hide2();
        private void FrmCuotaGetById_Load(object sender, EventArgs e)
        {
            SsCuota.KeyPress += Numeric.ValidateDecimal;
            SsInteres.KeyPress += Numeric.ValidateDecimal;

            SsMora.KeyPress += Numeric.ValidateDecimal;
            SsAmortizacion.KeyPress += Numeric.ValidateDecimal;

            FeVencimiento.Format = DateTimePickerFormat.Custom;
            FeVencimiento.CustomFormat = "dd/MM/yyyy";

            //this.ControlBox = false;
            GetById();
        }

        private void SetVisibleControl()
        {

            NuPeriodo.Visible = false;

            SsInteres.Visible = false;
            LblSsInteres.Visible = false;

            SsMora.Visible = false;
            LblSsMora.Visible = false;

            SsCuota.Visible = false;
            LblSsCuota.Visible = false;


            if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Cuota)
            {
                NuPeriodo.Visible = true;

                SsInteres.Visible = true;
                LblSsInteres.Visible = true;

                SsMora.Visible = true;
                LblSsMora.Visible = true;

                SsCuota.Visible = true;
                LblSsCuota.Visible = true;
            }
            else if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Penalidad)
            {
                //NuPeriodo.Visible = true;

                //SsInteres.Visible = true;
                //LblSsInteres.Visible = true;

                //SsMora.Visible = true;
                //LblSsMora.Visible = true;

                SsCuota.Visible = true;
                LblSsCuota.Visible = true;
            }
            else if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Inicial)
            {

                SsCuota.Visible = true;
                LblSsCuota.Visible = true;
            }
            else if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Separación)
            {
                SsCuota.Visible = true;
                LblSsCuota.Visible = true;
            }
            else if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Abono)
            {
                SsCuota.Visible = true;
                LblSsCuota.Visible = true;
            }


            if (Model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Cuota)
            {
                //CoTipoCuota.Enabled = false;
                SsAmortizacion.ReadOnly = true;
                SsInteres.ReadOnly = true;
                FeVencimiento.Enabled = false;
                NuPeriodo.Enabled = false;
            }

        }

        private void CoTipoCuota_SelectedIndexChanged(object sender, EventArgs e)
        {
            SetVisibleControl();
        }


    }
}

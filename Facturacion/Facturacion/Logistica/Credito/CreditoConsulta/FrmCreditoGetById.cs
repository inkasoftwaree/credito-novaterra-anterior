using Logistica.Credito.Reporte.Credito;
using Logistica.Helper;


using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

namespace Logistica.Credito.CreditoConsulta
{
    public partial class FrmCreditoGetById : Form
    {
        public CreditoModel? Model { get; set; }

        public event EventHandler? RefreshPadre;

        private EtapaModel? Etapa { get; set; }
        private bool FlLoad = false;
        public FrmCreditoGetById(CreditoModel? model)
        {
            InitializeComponent();

            this.Load += this.FrmCreditoGetById_Load;

            this.BtnCreditoSale.Click += this.BtnCreditoSale_Click;
            this.TabCredito.SelectedIndexChanged += this.TabCredito_SelectedIndexChanged;
            Model = model;
        }
        private void GetById()
        {

            EtapaBusiness bEtapa = new();
            CreditoBusiness bCredito = new();

            Etapa = bEtapa.GetById(new EtapaModel() { CoEmpresa = GlobalWin.Credential?.CoEmpresa, CoEtapa = Model.CoEtapa });
            this.Text = "Credito - Proyecto: " + Etapa.Proyecto.NoProyecto + " - Etapa: " + Etapa.NoEtapa;

            CreditoModel? model = bCredito.GetById(Model, true);

            if (model != null)
            {
                Model = model;
                NoModoPago.Text = Model.NoModoPago;

                PlanoModel plano = model.Lote.BlPlano.Deserializa<PlanoModel>();

                ToolTip TlpLote = new ToolTip();
                TlpLote.ToolTipIcon = ToolTipIcon.Info;
                TlpLote.IsBalloon = true;
                TlpLote.ShowAlways = true;
                TlpLote.ToolTipTitle = "Lote: " + Model.Lote?.NuLote + " - Mz: " + Model.Lote?.NoManzana;
                TlpLote.SetToolTip(LblLote, Model.Lote?.TxDescripcionPlano);

                CoCredito.Text = Model.CoCredito.Text();
                NoCliente.Text = Model.Cliente.NoNombreCompleto;

                if (Model.Lote?.CoManzana != null)
                {
                    NoManzana.Text = Model.Lote.NoManzana;
                    NoLote.Text = Model.Lote.NuLote.Text();
                }

                Lote_SsCosto.Text = Model.Lote?.SsCosto.NumFormatExcel();

                NoBono.Text = Model.Bono.SsBono.NumFormatExcel(2);

                NoEstadoBono.Text = Model.NoEstadoBono;

                FeCredito.Text = Model.FeCredito.FechaHora();

                SsCostoTotal.Text = Model?.SsCostoTotal.NumFormatExcel(2);
                SsDescuento.Text = Model?.SsDescuento.NumFormatExcel(2);

                NoVendedor.Text = Model.Vendedor.NoNombreCompleto;

                if (Model.CoContrato == null)
                {
                    GetContratoByVendedor(Model.CoVendedor, Model.CoModoPago);
                }
                else
                {
                    SsComision.Text = Model.SsComision.NumFormatExcel();
                }

                GrpResumen.Visible = true;
                SsFinanciamiento.Text = Model.SsFinanciamento.NumFormatExcel(2);
                LblResumen_SsAmortizacionPagoCredito.Text = Model.CreditoResumen.SsAmortizacionPagoCredito.NumFormatExcel(2);

                LblResumen_SsInteresPagoCredito.Text = Model.CreditoResumen.SsInteresPagoCredito.NumFormatExcel(2);
                LblResumen_SsMoraPagoCredito.Text = Model.CreditoResumen.SsMoraPagoCredito.NumFormatExcel(2);

                LblResumen_TotalPagado.Text = (Model.CreditoResumen.SsAmortizacionPagoCredito + Model.CreditoResumen.SsInteresPagoCredito + Model.CreditoResumen.SsMoraPagoCredito).NumFormatExcel(2);

                LblResumen_QtCuotaVencio.Text = Model.CreditoResumen.QtCuotaVencio.NumFormatExcel(0);
                LblResumen_QtCuotaPago.Text = Model.CreditoResumen.QtCuotaPago.NumFormatExcel(0);

                LblResumen_TotalDeuda.Text = (Model.SsFinanciamento - Model.CreditoResumen.SsAmortizacionPagoCredito).NumFormatExcel(2);


                GetAllComision();
                GetAllCuota();
                GetAllBoleta();
                GetAllDocPago();
                GrdComision.Visible = true;



                CuotaProcesoModel? CuotaProceso = Model.CuotaProceso;

            }
            else
            {

            }

        }
        private void FrmCreditoGetById_Load(object? sender, EventArgs e)
        {
            GrdComisionConfig();
            GrdDocPagoConfig();
            GrdCuotaConfig();
            GrdDocumentoConfig();

            SsCostoTotal.KeyPress += Numeric.ValidateDecimal;
            SsDescuento.KeyPress += Numeric.ValidateDecimal;

            SsCostoTotal.Text = 0.NumFormatExcel(2);
            SsDescuento.Text = 0.NumFormatExcel(2);

            GrpResumen.Visible = false;


            TabCredito.SelectedIndexChanged -= TabCredito_SelectedIndexChanged;
            TabCredito.SelectedIndexChanged += TabCredito_SelectedIndexChanged;



            GrdComision.Visible = false;

            //GrdCuotaProceso.GetButton("BtnCuotaProcesoNuevo").Enabled=false;
            GetById();
            FlLoad = true;
        }





        private void TabCredito_SelectedIndexChanged(object? sender, EventArgs e)
        {
            if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                TabCredito.SelectedTab = TabCreditoCredito;
            }
        }
        private void BtnCreditoSale_Click(object? sender, EventArgs e)
        {
            this.Hide2();
        }




        private void BtnCuotaExporta_Click(object? sender, EventArgs e)
        {
            RptCuota rpt = new();
            rpt.Xlsx(Model);
        }


    }
}

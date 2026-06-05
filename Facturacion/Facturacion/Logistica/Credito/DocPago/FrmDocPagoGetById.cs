using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Credito.DocPago
{
    public partial class FrmDocPagoGetById : Form
    {
        public DocPagoModel Model { get; set; }

        public EventHandler? eRefreshNew;
        public EventHandler? eRefreshEdit;
        public FrmDocPagoGetById(DocPagoModel model)
        {
            InitializeComponent();
            Model = model;
            Load += FrmDocPagoGetById_Load;
            BtnDocPagoSale.Click += BtnDocPagoSale_Click;
            BtnDocPagoGraba.Click += BtnDocPagoGraba_Click;
            BtnDocPagoRepetido.Click += BtnDocPagoRepetido_Click;
        }
        private void BtnDocPagoSale_Click(object? sender, EventArgs e) => this.Hide2();

        private void FrmDocPagoGetById_Load(object? sender, EventArgs e)
        {
            SsMonto.KeyPress += Numeric.ValidateDecimal;
            ControlLoad.CboTipoGeneral(CoMedioPago, EnuTipoGeneral.Contabilidad.MedioPago_);

            ControlLoad.CboTipo(CoBanco, EnuTipo.Contabilidad.Banco);

            CoMedioPago.Enabled = false;

            FeOperacion.Format = DateTimePickerFormat.Custom;
            FeOperacion.CustomFormat = "dd/MM/yyyy";
            FeOperacion.MaxDate = DateTime.Today.AddDays(1);

            GetById();
        }

        public void GetById()
        {
            DocPagoBusiness bDocPago = new();
            DocPagoModel? model = bDocPago.GetById(Model);
            if (model != null)
            {
                Model = model;

                CoMedioPago.SelectedValue = Model.CoMedioPago;
                Model.FeOperacion.GetFecha(FeOperacion);

                CoBanco.SelectedValue = Model.CoBanco;
                NuOperacion.Text = Model.NuOperacion;
                NuOperacion2.Text = Model.NuOperacion2;

                SsMonto.Text = Model.SsMonto.NumFormatExcel();
                SsMonto.ReadOnly = Model.VentaDocPago?.CoVenta > 0 ? true : false;

                TxDescripcionDocPago.Text = Model.TxDescripcion;
            }
            else
            {
                FeOperacion.Value = DateTime.Now;///.ToString("yyyyMMdd")
            }
        }

        private void BtnDocPagoGraba_Click(object? sender, EventArgs e)
        {
            DocPagoBusiness bDocPago = new();

            Model.CoMedioPago = CoMedioPago.SelectedValue.Text().Num();
            Model.FeOperacion = FeOperacion.SetFecha();

            Model.CoBanco = CoBanco.SelectedValue.Text().Num();
            Model.NuOperacion = NuOperacion.Text;
            Model.NuOperacion2 = NuOperacion2.Text;
            Model.SsMonto = SsMonto.Text.Deci();

            Model.TxDescripcion = TxDescripcionDocPago.Text;

            if (!Formu.IsModelValid(Model)) { return; }
            int? CoDocPagoUpdate = null;
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoDocPago = bDocPago.Insert(Model);
                //Model.SsMontoDisponible = Model.SsMonto;
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                CoDocPagoUpdate = bDocPago.Update(Model);
                //Model.SsMontoDisponible = Model.SsMonto;
            }

            if (Model.CoDocPago == -1 || CoDocPagoUpdate == -1)
            {
                MessageBox.Show("Operación ya existe");
                return;
            }
            else
            {
                if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
                {
                    if (eRefreshNew != null)
                    {
                        eRefreshNew(Model, e);
                    }
                }
                else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
                {
                    if (eRefreshEdit != null)
                    {
                        eRefreshEdit(Model, e);
                    }
                }
            }
            this.Success("Se grabo el recibo.");
            this.Hide2();
        }
        private void BtnDocPagoRepetido_Click(object? sender, EventArgs e)
        {
            DocPagoBusiness bDocPago = new();
            CreditoModel? docPago = bDocPago.GetByUnique(new DocPagoModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoBanco = CoBanco.SelectedValue.Text().Num(),
                FeOperacion = FeOperacion.SetFecha(),
                NuOperacion = NuOperacion.Text,
                NuOperacion2 = NuOperacion2.Text
            });

            if (docPago != null)
            {
                string str = string.Concat("El documento N° ", docPago.DocPago.NuOperacion, (docPago.DocPago.NuOperacion2.NoNulo() ? "-" + docPago.DocPago.NuOperacion2 : ""), " de fecha: ", docPago.DocPago.FeOperacion.FechaHora(), " ya existe, el cliente es: ", docPago.Cliente.NoNombreCompleto, ", el lote es: ", docPago.Lote.NuLote, " Mz. ", docPago.Lote.NoManzana, ", codigo de credito: ", docPago.CoCredito);

                str.Answer();
            }
            else
            {
                "Documento no existe".Answer();
            }

        }
        public void GrabaDocPagoNotaCredito(VentaModel ventaAnulada, VentaModel ventaReemplazo, string? txDescripcion = null)
        {
            VentaBusiness bVenta = new();
            DocPagoBusiness bDocPago = new();
            VentaDocPagoBusiness bVentaDocPago = new();

            DocPagoModel docPago = new();

            docPago.CoEmpresa = ventaReemplazo.CoEmpresa;
            docPago.CoProyecto = ventaReemplazo.CoProyecto;
            docPago.CoCredito = ventaReemplazo.CoCredito;

            docPago.CoMedioPago = 1; // Otros transferencias
            docPago.CoBanco = 99;
            docPago.FeOperacion = ventaReemplazo.FeDocumento;
            docPago.NuOperacion = ventaReemplazo.CoVenta.CerosIzquierda(6);
            docPago.NuOperacion2 = ventaReemplazo.CoVenta.CerosIzquierda(6);

            docPago.SsMonto = ventaReemplazo.CoTipoDocumentoTributario == EnuTipoGeneral.Contabilidad.DocumentoTributario.NotaCredito ? ventaAnulada.SsMonto * -1 : ventaAnulada.SsMonto;

            docPago.TxDescripcion = txDescripcion;

            if (!Formu.IsModelValid(docPago)) { return; }

            docPago.CoDocPago = bDocPago.Insert(docPago);

            if (docPago.CoDocPago == -1)
            {
                MessageBox.Show("Operación ya existe");
                return;
            }
            else
            {
                bVentaDocPago.Insert(new() { CoEmpresa = docPago.CoEmpresa, CoCredito = docPago.CoCredito, CoVenta = ventaReemplazo.CoVenta, CoDocPago = docPago.CoDocPago });
                bVenta.UpdateMonto(new() { CoEmpresa = ventaReemplazo.CoEmpresa, CoVenta = ventaReemplazo.CoVenta });
            }
        }


    }
}

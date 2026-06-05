using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.ContabilidadBusiness;
using Mozo.FacturacionBusiness;
using Mozo.Model.Contabilidad;
using Mozo.Model.Facturacion;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Facturacion.Compra
{
    public partial class FrmCompraGetById : Form
    {
        CompraModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmCompraGetById(CompraModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            GrdCompraDetalle.Visible = false;

            CompraBusiness bCompra = new();
            CompraModel model = bCompra.GetById(Model);
            TipoCambioBusiness bTipoCambio = new();

            TipoCambioModel tipoCambio = bTipoCambio.GetLast(new TipoCambioModel() { CoEmpresa = Model.CoEmpresa, CoMoneda = CoMoneda.SelectedValue.Text().Num(), FeTipoCambio = DateTime.Now.ToString("yyyyMMdd") });
            if (tipoCambio != null)
            {
                CoTipoCambio.Text = tipoCambio.SsTipoCambioVenta.NumFormatExcel() + " " + EnuContabilidad.Moneda.Primaria.NoMonedaSigla;
                CoTipoCambio.Tag = tipoCambio.CoTipoCambio;
            }

            if (model != null)
            {
                Model = model;



                CoTipoDocumento.SelectedValue = Model.CoTipoDocumento;
                FlImpuestoIncluyePrecio.Checked = Model.FlImpuestoIncluyePrecio == 1 ? true : false;
                NuSerie.Text = Model.NuSerie;
                NuDocumento.Text = Model.NuDocumento;
                model.FeCompra.GetFecha(FeCompra);
                CoMoneda.SelectedValue = Model.CoMoneda;
                CoProveedor.SetPersona(Model.CoProveedor);
                CoModoPago.SelectedValue = Model.CoModoPago;
                CoMedioPago.SelectedValue = Model.CoMedioPago;
                TxDescripcion.Text = Model.TxDescripcion;


                GrdCompraDetalle.Visible = true;
                GetDetalleCompraAll();
            }
            else
            {
                FeCompra.Value = DateTime.Now;
            }
        }

        private void FrmCompraGetById_Load(object sender, EventArgs e)
        {
            GrdCompraDetalleConfig();
            FeCompra.Format = DateTimePickerFormat.Custom;
            FeCompra.CustomFormat = "dd/MM/yyyy";

            ControlLoad.CboTipoGeneral(CoMoneda, EnuTipoGeneral.Contabilidad.Moneda_, ".:Seleccionar:.");
            ControlLoad.CboTipoGeneral(CoTipoDocumento, EnuTipoGeneral.Contabilidad.DocumentoTributario_, ".:Seleccionar:.");
            ControlLoad.CboTipoGeneral(CoModoPago, EnuTipoGeneral.Contabilidad.ModoPago_, ".:Seleccionar:.");
            ControlLoad.CboTipoGeneral(CoMedioPago, EnuTipoGeneral.Contabilidad.MedioPago_, ".:Seleccionar:.");
            CoProveedor.TipoPersona = EnuTipoGeneral.TipoPersona.Facturacion.Proveedor;
            GetById();
        }

        private void BtnCompraSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

        private void BtnCompraGraba_Click(object sender, EventArgs e)
        {
            CompraBusiness bCompra = new();

            Model.CoTipoDocumento = CoTipoDocumento.SelectedValue.Text().Num();
            Model.FlImpuestoIncluyePrecio = FlImpuestoIncluyePrecio.Checked == true ? 1 : 0;

            Model.NuSerie = NuSerie.Text;
            Model.NuDocumento = NuDocumento.Text;
            Model.FeCompra = FeCompra.SetFecha();


            Model.CoMoneda = CoMoneda.SelectedValue.Text().Num();
            Model.CoTipoCambio = CoTipoCambio.Tag.Text().Num();
            Model.CoProveedor = CoProveedor.GetPersona.CoPersona;

            Model.CoModoPago = CoModoPago.SelectedValue.Text().Num();
            Model.CoMedioPago = CoMedioPago.SelectedValue.Text().Num();

            Model.TxDescripcion = TxDescripcion.Text;


            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoCompra = bCompra.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bCompra.Update(Model);
            }

            RefreshPadre(null, null);
            this.Success("Se grabo el registro.");


        }
    }

}

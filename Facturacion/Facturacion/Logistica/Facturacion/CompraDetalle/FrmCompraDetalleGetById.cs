using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.FacturacionBusiness;
using Mozo.Model.Facturacion;

using static Mozo.Comun.Helper.Enu.EnuCommon;


namespace Logistica.Facturacion.CompraDetalle
{
    public partial class FrmCompraDetalleGetById : Form
    {
        CompraDetalleModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmCompraDetalleGetById(CompraDetalleModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            CompraDetalleBusiness bCompraDetalle = new();
            CompraDetalleModel model = bCompraDetalle.GetById(Model);

            if (model != null)
            {
                Model = model;

                CoArticulo.SetArticulo(Model.Articulo.CoArticulo);
                NoUnidadEntrada.Text = Model.Articulo.NoUnidadEntrada;
                SsPrecioIngresado.Text = Model.SsPrecioIngresado.NumFormatExcel();
                PqDescuento.Text = Model.PqDescuento.NumFormatExcel();
                SsDescuento.Text = Model.SsDescuento.NumFormatExcel();
                CoImpuesto.SelectedValue = Model.CoImpuesto;
                SsImpuesto.Text = Model.SsImpuesto.NumFormatExcel();
                QtArticulo.Text = Model.QtArticulo.Text();
                CoAlmacen.SelectedValue = Model.CoAlmacen;
            }
            else
            {

            }
        }

        private void FrmCompraGetById_Load(object sender, EventArgs e)
        {
            CoArticulo.CoProceso = 1;
            CoArticulo.CoCompra = Model.CoCompra;
            ControlLoad.CboTipoGeneral(CoImpuesto, EnuTipoGeneral.Contabilidad.Impuesto_, ".:Seleccionar:.", true, true);
            //ControlLoad.CboTipoGeneral(CoTipoDocumento, EnuTipoGeneral.Contabilidad.DocumentoTributario_, ".:Seleccionar:.");
            //ControlLoad.CboTipoGeneral(CoModoPago, EnuTipoGeneral.Contabilidad.ModoPago_, ".:Seleccionar:.");
            //ControlLoad.CboTipoGeneral(CoMedioPago, EnuTipoGeneral.Contabilidad.MedioPago_, ".:Seleccionar:.");
            //CoProveedor.TipoPersona = EnuTipoGeneral.TipoPersona.Facturacion.Proveedor;
            GetById();
        }

        private void BtnCompraSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

        private void BtnCompraGraba_Click(object sender, EventArgs e)
        {
            CompraDetalleBusiness bCompraDetalle = new();

            // CoArticulo= blalbla
            Model.CoArticulo = CoArticulo.GetArticulo.CoArticulo;
            Model.SsPrecioIngresado = SsPrecioIngresado.Text.Deci();
            Model.PqDescuento = PqDescuento.Text.Deci();
            Model.SsDescuento = SsDescuento.Text.Deci();
            Model.CoImpuesto = CoImpuesto.SelectedValue.Text().Num();
            Model.SsImpuesto = SsImpuesto.Text.Deci();
            Model.QtArticulo = QtArticulo.Text.Num();
            Model.CoAlmacen = CoAlmacen.SelectedValue.Text().Num();

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoCompra = bCompraDetalle.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bCompraDetalle.Update(Model);
            }

            RefreshPadre(null, null);
            this.Success("Se actualizo el registro.");



        }
    }

}

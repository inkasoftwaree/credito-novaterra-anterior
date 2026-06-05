using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.ContabilidadBusiness;
using Mozo.InventarioBusiness;
using Mozo.Model.Contabilidad;
using Mozo.Model.Inventario;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Inventario.Articulo
{
    public partial class FrmArticuloGetById : Form
    {
        public ArticuloModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmArticuloGetById(ArticuloModel model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            GrdTipoPrecio.Visible = false;
            GrdArticuloStock.Visible = false;

            ArticuloBusiness bArticulo = new();
            ArticuloModel model = bArticulo.GetById(Model);
            TipoCambioBusiness bTipoCambio = new();
            if (model != null)
            {
                Model = model;



                CoSegmentoGrupo.SelVal(Model.CoSegmentoGrupo);
                CoSegmento.SelVal(Model.CoSegmento);
                CoFamilia.SelVal(Model.CoFamilia);
                CoClase.SelVal(Model.CoClase);
                CoArticuloNorma.SelVal(Model.CoArticuloNorma);
                NoArticulo.Text = Model.NoArticulo;
                CoMarca.SelectedValue = Model.CoMarca;

                NoModelo.Text = Model.NoModelo;

                CoInterno.Text = Model.CoInterno;
                CoTributario.Text = Model.CoTributario;
                CoImpuesto.SelVal(Model.CoImpuesto);
                QtUnidadEntrada.Text = Model.QtUnidadEntrada.NumFormatExcel(0);
                CoUnidadEntrada.SelVal(Model.CoUnidadEntrada);
                QtUnidadSalida.Text = Model.QtUnidadSalida.NumFormatExcel(0);
                CoUnidadSalida.SelVal(Model.CoUnidadSalida);
                SsPrecioCompra.Text = Model.SsPrecioCompra.NumFormatExcel();
                CoMoneda.SelVal(Model.CoMoneda);

                SsPrecioVentaMinimo.Text = Model.SsPrecioVentaMinimo.NumFormatExcel();

                //(Articulo.PqMargenMinimo ?? 0)*100)
                PqMargenMinimo.Text = ((Model.PqMargenMinimo ?? 0) * 100).NumFormatExcel();


                if (Model.CoMoneda == EnuContabilidad.Moneda.Secundaria.CoMoneda)
                {
                    //     new Parameter("@CoEmpresa", c.CoEmpresa),
                    //new Parameter("@CoMoneda", c.CoMoneda),
                    //new Parameter("@FeTipoCambio", c.FeTipoCambio)
                    TipoCambioModel last = bTipoCambio.GetLast(new TipoCambioModel() { CoEmpresa = Model.CoEmpresa, CoMoneda = EnuContabilidad.Moneda.Secundaria.CoMoneda, FeTipoCambio = DateTime.Now.ToString("yyyyMMdd") });
                    if (last != null)
                    {
                        LblMonedaSsPrecioCompra.Text = (last.SsTipoCambioVenta * (Model.SsPrecioCompra ?? 0)).NumFormatExcel() + " " + EnuContabilidad.Moneda.Primaria.NoMonedaSigla;


                        LblMonedaTipoCambio.Text = last.SsTipoCambioVenta.NumFormatExcel() + " " + EnuContabilidad.Moneda.Primaria.NoMonedaSigla;


                        LblMonedaSsPrecioVenta.Text = (last.SsTipoCambioVenta * ((Model.SsPrecioCompra ?? 0) * (Model.PqMargenMinimo + 1))).NumFormatExcel() + " " + EnuContabilidad.Moneda.Primaria.NoMonedaSigla;

                        //        @if(Articulo.TipoCambio != null)
                        //{
                        //    < div class="form-text">
                        //        <var>@string.Format("{0:0.00}", Articulo.TipoCambio.SsTipoCambioVenta* ((Articulo.SsPrecioCompra ?? 0) * (Articulo.PqMargenMinimo+1)))</var>
                        //        <span> @EnuContabilidad.Moneda.Primaria.NoMonedaSigla</span>
                        //    </div>
                        //}
                    }


                }
                else
                {
                    LblMonedaSsPrecioCompra.Text = null;
                    LblMonedaTipoCambio.Text = null;
                    LblMonedaSsPrecioVenta.Text = null;

                }
                GetArticuloStockAll();
                GetArticuloPrecioAll();
                GrdArticuloStock.Visible = true;
                GrdTipoPrecio.Visible = true;

            }
            else
            {

                QtUnidadEntrada.Text = "1";
                QtUnidadSalida.Text = "1";
            }
        }

        private void FrmArticuloGetById_Load(object sender, EventArgs e)
        {
            GrdTipoPrecioConfig();
            GrdArticuloStockConfig();
            //CoMarca.TipoSeleccion = EnuTipo.Inventario.MarcaArticulo;
            CoMarca.Bind();

            //ControlLoad.CboTipo(CoMarca, EnuTipo.Inventario.MarcaArticulo, ".:Seleccionar:.");
            ControlLoad.CboTipo(CoUnidadEntrada, EnuTipo.Inventario.UnidadMedida, ".:Seleccionar:.");
            ControlLoad.CboTipo(CoUnidadSalida, EnuTipo.Inventario.UnidadMedida, ".:Seleccionar:.");
            ControlLoad.CboTipoGeneral(CoMoneda, EnuTipoGeneral.Contabilidad.Moneda_, ".:Seleccionar:.");
            ControlLoad.CboTipoGeneral(CoImpuesto, EnuTipoGeneral.Contabilidad.Impuesto_, ".:Seleccionar:.", true, true);

            CoSegmentoGrupo.SelectedIndexChanged += CoSegmentoGrupo_SelectedIndexChanged;
            CoSegmento.SelectedIndexChanged += CoSegmento_SelectedIndexChanged;
            CoFamilia.SelectedIndexChanged += CoFamilia_SelectedIndexChanged;
            CoClase.SelectedIndexChanged += CoClase_SelectedIndexChanged;

            QtUnidadEntrada.KeyPress += Numeric.ValidateNumeric;
            QtUnidadSalida.KeyPress += Numeric.ValidateNumeric;
            SsPrecioCompra.KeyPress += Numeric.ValidateDecimal;
            SsPrecioVentaMinimo.KeyPress += Numeric.ValidateDecimal;
            PqMargenMinimo.KeyPress += Numeric.ValidateDecimal;

            ControlLoad.CboTipo(CoSegmentoGrupo, EnuTipo.Inventario.ArticuloGrupoSegmento, ".:Seleccionar:.");

            GetById();
        }

        private void CoSegmentoGrupo_SelectedIndexChanged(object? sender, EventArgs e)
        {
            InventarioControl.PopulateSegmento(CoSegmento, CoSegmentoGrupo.SelectedValue.Text().Num(), ".:Seleccionar:.");
        }

        private void CoSegmento_SelectedIndexChanged(object? sender, EventArgs e)
        {
            InventarioControl.PopulateFamilia(CoFamilia, CoSegmentoGrupo.SelectedValue.Text().Num(), CoSegmento.SelectedValue.Text().Num(), ".:Seleccionar:.");
        }

        private void CoFamilia_SelectedIndexChanged(object? sender, EventArgs e)
        {
            InventarioControl.PopulateClase(CoClase, CoSegmentoGrupo.SelectedValue.Text().Num(), CoSegmento.SelectedValue.Text().Num(), CoFamilia.SelectedValue.Text().Num(), ".:Seleccionar:.");
        }

        private void CoClase_SelectedIndexChanged(object? sender, EventArgs e)
        {
            InventarioControl.PopulateArticuloNorma(CoArticuloNorma, CoSegmentoGrupo.SelectedValue.Text().Num(), CoSegmento.SelectedValue.Text().Num(), CoFamilia.SelectedValue.Text().Num(), CoClase.SelectedValue.Text().Num(), ".:Seleccionar:.");
        }

        private void BtnArticuloGraba_Click(object sender, EventArgs e)
        {

            ArticuloBusiness bArticulo = new();

            Model.CoSegmentoGrupo = CoSegmentoGrupo.SelectedValue.Text().Num();
            Model.CoSegmento = CoSegmento.SelectedValue.Text().Num();
            Model.CoFamilia = CoFamilia.SelectedValue.Text().Num();
            Model.CoClase = CoClase.SelectedValue.Text().Num();
            Model.CoArticuloNorma = CoArticuloNorma.SelectedValue.Text().Num();
            Model.NoArticulo = NoArticulo.Text;
            Model.CoMarca = CoMarca.SelectedValue.Text().Num();

            Model.NoModelo = NoModelo.Text;

            Model.CoInterno = CoInterno.Text;
            Model.CoTributario = CoTributario.Text;

            Model.CoImpuesto = CoImpuesto.SelectedValue.Text().Num();
            Model.QtUnidadEntrada = QtUnidadEntrada.Text.Num();
            Model.CoUnidadEntrada = CoUnidadEntrada.SelectedValue.Text().Num();
            Model.QtUnidadSalida = QtUnidadSalida.Text.Num();
            Model.CoUnidadSalida = CoUnidadSalida.SelectedValue.Text().Num();
            Model.SsPrecioCompra = SsPrecioCompra.Text.Deci();
            Model.CoMoneda = CoMoneda.SelectedValue.Text().Num();

            Model.SsPrecioVentaMinimo = SsPrecioVentaMinimo.Text.Deci();


            //c.PqMargenMinimo = (c.PqMargenMinimo / 100);

            Model.PqMargenMinimo = (PqMargenMinimo.Text.Deci() / 100);

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoArticulo = bArticulo.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bArticulo.Update(Model);
            }
            this.Success("Se grabo el registro.");

        }

        private void BtnArticuloSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }


    }
}

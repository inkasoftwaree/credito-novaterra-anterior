using iText.Kernel.Events;

using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Comun.Helper.Enu.EnuTipoGeneral.Contabilidad;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Venta
{
    public partial class FrmVentaEstReg : Form
    {
        private VentaModel? Model { get; set; }
        public event EventHandler? Refresh;

        public FrmVentaEstReg(VentaModel? model)
        {
            InitializeComponent();
            Model = model;
        }
        private void BtnVentaSale_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void FrmVentaEstReg_Load(object sender, EventArgs e)
        {
            GrdDocPagoSetting();
            FeDocumento.Format = DateTimePickerFormat.Custom;
            FeDocumento.CustomFormat = "dd/MM/yyyy";
            FeDocumento.MaxDate = DateTime.Today;
            NuDocumento.KeyPress += Numeric.ValidateDecimal;
            NuDocumento.TextAlign = HorizontalAlignment.Right;
            ControlLoad.CboTipoGeneral(CoEstReg, EnuTipoGeneral.EstadoRegistro_);
            //ControlLoad.CboTipoGeneral(CoTipoDocumentoTributario, EnuTipoGeneral.Contabilidad.DocumentoTributario_, null, true);
            PnNC.Visible = false;
            CoEstReg.SelectedValue = Model.CoEstReg;
            GetById();
        }

        private void GetById()
        {
            int? coEstReg = CoEstReg.SelectedValue.Text().Num();

            VentaBusiness bVenta = new();
            VentaModel model = bVenta.GetById(Model.NotaCredito == null ? new() : Model.NotaCredito);
            if (model != null)
            {
                Model.NotaCredito = model;

                NoTipoDocumentoTributario.Text = "Nota de Crédito";
                Model.NotaCredito.FeDocumento.GetFecha(FeDocumento);
                NuDocumento.Text = Model.NotaCredito.NuDocumento.Text();
                TxDescripcion.Text = Model.NotaCredito.TxDescripcion;
                SsMonto.Text = Model.NotaCredito.SsMonto.NumFormatExcel(2);
                GetAllDocPago();
                Model.NotaCredito.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
            }
            else
            {

                Model.NotaCredito = new();
                Model.NotaCredito.CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo;
                Model.NotaCredito.CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.NotaCredito;
                Model.NotaCredito.CoEmpresa = Model.CoEmpresa;
                Model.NotaCredito.CoProyecto = Model.CoProyecto;
                Model.NotaCredito.CoEtapa = Model.CoEtapa;
                Model.NotaCredito.CoCredito = Model.CoCredito;

                //Model.NotaCredito.CoVentaAsociado = Model.CoVenta;

                Model.NotaCredito.SsMonto = Model.SsMonto;

                NoTipoDocumentoTributario.Text = "Nota de Crédito";
                SsMonto.Text = Model.SsMonto.NumFormatExcel();


            }

            PnNC.Visible = coEstReg == 1 ? false : true;
        }

        private void BtnVentaGraba_Click(object sender, EventArgs e)
        {
            VentaBusiness bVenta = new();
            DocPagoBusiness bDocPago = new();

            CuotaVentaBusiness bCuotaVenta = new();
            CuotaBusiness bCuota = new();

            int? coEstReg = CoEstReg.SelectedValue.Text().Num();
            int? CoNotaCredito = null;
            int? CoMotivo = null;

            if (coEstReg == 0)
            {

                Model.NotaCredito.CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.NotaCredito;
                Model.NotaCredito.FeDocumento = FeDocumento.SetFecha();
                Model.NotaCredito.NuDocumento = NuDocumento.Text.Num();
                Model.NotaCredito.TxDescripcion = TxDescripcion.Text;

                if (!Formu.IsModelValid(Model.NotaCredito)) { return; }

                if (Model.NotaCredito.CoEstadoPagina == CoEstadoPagina.Nuevo)
                {
                    Model.NotaCredito.CoVenta = bVenta.Insert(Model.NotaCredito);
                    Model.NotaCredito.CoEstadoPagina = CoEstadoPagina.Edicion;
                    GrabaDocPagoNotaCredito(Model, Model.NotaCredito);

                    List<CuotaVentaModel> CuotaVentaLst1 = bCuotaVenta.GetAllByVenta(new CuotaVentaModel()
                    {
                        CoEmpresa = Model.CoEmpresa,
                        CoVenta = Model.CoVenta
                    }).ToList();

                    foreach (CuotaVentaModel item in CuotaVentaLst1)
                    {
                        bCuotaVenta.Insert(new() {CoEmpresa = Model.NotaCredito.CoEmpresa,
                                                CoProyecto = Model.NotaCredito.CoProyecto,
                            CoCredito = Model.NotaCredito.CoCredito,
                            CoCuota = item.CoCuota,
                            CoVenta = Model.NotaCredito.CoVenta,
                            SsMonto = item.SsMonto*-1,
                        });
                    }

                }
                else if (Model.NotaCredito.CoEstadoPagina == CoEstadoPagina.Edicion)
                {
                    bVenta.Update(Model.NotaCredito);
                }

                if (Model.CoVenta == -1)
                {
                    MessageBox.Show("El documento de la Nota de Credito ya existe");
                    return;
                }

                CoNotaCredito = Model.NotaCredito.CoVenta;
                CoMotivo = EnuTipoGeneral.Urbano.MotivoAnulacionVenta.DevolucionProducto;

                
            }
            else
            {

                bVenta.DeleteById(new VentaModel() { CoEmpresa = Model.NotaCredito.CoEmpresa, CoVenta = Model.NotaCredito.CoVenta });
                foreach (DataGridViewRow item in GrdDocPago.MasterGrid.Rows)
                {
                    DocPagoModel docPago = (DocPagoModel)item.DataBoundItem;
                    bDocPago.Delete(docPago);
                }

                List<CuotaVentaModel> CuotaVentaLst2 = bCuotaVenta.GetAllByVenta(new CuotaVentaModel()
                {
                    CoEmpresa = Model.NotaCredito.CoEmpresa,
                    CoVenta = Model.NotaCredito.CoVenta
                }).ToList();

                foreach (CuotaVentaModel item in CuotaVentaLst2)
                {
                    bCuotaVenta.Delete(item);
                }


            }




            bVenta.UpdateState(new VentaModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoVenta = Model.CoVenta,
                CoEstReg = coEstReg,
                CoNotaCredito = CoNotaCredito,
                CoMotivo = CoMotivo
            });



            List<CuotaVentaModel> CuotaVentaLst = bCuotaVenta.GetAllByVenta(new CuotaVentaModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoVenta = Model.CoVenta
            }).ToList();

            foreach (CuotaVentaModel item in CuotaVentaLst)
            {
                bCuota.Verify(new CuotaModel() { CoEmpresa = item.CoEmpresa, CoCuota = item.CoCuota });
            }

            if (Refresh != null)
            {
                Refresh(Model, null);
            }

            this.Hide2();

        }
        private void GrabaDocPagoNotaCredito(VentaModel ventaOrigen, VentaModel ventaReemplazo)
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
            docPago.FeOperacion = ventaOrigen.FeDocumento;
            docPago.NuOperacion = ventaOrigen.NoDocumento;
            docPago.NuOperacion2 = ventaReemplazo.CoVenta.CerosIzquierda(6);
            docPago.SsMonto = ventaOrigen.SsMonto * -1;
            //docPago.TxDescripcion = TxDescripcionDocPago.Text;

            if (!Formu.IsModelValid(docPago)) { return; }

            docPago.CoDocPago = bDocPago.Insert(docPago);

            if (docPago.CoDocPago == -1)
            {
                MessageBox.Show("Operación ya existe");
                return;
            }
            else
            {
                bVentaDocPago.Insert(new() {CoEmpresa = docPago.CoEmpresa, CoCredito = docPago.CoCredito, CoVenta = ventaReemplazo.CoVenta, CoDocPago = docPago.CoDocPago });
                bVenta.UpdateMonto(new VentaModel() { CoEmpresa = ventaReemplazo.CoEmpresa, CoVenta = ventaReemplazo.CoVenta });
            }
        }

        private void CoEstReg_SelectedIndexChanged(object sender, EventArgs e) => PnNC.Visible = CoEstReg.SelectedValue.Text().Num() == 1 ? false : true;




        private void GrdDocPagoSetting()
        {
            MasterDetailSettingModel mDS = new();
            mDS.SettingMaster.HeaderLst = new() {
               new() { Title="Fecha", Name= "FeOperacion", Col=1,TypeData = eGrid.TypeData.Date},
               new() { Title="Banco", Name= "NoBancoSigla", Col=1},
               new() { Title="Operación", Name= "NuOperacion", Col=1},
               new() { Title="POS-Autorización", Name= "NuOperacion2", Col=1},
               new() { Title="Monto", Name= "SsMonto", Col=1,TypeData = eGrid.TypeData.Decimal},
               //new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = DocPagoDelete_Click, Event_Paint = OnDocPagoDelete_Paint }
            };
            mDS.SettingMaster.Title = "Listado de comprobantes";
            GrdDocPago.Setting(mDS);
        }

        private void GetAllDocPago()
        {
            DocPagoBusiness bDocPago = new();
            DocPagoModel DocPago = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoVenta = Model.NotaCredito.CoVenta
            };
            List<DocPagoModel> lst = bDocPago.GetAllByVenta(DocPago).ToList();            
            GrdDocPago.Bind(lst);
        }


    }
}

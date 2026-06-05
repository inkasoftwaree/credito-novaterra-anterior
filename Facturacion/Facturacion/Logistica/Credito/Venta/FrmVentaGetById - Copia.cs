using System.Data;

using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Venta
{
    public partial class FrmVentaGetById : Form
    {
        public VentaModel? VentaAnulada { get; set; }
        public DocPagoModel? DocPago { get; set; }
        public VentaModel? Model { get; set; }

        public event EventHandler? Refresh;
        public FrmVentaGetById(VentaModel? model, VentaModel? ventaOrigen)
        {
            InitializeComponent();
            Model = model;
            VentaOrigen = ventaOrigen;
        }

        private void GetById()
        {
            ControlLoad.CboTipoGeneral(CoTipoDocumentoTributario, EnuTipoGeneral.Contabilidad.DocumentoTributario_, null, true);

            VentaBusiness bVenta = new();
            VentaModel model = bVenta.GetById(Model);
            GrdDocPago.Visible = false;
            if (model != null)
            {

                Model = model;

                CoTipoDocumentoTributario.SelectedValue = Model.CoTipoDocumentoTributario;
                model.FeDocumento.GetFecha(FeDocumento);

                NuDocumento.Text = Model.NuDocumento;

                TxDescripcion.Text = Model.TxDescripcion;


                SsMonto.Text = Model.SsMonto.NumFormatExcel(2);

                //CoVentaAsociado.SelVal(Model.CoVentaAsociado);


                GetAllDocPago();
                GrdDocPago.Visible = true;

            }
            else
            {
                CoTipoDocumentoTributario.SelectedValue = Model.CoTipoDocumentoTributario;

            }
            CoTipoDocumentoTributario.Enabled = false;
        }

        private void BtnVentaGraba_Click(object sender, EventArgs e)
        {
            VentaBusiness bVenta = new();

            Model.CoTipoDocumentoTributario = CoTipoDocumentoTributario.SelectedValue.Text().Num();
            Model.FeDocumento = FeDocumento.SetFecha();
            Model.NuDocumento = NuDocumento.Text;
            //Model.FlAnulado

            //Model.CoVentaAsociado = CoVentaAsociado.SelectedValue.Text().Num();
            //Model.TxDescripcion = TxDescripcion.Text;



            Model.TxDescripcion = TxDescripcion.Text;

            if (!Formu.IsModelValid(Model)) { return; }


            int? CoVentaUpdate = null;
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoVenta = bVenta.Insert(Model);
                Model.CoEstadoPagina = CoEstadoPagina.Edicion;
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                CoVentaUpdate = bVenta.Update(Model);
            }




            if (Model.CoVenta == -1 || CoVentaUpdate == -1)
            {
                MessageBox.Show("El documento de la Boleta ya existe");
                return;
            }

            GetById();
            if (Refresh != null)
            {
                Refresh(Model, null);
            }
        }

        private void BtnVentaSale_Click(object sender, EventArgs e)
        {
            this.Hide();
            this.Dispose();
        }

        private void FrmVentaById_Load(object sender, EventArgs e)
        {
            FeDocumento.Format = DateTimePickerFormat.Custom;
            FeDocumento.CustomFormat = "dd/MM/yyyy";
            FeDocumento.MaxDate = DateTime.Today;
            //this.ControlBox = false;


            SsMontoDocPago.KeyPress += Numeric.ValidateDecimal;
            ControlLoad.CboTipoGeneral(CoMedioPago, EnuTipoGeneral.Contabilidad.MedioPago_);

            ControlLoad.CboTipo(CoBanco, EnuTipo.Contabilidad.Banco);

            CoMedioPago.Enabled = false;

            FeOperacion.Format = DateTimePickerFormat.Custom;
            FeOperacion.CustomFormat = "dd/MM/yyyy";
            FeOperacion.MaxDate = DateTime.Today.AddDays(1);

            GetById();
        }

        //private void TabVenta_SelectedIndexChanged(object? sender, EventArgs e)
        //{
        //    TabVenta.SelectedTab = TabVentaVenta;
        //}

        private void GetAllDocPago()
        {
            SettingDvModel st = new();
            st.Font = new Font("Verdana", 10);
            st.ButtonLst = new List<Button>();
            Button BtnNuevo = new Button();
            BtnNuevo.Name = "BtnDocPagoNuevo";
            BtnNuevo.Click += BtnNuevo_Clik;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            DocPagoBusiness bDocPago = new();
            List<DocPagoModel> DocPagoLst = bDocPago.GetAllByCreditoSinUso(new DocPagoModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoCreditoRef = Model.CoCreditoRef,
            }).ToList();
            DocPagoLst = DocPagoLst.OrderByDescending(x => x.FeOperacion).ToList();
            DocPagoLst.Insert(0, new DocPagoModel() { });

            //FrmDocPagoAdd frm = new(new DocPagoModel() { CoEmpresa = Model.CoEmpresa, CoCredito = Model.CoCredito, CoCreditoRef = Model.CoCreditoRef });
            //frm.Refresh += new EventHandler(AddVentaDocPago);
            //st.Formulario = frm;

            st.HeaderLst = new() {
              new() { Title="Comprobante", Name= "NoDocPagoMonoSpace", Col=1, FlMonoSpace=true, TypeControl = eGrid.TypeControl.ComboBox, settingComboBox= new(){ DataSource =DocPagoLst, DisplayMember="NoDocPagoMonoSpace", ValueMember="CoVenta" }, Event_Click= CoDocPago_SelectedValue },
              new() {Name = "Disarm",  TypeControl = eGrid.TypeControl.DisarmButton, Event_Click = DocPago_Disarm_Click },
              new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = DocPago_Edit_Click }
            };

            GrdDocPago.Titulo = "Listado de Comprobantes";
            GrdDocPago.Config(st);


            DocPagoModel DocPago = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoVenta = Model.CoVenta
                //CoCreditoRef = Model.CoCreditoRef,
            };
            List<DocPagoModel> lst = bDocPago.GetAllByVenta(DocPago).ToList();
            lst = lst.OrderByDescending(x => x.FeOperacion).ToList();
            DocPagoModel footer = new()
            {
                FlFooter = 1
            };
            lst.Add(footer);

            DataGridView dgv = GrdDocPago.Bind(lst);
        }

        private void CoDocPago_SelectedValue(object? sender, EventArgs e)
        {
            DocPagoModel? docPagoSelect = (DocPagoModel?)sender;
            if (docPagoSelect.CoDocPago == null) return;

            DocPagoBusiness bDocPago = new();
            DocPagoModel? docPago = bDocPago.GetById(docPagoSelect);
            if (docPago == null)
            {
                "Comprobante no encontrado".showInformation();
            }
            else
            {
                OnVentaDocPagoSelect(docPagoSelect);
            }
        }

        private void DocPago_Disarm_Click(object? sender, EventArgs e)
        {
            DialogResult res = "Desea quitar el comprobante de la Boleta?".showInformation(MessageBoxButtons.YesNo);
            if (res == DialogResult.No) return;

            DocPagoModel? model = sender as DocPagoModel;
            DocPagoBusiness bDocPago = new();
            VentaDocPagoBusiness bVentaDocPago = new();
            VentaBusiness bVenta = new();

            VentaDocPagoModel VentaDocPago = new() { CoEmpresa = Model.CoEmpresa, CoVentaDocPago = model.VentaDocPago.CoVentaDocPago };
            bVentaDocPago.Delete(VentaDocPago);
            bVenta.UpdateMonto(new VentaModel() { CoEmpresa = Model.CoEmpresa, CoVenta = model.VentaDocPago.CoVenta });

            GetById();
            Refresh(null, null);
        }



        private void OnRefreshDocPago(object sender, EventArgs e)
        {
            GetAllDocPago();
        }

        public void OnVentaDocPagoSelect(DocPagoModel? docPago)
        {
            VentaDocPagoBusiness bVentaDocPago = new();
            VentaBusiness bVenta = new();
            VentaDocPagoModel VentaDocPago = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoVenta = Model.CoVenta,
                CoDocPago = docPago.CoDocPago

            };
            VentaDocPagoModel modelExist = bVentaDocPago.Exist(VentaDocPago);
            if (modelExist == null)
            {
                VentaDocPago.CoVentaDocPago = bVentaDocPago.Insert(VentaDocPago);
            }
            else
            {
                MessageBox.Show("Ya se registro el comprobante en la Boleta.");
            }

            bVenta.UpdateMonto(new VentaModel() { CoEmpresa = VentaDocPago.CoEmpresa, CoVenta = VentaDocPago.CoVenta });
            GetById();

            if (Refresh != null)
            {
                Refresh(DocPago, null);
            }
            TabVenta.SelectedTab = TabVentaVenta;
        }


        public void DocPago_Edit_Click(object? sender, EventArgs e)
        {
            DocPagoModel? model = sender as DocPagoModel;
            DocPago = model;
            DocPago.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;

            GetDocPagoById();
            TabVenta.SelectedTab = TabVentaDocPago;
        }
        private void BtnNuevo_Clik(object? sender, EventArgs e)
        {
            DocPago = new();
            DocPago.CoEmpresa = Model.CoEmpresa;
            DocPago.CoProyecto = Model.CoProyecto;
            DocPago.CoCredito = Model.CoCredito;
            DocPago.CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo;
            RefresControlDocPago();
            GetDocPagoById();
            TabVenta.SelectedTab = TabVentaDocPago;
        }

        private void RefresControlDocPago()
        {

            FeOperacion.Value = DateTime.Now;
            CoBanco.SelectedIndex = 0;
            NuOperacion.Text = null;
            NuOperacion2.Text = null;
            SsMontoDocPago.Text = null;
            SsMontoDocPago.ReadOnly = false;
            TxDescripcionDocPago.Text = null;
        }

        public void GetDocPagoById()
        {
            DocPagoBusiness bDocPago = new();
            DocPagoModel docPago = bDocPago.GetById(DocPago);
            if (docPago != null)
            {
                DocPago = docPago;

                CoMedioPago.SelectedValue = DocPago.CoMedioPago;
                DocPago.FeOperacion.GetFecha(FeOperacion);

                CoBanco.SelectedValue = DocPago.CoBanco;
                NuOperacion.Text = DocPago.NuOperacion;
                NuOperacion2.Text = DocPago.NuOperacion2;

                SsMontoDocPago.Text = DocPago.SsMonto.NumFormatExcel(2);

                SsMontoDocPago.ReadOnly = DocPago.VentaDocPago.CoVenta > 0 ? true : false;


                TxDescripcionDocPago.Text = DocPago.TxDescripcion;
                SsMontoDocPago.ReadOnly = true;
            }
            else
            {
                FeOperacion.Value = DateTime.Now;///.ToString("yyyyMMdd")

                //Model.FeOperacion = DateTime.Now.ToString("yyyyMMdd");

            }
        }

        private void BtnDocPagoGraba_Click(object sender, EventArgs e)
        {
            DocPagoBusiness bDocPago = new();

            DocPago.CoMedioPago = CoMedioPago.SelectedValue.Text().Num();
            DocPago.FeOperacion = FeOperacion.SetFecha();

            DocPago.CoBanco = CoBanco.SelectedValue.Text().Num();
            DocPago.NuOperacion = NuOperacion.Text;
            DocPago.NuOperacion2 = NuOperacion2.Text;
            DocPago.SsMonto = SsMontoDocPago.Text.Deci();

            DocPago.TxDescripcion = TxDescripcionDocPago.Text;

            if (!Formu.IsModelValid(DocPago)) { return; }

            if (DocPago.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                DocPago.CoDocPago = bDocPago.Insert(DocPago);
                DocPago.SsMontoDisponible = DocPago.SsMonto;
            }
            else if (DocPago.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                DocPago.CoDocPago = bDocPago.Update(DocPago);
                DocPago.SsMontoDisponible = DocPago.SsMonto;
            }

            if (DocPago.CoDocPago == -1)
            {
                MessageBox.Show("Operación ya existe");
                return;
            }

            OnVentaDocPagoSelect(DocPago);
        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            TabVenta.SelectedTab = TabVentaVenta;
        }

        private void BtnDocPagoRepetido_Click(object sender, EventArgs e)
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

                str.showInformation();
            }
            else
            {
                "Documento no existe".showInformation();
            }

        }

        private void BtnVentaRepetido_Click(object sender, EventArgs e)
        {
            VentaBusiness bVenta = new();
            CreditoModel? venta = bVenta.GetByUnique(new VentaModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoTipoDocumentoTributario = CoTipoDocumentoTributario.SelectedValue.Text().Num(),
                NuDocumento = NuDocumento.Text
            });

            if (venta != null)
            {
                string str = string.Concat("El documento N° ", venta.Venta.NuDocumento, " de fecha: ", venta.Venta.FeDocumento.FechaHora(), " ya existe, el cliente es: ", venta.Cliente.NoNombreCompleto, ", el lote es: ", venta.Lote.NuLote, " Mz. ", venta.Lote.NoManzana, ", codigo de credito: ", venta.CoCredito);

                str.showInformation();
            }
            else
            {
                "Documento no existe".showInformation();
            }
        }
    }
}

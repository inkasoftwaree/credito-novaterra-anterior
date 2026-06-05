using Logistica.Credito.Venta;
using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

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
            GrdVenta.Visible = false;

            //GrdVenta.GetButton("BtnVentaNuevo").Enabled = false;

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
                GetAllVenta();
                GrdVenta.Visible = true;
                //GrdVenta.GetButton("BtnVentaNuevo").Enabled=true;
                //GrdVenta.BtnNuevoEnabled = true;
                //GrdVenta.BtnBuscaEnabled = true;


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

            //MessageBox.Show("Se grabaron los cambios");
            GetById();
            Refresh(Model, null);

            //this.Hide();
        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            if (Model.FlPagado == 0)
            {
                if ("Falta ingresar el comprobante de pago. ¿De todas maneras desea salir del formulario?.".showInformation(MessageBoxButtons.YesNo) == DialogResult.Yes)
                {

                    this.Hide();
                }
            }
            else
            {
                this.Hide();
            }
        }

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
        private void GetAllVenta()
        {
            VentaBusiness bVenta = new();
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.ButtonLst = new List<Button>();
            Button BtnNuevo = new Button();
            BtnNuevo.Name = "BtnVentaNuevo";
            BtnNuevo.Click += BtnVentaNuevo_Clik;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            List<VentaModel> VentaLst = bVenta.GetAllSinUsoByCredito(new VentaModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.Boleta
            }).ToList();
            VentaLst.Insert(0, new VentaModel() { });


            st.HeaderLst = new List<HeaderModel> {
                new() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton },
                new() { Title="Boleta", Name= "NoVentaMonoSpace", Col=2, FlMonoSpace=true, TypeControl = eGrid.TypeControl.ComboBox, settingComboBox= new(){ DataSource =VentaLst, DisplayMember="NoVentaMonoSpace", ValueMember="CoVenta" }, Event_Click= CoVenta_SelectedValue },
                new() { Title = "Cancelado", Name = "CuotaVenta.SsMonto", Col =1,TypeData = eGrid.TypeData.Decimal  },
                new() { Title = "Recibo", Name = "DocPago.NoDocPagoMonoSpace", Col = 2, FlMonoSpace=true }   ,
                new() {Name = "Disarm",  TypeControl = eGrid.TypeControl.DisarmButton , Event_Click =BtnVentaDisarm_Clik }
               // new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton , Event_Click =Venta_Edit_Clik }
            };

            GrdVenta.Row_Paint -= Boleta_Row_Paint;
            GrdVenta.Row_Paint += Boleta_Row_Paint;

            GrdVenta.Titulo = "Boletas";
            GrdVenta.Config(st);


            VentaModel Venta = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCuota = Model.CoCuota,
                CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.Boleta
            };

            List<VentaModel> lst = bVenta.GetAllByCuota(Venta).ToList();
            lst = lst.OrderByDescending(x => x.FeDocumento).ToList();

            int? coVentarepeat = null;
            foreach (VentaModel item in lst)
            {
                if (item.CoVenta == coVentarepeat)
                {
                    item.CoEmpresa = null;
                    item.CoProyecto = null;
                    item.CoEtapa = null;
                    item.CoCredito = null;
                    item.CoVenta = null;
                    item.CoCliente = null;
                    item.SsMonto = null;
                    item.CoTipoDocumentoTributario = null;
                    item.FeDocumento = null;
                    item.NuDocumento = null;
                    item.TxDescripcion = null;
                    item.CoNotaCredito = null;
                    item.CoMotivo = null;
                    item.CoVentaReemplazo = null;
                    item.CoEstReg = null;
                    item.NoTipoDocumentoTributario = null;
                    item.NoTipoDocumentoTributarioSigla = null;
                    if (item.CuotaVenta != null)
                    {
                        item.CuotaVenta.SsMonto = null;
                    }
                    item.FlFooter = 1;
                }
                else
                {
                    coVentarepeat = item.CoVenta;
                }
            }

            VentaModel footer = new()
            {
                FlFooter = 1
            };
            lst.Add(footer);

            DataGridView dgv = GrdVenta.Bind(lst);
        }
       
        private void Boleta_Row_Paint(object? sender, GridEventArgs e)
        {
            if (e.Row != null)
            {
                VentaModel? model = (VentaModel)e.Model;

                if (model.CoEstReg == 0)
                {

                    e.Row.Cells["NoVentaMonoSpace"].Style.ForeColor = Color.Red;
                    e.Row.Cells["NoVentaMonoSpace"].Style.ForeColor = Color.Red;
                    e.Row.Cells["CuotaVenta.SsMonto"].Style.ForeColor = Color.Red;

                    e.Row.Cells["DocPago.NoDocPagoMonoSpace"].Style.ForeColor = Color.Red;
                    e.Row.Cells["DocPago.NoDocPagoMonoSpace"].Style.ForeColor = Color.Red;

                }

            }
        }

        private void Venta_Edit_Clik(object? sender, EventArgs e)
        {
            if ("Se desvinculara la Boleta de la cuota.. desea continuar?".showInformation(MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                VentaModel? model = sender as VentaModel;
                Disarm(model);

                model.CoEstadoPagina = CoEstadoPagina.Edicion;

                FrmVentaGetById frm = new(model);
                frm.eRefreshParent += OnRefreshVenta;
                Formu.Show(frm, this.MdiParent);
            }

            //throw new NotImplementedException();
        }

        private void CoVenta_SelectedValue(object? sender, EventArgs e)
        {
            //ComboBox? CoVenta = (ComboBox?)sender;
            VentaModel? itemSelect = (VentaModel?)sender;
            VentaBusiness bVenta = new();
            CuotaVentaBusiness bCuotaVenta = new();

            CuotaBusiness bCuota = new();
            VentaModel? model = bVenta.GetById(itemSelect);

            if (model == null)
            {
            }
            else
            {
                CuotaModel Cuota = bCuota.GetById(new CuotaModel() { CoEmpresa = Model.CoEmpresa, CoCuota = Model.CoCuota });

                List<CuotaVentaModel> CuotaVentaLst = bCuotaVenta.GetAllByVenta(new CuotaVentaModel()
                {
                    CoEmpresa = model.CoEmpresa,
                    CoVenta = model.CoVenta
                }).ToList();

                //CuotaVentaModel? CuotaVenta = CuotaVentaLst.FirstOrDefault(x => x.CoCuota == Cuota.CoCuota);

                if (CuotaVentaLst != null)
                {
                    model.SsMontoDisponible = (model.SsMonto ?? 0) - (CuotaVentaLst.Sum(x => x.SsMonto) ?? 0);
                }
                else
                {
                    model.SsMontoDisponible = model.SsMonto ?? 0;
                }

                decimal SsMontoDisponible = model.SsMontoDisponible ?? 0;
                decimal SsMontoAsignar = 0;
                if (model.SsMontoDisponible <= Cuota.SsCuotaDebe)
                {
                    SsMontoAsignar = model.SsMontoDisponible ?? 0;
                }
                else
                {
                    SsMontoAsignar = Cuota.SsCuotaDebe ?? 0;
                }


                if (SsMontoAsignar <= 0)
                {
                    //"El Monto debe se Mayo que Cero.".showWarning(); return;
                }

                if (model.SsMontoDisponible < SsMontoAsignar)
                {
                    "El monto ingresado debe ser menor o igual al monto disponible.".showWarning(); return;
                }

                if (SsMontoAsignar > model.SsMonto)
                {
                    "El monto ingresado es mayor a monto requerido.".showWarning(); return;
                }

                model.SsMontoDisponible = SsMontoAsignar;

                OnCuotaVentaSelect(model, null);
            }

        }

        private void BtnVentaNuevo_Clik(object? sender, EventArgs e)
        {
            VentaModel model = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoEtapa = Model.CoEtapa,
                CoCredito = Model.CoCredito,
                CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.Boleta,
                CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
            };

            FrmVentaGetById frm = new(model);
            frm.eRefreshParent += OnRefreshVenta;


            frm.Width = this.Width;
            GrdVenta.Controls.RemoveByKey(frm.Name);
            int w = this.Width;
            frm.FormBorderStyle = FormBorderStyle.None;
            frm.ControlBox = false;
            frm.TopLevel = false;
            frm.AutoScroll = true;
            GrdVenta.Controls.Add(frm);
            frm.Location = new Point(0, 0);
            frm.Show();
            frm.BringToFront();
            //GrdVenta.Visible = true;



            //VentaModel model = new()
            //{
            //    CoEmpresa = Model.CoEmpresa,
            //    CoProyecto = Model.CoProyecto,
            //    CoEtapa = Model.CoEtapa,
            //    CoCredito = Model.CoCredito,
            //    CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.Boleta,
            //    CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
            //};

            //FrmVentaGetById frm = new(model);
            //frm.Refresh += new EventHandler(OnRefreshVenta);
            //Formu.Show(frm, this.MdiParent);
        }

        public void OnRefreshVenta(object? sender, EventArgs e) => GetAllVenta();

        public void Disarm(VentaModel? venta)
        {
            CuotaVentaBusiness bCuotaVenta = new();
            CuotaBusiness bCuota = new();
            bCuotaVenta.Delete(new CuotaVentaModel() { CoEmpresa = Model.CoEmpresa, CoCuotaVenta = venta.CuotaVenta?.CoCuotaVenta });
            bCuota.Verify(new CuotaModel() { CoEmpresa = Model.CoEmpresa, CoCuota = Model.CoCuota });
            GetById();
            //MessageBox.Show("Se elimino la vinculación.");
            Refresh(null, null);
        }

        public void BtnVentaDisarm_Clik(object? sender, EventArgs e)
        {
            VentaModel? model = sender as VentaModel;
            Disarm(model);
        }


        public void OnCuotaVentaSelect(object? sender, EventArgs e)
        {
            VentaModel? model = sender as VentaModel;
            CuotaVentaBusiness bCuotaVenta = new();
            CuotaBusiness bCuota = new();
            CuotaVentaModel CuotaVenta = new CuotaVentaModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoCredito = Model.CoCredito,
                CoCuota = Model.CoCuota,
                CoVenta = model.CoVenta,
                SsMonto = model.SsMontoDisponible
            };
            CuotaVentaModel modelExist = bCuotaVenta.Exist(CuotaVenta);
            if (modelExist == null)
            {
                bCuotaVenta.Insert(CuotaVenta);
                bCuota.Verify(new CuotaModel() { CoEmpresa = CuotaVenta.CoEmpresa, CoCuota = CuotaVenta.CoCuota });
            }
            else
            {
                MessageBox.Show("Ya se registro el comprobante a este Pago, si quiere editar la cantida, elimine el registro y seleccionelo, con la opcion Comprobnate Existente.");
            }
            GetById();
            Refresh(null, null);
        }

    }
}

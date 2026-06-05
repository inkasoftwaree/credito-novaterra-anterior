using System.Data;

using Logistica.Credito.DocPago;
using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Venta
{
    public partial class FrmVentaGetById : Form
    {
        public VentaModel? VentaAnulada { get; set; } = null;
        public VentaModel? VentaReemplazo { get; set; } = null;
        public VentaModel? Model { get; set; } = null;

        public EventHandler<EventArgsModel>? eRefreshParent = null;
        public FrmVentaGetById(VentaModel? model)
        {
            InitializeComponent();
            Model = model;
            Load += FrmVentaGetById_Load;
            BtnVentaGraba.Click += BtnVentaGraba_Click;
            BtnVentaSale.Click += BtnVentaSale_Click;
            BtnVentaRepetido.Click += BtnVentaRepetido_Click;
            NuDocumento.KeyPress += Numeric.ValidateDecimal;
            NuDocumento.TextAlign = HorizontalAlignment.Right;
        }

        private void GetById()
        {
            VentaBusiness bVenta = new();
            VentaModel? model = bVenta.GetById(Model);
            if (model != null)
            {
                Model = model;

                CoTipoDocumentoTributario.SelectedValue = Model.CoTipoDocumentoTributario;
                model.FeDocumento.GetFecha(FeDocumento);
                NuDocumento.Text = Model.NuDocumento.Text();
                CoCorrelativo.SelectedValue = Model.CoCorrelativo;
                TxDescripcion.Text = Model.TxDescripcion;
                SsMonto.Text = Model.SsMonto.NumFormatExcel(2);
                GrdDocPago.Visible = true;
                GetAllDocPago();
            }
            else
            {
                CoTipoDocumentoTributario.SelectedValue = Model.CoTipoDocumentoTributario;
                TxDescripcion.Text = VentaAnulada == null ? null : string.Concat("Reemplazo: ", VentaAnulada.NoDocumento, " de fecha ", VentaAnulada.FeDocumento.FechaBd().FechaHora());


            }
            CoTipoDocumentoTributario.Enabled = false;
        }

        private void BtnVentaGraba_Click(object? sender, EventArgs e)
        {
            VentaBusiness bVenta = new();
            CuotaVentaBusiness bCuotaVenta = new();
            CuotaBusiness bCuota = new();

            FrmDocPagoGetById frmDocPago = new(null);

            Model.CoTipoDocumentoTributario = CoTipoDocumentoTributario.SelectedValue.Text().Num();
            Model.FeDocumento = FeDocumento.SetFecha();
            Model.CoCorrelativo = CoCorrelativo.SelectedValue.Text().Num();
            Model.NuDocumento = NuDocumento.Text.Num();
            Model.TxDescripcion = TxDescripcion.Text;

            if (!Formu.IsModelValid(Model)) { return; }

            int? CoVentaUpdate = null;
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoVenta = bVenta.Insert(Model);
                Model.CoEstadoPagina = CoEstadoPagina.Edicion;

                if (Model.CoTipoDocumentoTributario == EnuTipoGeneral.Contabilidad.DocumentoTributario.NotaCredito || VentaReemplazo != null)
                {

                    frmDocPago.GrabaDocPagoNotaCredito(VentaAnulada, Model, string.Concat("Reemplazo: ", VentaAnulada.NuDocumento, " de fecha ", VentaAnulada.FeDocumento.FechaBd().FechaHora()));

                    foreach (CuotaVentaModel item in bCuotaVenta.GetAllByVenta(new CuotaVentaModel() { CoEmpresa = VentaAnulada.CoEmpresa, CoVenta = VentaAnulada.CoVenta }).ToList())
                    {

                        bCuotaVenta.Insert(new()
                        {
                            CoEmpresa = Model.CoEmpresa,
                            CoProyecto = Model.CoProyecto,
                            CoCredito = Model.CoCredito,
                            CoCuota = item.CoCuota,
                            CoVenta = Model.CoVenta,
                            SsMonto = Model.CoTipoDocumentoTributario == EnuTipoGeneral.Contabilidad.DocumentoTributario.NotaCredito ? item.SsMonto * -1 : item.SsMonto
                        });

                    }

                    foreach (CuotaVentaModel item in bCuotaVenta.GetAllByVenta(new CuotaVentaModel() { CoEmpresa = Model.CoEmpresa, CoVenta = Model.CoVenta }).ToList())
                    {
                        bCuota.Verify(new CuotaModel() { CoEmpresa = item.CoEmpresa, CoCuota = item.CoCuota });
                    }


                    if (Model.CoTipoDocumentoTributario == EnuTipoGeneral.Contabilidad.DocumentoTributario.NotaCredito)
                    {
                        bVenta.UpdateNotaCredito(new()
                        {
                            CoEmpresa = VentaAnulada.CoEmpresa,
                            CoVenta = VentaAnulada.CoVenta,
                            CoMotivo = 2, //2 - Devolución del producto.
                            CoNotaCredito = Model.CoVenta
                        });

                        bVenta.UpdateState(new VentaModel()
                        {
                            CoEmpresa = VentaAnulada.CoEmpresa,
                            CoVenta = VentaAnulada.CoVenta,
                            CoEstReg = 0,
                        });
                    }
                    else if (VentaReemplazo != null)
                    {
                        bVenta.UpdateVentaReemplazo(new()
                        {
                            CoEmpresa = VentaAnulada.CoEmpresa,
                            CoVenta = VentaAnulada.CoVenta,
                            CoVentaReemplazo = Model.CoVenta
                        });
                    }


                }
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


            if (eRefreshParent != null) eRefreshParent(sender, new() { Model = Model, ModelParent = VentaAnulada });

            if (Model.CoTipoDocumentoTributario == EnuTipoGeneral.Contabilidad.DocumentoTributario.NotaCredito || VentaReemplazo != null)
            {


                this.Hide2();
            }
            else
            {
                GetById();
            }
            this.Success("Se actualizo el registro.");
        }

        private void BtnVentaSale_Click(object? sender, EventArgs e) => this.Hide2();

        private void FrmVentaGetById_Load(object? sender, EventArgs e)
        {
            GrdDocPagoSetting();
            GrdDocPago.Visible = false;
            FeDocumento.Format = DateTimePickerFormat.Custom;
            FeDocumento.CustomFormat = "dd/MM/yyyy";
            FeDocumento.MaxDate = DateTime.Today;
            ControlLoad.CboTipoGeneral(CoTipoDocumentoTributario, EnuTipoGeneral.Contabilidad.DocumentoTributario_, null, true);
            Model = VentaReemplazo == null ? Model : VentaReemplazo;

            PopulateCorrelativo();
            GetById();
        }

        public void PopulateCorrelativo()
        {
            Mozo.FacturacionBusiness.CorrelativoBusiness bCorrelativo = new();
            List<Mozo.Model.Facturacion.CorrelativoModel> lst = bCorrelativo.GetByLocalAndDocumento(new Mozo.Model.Facturacion.CorrelativoModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoLocal = GlobalWin.FacturacionConfig.CoLocal, CoTipoDocumento = Model.CoTipoDocumentoTributario }).ToList();

            lst.Insert(0, new Mozo.Model.Facturacion.CorrelativoModel() { NuSerie = ".:Seleccionar:." });
            CoCorrelativo.DisplayMember = "NuSerie";
            CoCorrelativo.ValueMember = "CoCorrelativo";
            CoCorrelativo.DataSource = lst;

            Mozo.Model.Facturacion.CorrelativoModel itemDefault = lst.FirstOrDefault(x => x.FlDefecto == 1);
            if (itemDefault != null)
            {
                CoCorrelativo.SelectedValue = itemDefault.CoCorrelativo;
            }
            CoCorrelativo.Refresh();
        }

        private void GrdDocPagoSetting()
        {
            MasterDetailSettingModel mDS = new();
            Button BtnNuevo = new()
            {
                Name = "BtnDocPagoNuevo",
                Text = "Nuevo"
            };
            BtnNuevo.Click += DocPago_Nuevo_Clik;
            mDS.SettingMaster.ButtonLst.Add(BtnNuevo);

            mDS.SettingMaster.HeaderLst = new() {
                new() { Title="Fecha", Name= "FeOperacion", Col=1, TypeData = eGrid.TypeData.Date, TypeControl=eGrid.TypeControl.ColumnTooltip},
                new() { Title="Banco", Name= "NoBancoSigla", Col=1},
                new() { Title="Operación", Name= "NuOperacion", Col=1, TypeControl = eGrid.TypeControl.ComboBox, GetCombo = OnComBoDocPago, Event_SelectionChange= CoDocPago_SelectedValue},
                new() { Title="POS-Autorización", Name= "NuOperacion2", Col=1},
                new() { Title="Monto", Name= "SsMonto", Col=1,TypeData = eGrid.TypeData.Decimal},
                new() {Name = "Disarm",  TypeControl = eGrid.TypeControl.DisarmButton, Event_Click = DocPago_Disarm_Click },
                new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = DocPago_Edit_Click }
            };
            mDS.SettingMaster.Title = "Listado de Comprobantes";
            mDS.SettingMaster.Event.Tooltip_Paint += DocPago_Tooltip_Paint;

            GrdDocPago.Setting(mDS);
        }
        private void DocPago_Tooltip_Paint(object? sender, GridEventArgs e)
        {
            DataGridViewCell cell = e.Cell;
            if (cell != null)
            {
                DocPagoModel? model = (DocPagoModel?)e.Model;

                if (e.ColName == "FeOperacion")
                {
                    if (model.TxDescripcion.NoNulo())
                    {
                        ((TextAndImageCell)cell).Image = Properties.Resources.Tooltip;
                        cell.ToolTipText = model.TxDescripcion;
                    }
                }
            }
        }
        private void DocPago_Edit_Click(object? sender, EventArgs e)
        {
            DocPagoModel? model = (DocPagoModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmDocPagoGetById frm = new(model);
            frm.eRefreshEdit += OnRefreshDocPago;
            Formu.Show(frm, this.MdiParent);
        }

        private void DocPago_Nuevo_Clik(object? sender, EventArgs e)
        {
            DocPagoModel model = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoCredito = Model.CoCredito,
                CoMedioPago = EnuTipoGeneral.Contabilidad.MedioPago.Transferencias,
                CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
            };

            FrmDocPagoGetById frm = new(model);
            frm.eRefreshNew += OnVentaDocPagoSelect;
            Formu.Show(frm, this.MdiParent);
        }

        private HeaderModel.ComboBoxSettingModel OnComBoDocPago()
        {
            DocPagoBusiness bDocPago = new();
            List<DocPagoModel> DocPagoLst = bDocPago.GetAllByCreditoSinUso(new DocPagoModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoCreditoRef = Model.CoCreditoRef,
            }).ToList();
            DocPagoLst = DocPagoLst.OrderByDescending(x => x.FeOperacion).ToList();
            bDocPago.Dispose(); bDocPago = null;
            return new()
            {
                DataSource = DocPagoLst,
                DisplayMember = "NoDocPagoMonoSpace",
                ValueMember = "CoDocPago"
            };
            //DisplayMember = "NoDocPagoMonoSpace", ValueMember = "CoVenta"
        }

        private void GetAllDocPago()
        {
            DocPagoBusiness bDocPago = new();
            DocPagoModel DocPago = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoVenta = Model.CoVenta
            };
            List<DocPagoModel> lst = bDocPago.GetAllByVenta(DocPago).ToList();
            lst = lst.OrderByDescending(x => x.FeOperacion).ToList();
            lst.Add(new()
            {
                SsMonto = lst.Sum(x => x.SsMonto),
                FlFooter = 1
            });

            GrdDocPago.Bind(lst);
        }

        //  private void CoVenta_SelectedValue(object? sender, GridEventArgs e)
        private void CoDocPago_SelectedValue(object? sender, GridEventArgs e)
        {
            DocPagoModel? docPagoSelect = (DocPagoModel?)e.Model;
            if (docPagoSelect.CoDocPago == null) return;

            DocPagoBusiness bDocPago = new();
            DocPagoModel? docPago = bDocPago.GetById(docPagoSelect);
            if (docPago == null)
            {

                "Comprobante no encontrado".Answer();
            }
            else
            {
                OnVentaDocPagoSelect(docPagoSelect, null);
            }
        }

        private void DocPago_Disarm_Click(object? sender, EventArgs e)
        {
            DialogResult res = "Desea quitar el comprobante de la Boleta?".Question(MessageBoxButtons.YesNo);
            if (res == DialogResult.No) return;

            DocPagoModel? model = sender as DocPagoModel;
            DocPagoBusiness bDocPago = new();
            VentaDocPagoBusiness bVentaDocPago = new();
            VentaBusiness bVenta = new();

            VentaDocPagoModel VentaDocPago = new() { CoEmpresa = Model.CoEmpresa, CoVentaDocPago = model.VentaDocPago.CoVentaDocPago };
            bVentaDocPago.Delete(VentaDocPago);
            bVenta.UpdateMonto(new VentaModel() { CoEmpresa = Model.CoEmpresa, CoVenta = model.VentaDocPago.CoVenta });

            GetById();
            if (eRefreshParent != null) eRefreshParent(sender, new() { Model = model });
            this.Success("Se actualizo el registro.");

        }



        private void OnRefreshDocPago(object? sender, EventArgs e)
        {
            GetAllDocPago();
            if (eRefreshParent != null) eRefreshParent(null, null);
        }

        public void OnVentaDocPagoSelect(object? sender, EventArgs e)
        {
            DocPagoModel? docPago = (DocPagoModel?)sender;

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

            if (eRefreshParent != null) eRefreshParent(sender, new() { Model = docPago });
            this.Success("Se actualizo el registro.");
        }


        private void BtnVentaRepetido_Click(object? sender, EventArgs e)
        {
            VentaBusiness bVenta = new();
            CreditoModel? venta = bVenta.GetByUnique(new VentaModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoTipoDocumentoTributario = CoTipoDocumentoTributario.SelectedValue.Text().Num(),
                NuDocumento = NuDocumento.Text.Num()
            });

            if (venta != null)
            {
                string str = string.Concat("El documento N° ", venta.Venta.NuDocumento, " de fecha: ", venta.Venta.FeDocumento.FechaHora(), " ya existe, el cliente es: ", venta.Cliente.NoNombreCompleto, ", el lote es: ", venta.Lote.NuLote, " Mz. ", venta.Lote.NoManzana, ", codigo de credito: ", venta.CoCredito);
                this.Info(str);
            }
            else
            {
                "Documento no existe".Answer();
            }
        }


    }
}

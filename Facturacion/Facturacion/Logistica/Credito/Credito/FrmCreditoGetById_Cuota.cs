using Logistica.Credito.Cuota;
using Logistica.Credito.Venta;
using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Control.GridModel;
using static Mozo.Control.GridModel.HeaderModel;

namespace Logistica.Credito.Credito
{
    partial class FrmCreditoGetById
    {
        public void Cuota_Actualiza_Click(object? sender, EventArgs e) => GetAllCuota();

        public void Venta_EstReg_Click(object? sender, EventArgs e)
        {
            VentaModel? ventaAnulada = (VentaModel?)sender;
            if (ventaAnulada.CoTipoDocumentoTributario == EnuTipoGeneral.Contabilidad.DocumentoTributario.NotaCredito || ventaAnulada.CoVentaRef > 0) return;
            FrmCoEstReg frm = new(new()
            {
                CoEmpresa = ventaAnulada.CoEmpresa,
                Id = ventaAnulada.CoVenta,
                CoEstReg = ventaAnulada.CoEstReg
            });
            frm.ModelParent = ventaAnulada;

            if (ventaAnulada.CoEstReg == 0) frm.FlRemoveInactivo = true;
            if (ventaAnulada.CoEstReg == 1) frm.FlRemoveActivo = true;

            frm.eRefreshState += OnCreateNotaCredito;
            Formu.Show(frm, this.MdiParent);
        }
        private void OnCreateNotaCredito(object? sender, EventArgsModel e)
        {
            CuotaBusiness bCuota = new();
            VentaBusiness bVenta = new();
            CuotaVentaBusiness bCuotaVenta = new();
            DocPagoBusiness bDocPago = new();

            BaseModel? modelEstReg = (BaseModel?)e.Model;
            VentaModel? ventaAnulada = (VentaModel?)e.ModelParent;
            ventaAnulada.CoEstReg = modelEstReg.CoEstReg;

            if (ventaAnulada.CoEstReg == 0)
            {
                VentaModel notaCredito = new()
                {
                    CoEmpresa = ventaAnulada.CoEmpresa,
                    CoProyecto = ventaAnulada.CoProyecto,
                    CoEtapa = ventaAnulada.CoEtapa,
                    CoCredito = ventaAnulada.CoCredito,
                    CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.NotaCredito,
                    CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
                };
                FrmVentaGetById frm = new(notaCredito);
                frm.VentaAnulada = ventaAnulada;
                frm.eRefreshParent += OnRefreshCuota;
                Formu.Show(frm, this.MdiParent);
            }
            else
            {

                bVenta.DeleteById(new() { CoEmpresa = ventaAnulada.CoEmpresa, CoVenta = ventaAnulada.CoNotaCredito });
                bVenta.DeleteById(new() { CoEmpresa = ventaAnulada.CoEmpresa, CoVenta = ventaAnulada.CoVentaReemplazo });

                foreach (DocPagoModel item in bDocPago.GetAllByVenta(new() { CoEmpresa = ventaAnulada.CoEmpresa, CoVenta = ventaAnulada.CoNotaCredito }).ToList())
                {
                    bDocPago.Delete(item);
                }
                foreach (CuotaVentaModel item in bCuotaVenta.GetAllByVenta(new() { CoEmpresa = ventaAnulada.CoEmpresa, CoVenta = ventaAnulada.CoNotaCredito }).ToList())
                {
                    bCuotaVenta.Delete(item);
                }
                foreach (CuotaVentaModel item in bCuotaVenta.GetAllByVenta(new CuotaVentaModel() { CoEmpresa = ventaAnulada.CoEmpresa, CoVenta = ventaAnulada.CoVenta }).ToList())
                {
                    bCuota.Verify(new CuotaModel() { CoEmpresa = item.CoEmpresa, CoCuota = item.CoCuota });
                }

                bVenta.UpdateVentaReemplazo(new()
                {
                    CoEmpresa = ventaAnulada.CoEmpresa,
                    CoVenta = ventaAnulada.CoVenta,
                    CoVentaReemplazo = null
                });

                bVenta.UpdateNotaCredito(new()
                {
                    CoEmpresa = ventaAnulada.CoEmpresa,
                    CoVenta = ventaAnulada.CoVenta,
                    CoMotivo = null,
                    CoNotaCredito = null
                });
                bVenta.UpdateState(new VentaModel()
                {
                    CoEmpresa = ventaAnulada.CoEmpresa,
                    CoVenta = ventaAnulada.CoVenta,
                    CoEstReg = ventaAnulada.CoEstReg
                });
                GetById();
            }
        }

        private void GrdCuotaConfig()
        {
            MasterDetailSettingModel mDS = new();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnCuotaOpcion_Click;
            BtnNuevo.Text = "Nuevo";
            mDS.SettingMaster.ButtonLst.Add(BtnNuevo);

            Button BtnExporta = new Button();
            BtnExporta.Click += BtnCuotaExporta_Click;
            BtnExporta.Text = "Exportar";
            mDS.SettingMaster.ButtonLst.Add(BtnExporta);

            Button BtnActivo = new Button();
            BtnActivo.Click += Venta_New_Click;
            BtnActivo.Text = "Nuevo Boleta";
            BtnActivo.Width = 150;
            //BtnActivo.Name = "BtnCuotaEstado";
            //BtnActivo.Click += BtnCuotaEstado_Click;
            //BtnActivo.Text = "Todos";
            BtnActivo.Text = "Nueva Boleta";
            mDS.SettingMaster.ButtonLst.Add(BtnActivo);


            mDS.SettingMaster.HeaderLst = new(){
                new() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton },
                new() { Title="Concepto", Name= "NoTipoCuotaProcesoNuPeriodo", Col=1,TypeControl = eGrid.TypeControl.ColumnTooltip  },
                new() { Title="Amortización", Name= "SsAmortizacion",TypeData = eGrid.TypeData.Decimal, Col=1  },
                new() { Title="Interes", Name= "SsInteres", TypeData = eGrid.TypeData.Decimal, Col=1  },
                new() { Title="Mora", Name= "SsMora", TypeData = eGrid.TypeData.Decimal, Col=1  },
                new() { Title="Total", Name= "SsCuota", TypeData = eGrid.TypeData.Decimal, Col=1  },
                new() { Title="Vencimiento", Name= "FeVencimiento",TypeData = eGrid.TypeData.Date, Col=1  },
                new() { Title="Cancelado", Name= "CuotaVenta.SsMonto",TypeData = eGrid.TypeData.Decimal, Col=1  },
                new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Cuota_Edit_Click, Event_Paint = Cuota_Edit_Paint },
                //new() {Name = "New",  TypeControl = eGrid.TypeControl.NewButton, Event_Click = Venta_New_Click },
                new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = Cuota_Delete_Click, Event_Paint = Cuota_Delete_Paint }
            };

            mDS.SettingMaster.FlDetails = 1;
            mDS.SettingMaster.ShowRefresh = true;
            mDS.SettingMaster.Title = "Listado de Montos por Pagar";

            mDS.SettingMaster.Event.Row_Paint += Cuota_Row_Paint;
            mDS.SettingMaster.Event.Tooltip_Paint += Cuota_Tooltip_Paint;
            GrdCuota.Actualiza_Click += Cuota_Actualiza_Click;

            mDS.SettingDetailList.Add(
                new GridSettingModel()
                {
                    HeaderLst = new() {
                        new() { Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click = Venta_EstReg_Click },
                        new() { Title="Fecha", Name= "FeDocumento", Col=1, TypeData= eGrid.TypeData.Date,TypeControl = eGrid.TypeControl.ColumnTooltip  },
                        new() { Title="Tipo", Name= "NoTipoDocumentoTributario", Col=1  },
                        new() { Title="Documento", Name= "NoDocumento", Col=1, TypeControl = eGrid.TypeControl.ComboBox, GetCombo = OnComBoVenta, Event_SelectionChange= CoVenta_SelectedValue   },
                        new() { Title="Monto", Name= "SsMonto", Col=1, TypeData = eGrid.TypeData.Decimal  },
                        new() { Title="Monto asignado", Name= "CuotaVenta.SsMonto", Col=1, TypeData = eGrid.TypeData.Decimal  },
                        new() {Name = "Replace",  TypeControl = eGrid.TypeControl.ReplaceButton, ToolTip="Reemplazar Boleta", Event_Click = Venta_Reemplaza_Clik, Event_Paint = Venta_Reemplaza_Paint  },
                        new() {Name = "Disarm",  TypeControl = eGrid.TypeControl.DisarmButton , Event_Click = Venta_Disarm_Clik,Event_Paint = Venta_Disarm_Paint  }
                    },
                    NameSource = "VentaLst",
                    Title = "Comprobantes",
                    Event = new() { Row_Paint = Venta_Row_Paint, Tooltip_Paint = Venta_Tooltip_Paint }
                    //Venta_Row_Paint
                }
             );

            //mDS.SettingDetailList.Add(
            //   new GridSettingModel()
            //   {
            //       HeaderLst = new List<HeaderModel> {
            //            new() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton },
            //            new() { Title="Fecha", Name= "FeDocumento", Col=1, TypeData= eGrid.TypeData.Date },
            //            new() { Title="Tipo", Name= "NoTipoDocumentoTributario", Col=1  },
            //            new() { Title="Documento", Name= "NuDocumento", Col=1  },
            //            new() { Title="Monto", Name= "CuotaVenta.SsMonto", Col=1  },
            //            new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = CuotaDelete_Click },
            //            new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = CuotaEdit_Click }
            //       },
            //       NameSource = "ComprobanteLst",
            //       Title = "Comprobantes"
            //   }
            //); 

            GrdCuota.Setting(mDS);

        }

        private void Venta_Disarm_Paint(object? sender, GridEventArgs e)
        {
            if (e.Button != null)
            {
                VentaModel? model = e.Model as VentaModel;
                if (model.CoVentaRef > 0)
                {
                    e.Button.Blank();
                }
                else
                {
                    if (model.CoNotaCredito > 0 || model.CoVentaReemplazo > 0)
                    {
                        e.Button.Blank();
                    }
                }
            }
        }

        private void Venta_Tooltip_Paint(object? sender, GridEventArgs e)
        {
            DataGridViewCell cell = e.Cell;
            if (cell != null)
            {
                VentaModel? model = (VentaModel?)e.Model;

                if (e.ColName == "FeDocumento")
                {
                    if (model.TxDescripcion.NoNulo())
                    {
                        ((TextAndImageCell)cell).Image = Properties.Resources.Tooltip;
                        cell.ToolTipText = model.TxDescripcion;
                    }
                }
            }
        }

        private void GrdCuota_Actualiza_Click(object? sender, EventArgs e) => GetAllCuota();

        private void Venta_Reemplaza_Paint(object? sender, GridEventArgs e)
        {
            if (e.Button != null)
            {
                VentaModel? model = e.Model as VentaModel;
                if (model.CoVentaRef > 0)
                {
                    e.Button.Blank();
                }
                else
                {
                    if (!(model.CoNotaCredito > 0 && model.CoVentaReemplazo == null))
                    {
                        e.Button.Blank();
                    }
                }
            }
        }

        private void Venta_Reemplaza_Clik(object? sender, EventArgs e)
        {
            VentaModel? ventaAnulada = (VentaModel?)sender;
            VentaModel model = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoEtapa = Model.CoEtapa,
                CoCredito = Model.CoCredito,
                CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.Boleta,
                CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
            };

            FrmVentaGetById frm = new(null);
            frm.VentaAnulada = ventaAnulada;
            frm.VentaReemplazo = model;
            frm.eRefreshParent += OnRefreshVenta;
            Formu.Show(frm, this.MdiParent);
        }

        private void Venta_Disarm_Clik(object? sender, EventArgs e)
        {
            VentaModel? model = sender as VentaModel;
            Disarm(model);
        }
        public void Disarm(VentaModel? venta)
        {
            if ("¿Esta seguro de remover la Boleta?".Question(MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                CuotaVentaBusiness bCuotaVenta = new();
                CuotaBusiness bCuota = new();
                bCuotaVenta.Delete(new CuotaVentaModel() { CoEmpresa = venta.CoEmpresa, CoCuotaVenta = venta.CuotaVenta?.CoCuotaVenta });
                bCuota.Verify(new CuotaModel() { CoEmpresa = venta.CoEmpresa, CoCuota = venta.CuotaVenta?.CoCuota });
                this.Info("Se removio la Boleta");
                GetById();
            }
        }
        //private int oo = 0;   
        private void CoVenta_SelectedValue(object? sender, GridEventArgs e)
        {
            //oo = oo + 1;
            //BtnCreditoSale.Text = (oo).Text(); ;
            VentaModel? ventaParent = (VentaModel?)e.ModelParent;
            VentaModel? venta = (VentaModel?)e.Model;
            VentaBusiness bVenta = new();
            CuotaVentaBusiness bCuotaVenta = new();

            CuotaBusiness bCuota = new();
            venta = bVenta.GetById(venta);

            if (venta == null)
            {
            }
            else
            {
                CuotaModel Cuota = bCuota.GetById(new CuotaModel() { CoEmpresa = ventaParent?.CoEmpresa, CoCuota = ventaParent?.CuotaVenta?.CoCuota });

                List<CuotaVentaModel> CuotaVentaLst = bCuotaVenta.GetAllByVenta(new CuotaVentaModel()
                {
                    CoEmpresa = venta.CoEmpresa,
                    CoVenta = venta.CoVenta
                }).ToList();

                //CuotaVentaModel? CuotaVenta = CuotaVentaLst.FirstOrDefault(x => x.CoCuota == Cuota.CoCuota);

                if (CuotaVentaLst != null)
                {
                    venta.SsMontoDisponible = (venta.SsMonto ?? 0) - (CuotaVentaLst.Sum(x => x.SsMonto) ?? 0);
                }
                else
                {
                    venta.SsMontoDisponible = venta.SsMonto ?? 0;
                }

                decimal SsMontoDisponible = venta.SsMontoDisponible ?? 0;
                decimal SsMontoAsignar = 0;
                if (venta.SsMontoDisponible <= Cuota.SsCuotaDebe)
                {
                    SsMontoAsignar = venta.SsMontoDisponible ?? 0;
                }
                else
                {
                    SsMontoAsignar = Cuota.SsCuotaDebe ?? 0;
                }


                if (SsMontoAsignar <= 0)
                {
                    //"El Monto debe se Mayo que Cero.".showWarning(); return;
                }

                if (venta.SsMontoDisponible < SsMontoAsignar)
                {
                    this.Warning("El monto ingresado debe ser menor o igual al monto disponible."); return;
                }

                if (SsMontoAsignar > venta.SsMonto)
                {
                    this.Warning("El monto ingresado es mayor a monto requerido."); return;
                }

                venta.SsMontoDisponible = SsMontoAsignar;

                CuotaVentaSelect(venta, ventaParent);
            }
        }
        private ComboBoxSettingModel OnComBoVenta()
        {
            VentaBusiness bVenta = new();
            List<VentaModel> VentaLst = bVenta.GetAllSinUsoByCredito(new VentaModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.Boleta
            }).ToList();
            bVenta.Dispose(); bVenta = null;
            return new()
            {
                DataSource = VentaLst,
                DisplayMember = "NoVentaMonoSpace",
                ValueMember = "CoVenta"
            };
        }
        public void CuotaVentaSelect(VentaModel? venta, VentaModel? ventaParent)
        {
            //VentaModel venta = sender as VentaModel ?? new();
            CuotaVentaBusiness bCuotaVenta = new();
            CuotaBusiness bCuota = new();
            CuotaVentaModel CuotaVenta = new CuotaVentaModel()
            {
                CoEmpresa = ventaParent?.CoEmpresa,
                CoProyecto = ventaParent?.CoProyecto,
                CoCredito = ventaParent?.CoCredito,
                CoCuota = ventaParent?.CuotaVenta?.CoCuota,
                CoVenta = venta.CoVenta,
                SsMonto = venta.SsMontoDisponible
            };
            CuotaVentaModel modelExist = bCuotaVenta.Exist(CuotaVenta);
            if (modelExist == null)
            {
                bCuotaVenta.Insert(CuotaVenta);
                bCuota.Verify(new CuotaModel() { CoEmpresa = CuotaVenta.CoEmpresa, CoCuota = CuotaVenta.CoCuota });
            }
            else
            {
                this.Info("Ya se registro el comprobante a este Pago, si quiere editar la cantida, elimine el registro y seleccionelo, con la opcion Comprobante Existente.");
            }
            GetById();
            //Refresh(null, null);
        }
        private void GetAllCuota()
        {
            CuotaBusiness bCuota = new();
            VentaBusiness bVenta = new();
            DocPagoBusiness bDocPago = new();
            int? CoEstReg = null;
            // Button? BtnCuotaEstado = GrdCuota.GetButton("BtnCuotaEstado");
            //if (BtnCuotaEstado != null)
            //{
            //    if (BtnCuotaEstado.Text == "Activos")
            //    {
            //        CoEstReg = 1;
            //    }
            //    else
            //    {
            //        CoEstReg = null;
            //    }
            //}


            List<CuotaModel> CuotaLst = bCuota.GetAll(new CuotaModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoEstReg = CoEstReg
            }).ToList();
            CuotaLst = CuotaLst.OrderBy(x => x.CoCuota).ToList();


            List<VentaModel> VentaLst = bVenta.GetAllByCuota(new VentaModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito
            }).ToList();
            VentaLst = VentaLst.OrderBy(y => y.CoVenta).ToList();


            //List<DocPagoModel> DocPagoLst = bDocPago.GetAllByCredito(new DocPagoModel()
            //{
            //    CoEmpresa = Model.CoEmpresa,
            //    CoCredito = Model.CoCredito
            //}).ToList();
            //DocPagoLst = DocPagoLst.OrderByDescending(y => y.FeOperacion).ToList();

            foreach (CuotaModel cuota in CuotaLst)
            {
                cuota.VentaLst = VentaLst.FindAll(x => x.CuotaVenta?.CoCuota == cuota.CoCuota);
                cuota.VentaLst.Add(new()
                {
                    CoEmpresa = cuota.CoEmpresa,
                    CoProyecto = cuota.CoProyecto,
                    CoCredito = cuota.CoCredito,
                    CuotaVenta = new() { SsMonto = cuota.VentaLst.Sum(x => x.CuotaVenta?.SsMonto), CoCuota = cuota.CoCuota },
                    FlFooter = 1
                });
            }


            if (CuotaLst.Count() > 0)
            {
                CuotaLst.Add(new()
                {
                    SsAmortizacion = CuotaLst.Where(y => y.CoEstReg == 1).Sum(x => x.SsAmortizacion),
                    SsInteres = CuotaLst.Where(y => y.CoEstReg == 1).Sum(x => x.SsInteres),
                    SsMora = CuotaLst.Where(y => y.CoEstReg == 1).Sum(x => x.SsMora),
                    CuotaVenta = new() { SsMonto = CuotaLst.Where(y => y.CoEstReg == 1).Sum(x => x.CuotaVenta?.SsMonto) }, //= CuotaLst.Where(y => y.CoEstReg == 1).Sum(x => x.SsMora),
                    //CuotaVenta.SsMonto
                    FlFooter = 1
                });
            }

            GrdCuota.Bind(CuotaLst);
        }

        private void Cuota_Tooltip_Paint(object? sender, GridEventArgs e)
        {
            DataGridViewCell cell = e.Cell;
            if (cell != null)
            {
                CuotaModel model = (CuotaModel)e.Model;

                if (e.ColName == "NoTipoCuotaProcesoNuPeriodo")
                {
                    if (model.TxDescripcion.NoNulo())
                    {
                        ((TextAndImageCell)cell).Image = Properties.Resources.Tooltip;
                        cell.ToolTipText = model.TxDescripcion;
                    }
                }
            }
        }

        private void BtnCuotaEstado_Click(object? sender, EventArgs e)//???
        {
            Button? BtnCuotaEstado = (Button)sender;
            if (BtnCuotaEstado != null)
            {
                if (BtnCuotaEstado.Text == "Activos")
                {

                    BtnCuotaEstado.Text = "Todos";
                }
                else
                {
                    BtnCuotaEstado.Text = "Activos";
                }
                GetAllCuota();
            }
        }

        public void Cuota_Row_Paint(object? sender, GridEventArgs e)
        {
            if (e.Row != null)
            {
                CuotaModel? model = e.Model as CuotaModel;
                if (model.FlPagado == 0)
                {
                    DateTime? FeVencimiento = model.FeVencimiento.StringToDateTime();
                    if (FeVencimiento != null)
                    {
                        TimeSpan Diff_dates = ((DateTime)FeVencimiento).Subtract(DateTime.Now);

                        if (Diff_dates.Days < 0)
                        {
                            e.Row.Cells["FeVencimiento"].Style.ForeColor = Color.Red;
                            //e.Row.Cells["FeVencimiento"].Style.BackColor = Color.LightPink;
                        }
                    }
                }
                else if (model.FlPagado == 1)
                {
                    e.Row.DefaultCellStyle.ForeColor = Color.Blue;
                }
            }
        }

        public void Venta_Row_Paint(object? sender, GridEventArgs e)
        {
            if (e.Row != null)
            {
                VentaModel? model = (VentaModel?)e.Model;
                if (model.CoEstReg == 0)
                {
                    e.Row.DefaultCellStyle.ForeColor = Color.Red;
                }
            }
        }


        public void Cuota_Edit_Paint(object? sender, GridEventArgs e)
        {
            if (e.Button != null)
            {
                CuotaModel? model = e.Model as CuotaModel;
                if (model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Cuota)
                {
                    if (model.CoCuotaEditableActual == model.CoCuota || model.CoCuotaEditableSiguiente == model.CoCuota)
                    {

                    }
                    else
                    {
                        e.Button.Blank();
                    }
                }

                if (model.CoCuota == null)
                {
                    e.Button.Blank();
                }

                if (Model.CuotaProceso.CoCuotaProceso != model.CoCuotaProceso)
                {
                    e.Button.Blank();
                }

                if (model.CoEstReg == 0)
                {

                    e.Button.Blank();
                }
            }

            if (e.Row != null)
            {
                CuotaModel? model = e.Model as CuotaModel;
                if (model.FlPagado == 0)
                {
                    DateTime? FeVencimiento = model.FeVencimiento.StringToDateTime();
                    if (FeVencimiento != null)
                    {
                        TimeSpan Diff_dates = ((DateTime)FeVencimiento).Subtract(DateTime.Now);

                        if (Diff_dates.Days < 0)
                        {
                            e.Row.Cells["FeVencimiento"].Style.ForeColor = Color.Red;
                        }
                    }


                }
                else if (model.FlPagado == 1)
                {
                    e.Row.Cells["SsCuota"].Style.ForeColor = Color.Blue;
                }
                else
                {
                    e.Row.Cells["SsCuota"].Style.ForeColor = Color.Red;
                }

                if (model.Venta?.CoEstReg == 0)
                {
                    e.Row.Cells["CuotaVenta.SsMonto"].Style.ForeColor = Color.Red;
                }

            }


        }
        public void Cuota_Delete_Paint(object? sender, GridEventArgs e)
        {
            if (e.Button != null)
            {
                CuotaModel? model = e.Model as CuotaModel;
                if (model.CoTipoCuota == EnuTipoGeneral.Urbano.TipoCuota.Cuota)
                {
                    e.Button.Blank();
                }

                if (model.CoCuota == null)
                {
                    e.Button.Blank();
                }

                if (Model.CuotaProceso.CoCuotaProceso != model.CoCuotaProceso)
                {
                    e.Button.Blank();
                }

                if (model.CoEstReg == 0)
                {

                    e.Button.Blank();
                }
            }
        }

        public void Cuota_Edit_Click(object? sender, EventArgs e)
        {
            CuotaModel? model = sender as CuotaModel;
            model.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;

            FrmCuotaGetById frm = new(model);
            frm.Refresh += new EventHandler(OnRefreshCuota);
            Formu.Show(frm, this.MdiParent);
        }

        public void Cuota_Delete_Click(object? sender, EventArgs e)
        {
            CuotaModel? model = sender as CuotaModel;
            CuotaBusiness bCuota = new();
            bCuota.Delete(model);
            this.Info("Se elimino la Cuota.");
            GetById();
        }

        public void OnRefreshCuota(object? sender, EventArgs e)
        {
            GetById();
        }
        private void BtnCuotaSale_Click(object? sender, EventArgs e) => this.Hide2();

        private void BtnCuotaOpcion_Click(object? sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            Point ptLowerLeft = new Point(0, btnSender.Height);
            ptLowerLeft = btnSender.PointToScreen(ptLowerLeft);
            MnuCuotaNuevo.Show(ptLowerLeft);
        }

        private CuotaModel GetCuotaModel()
        {
            return new CuotaModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoEtapa = Model.CoEtapa,
                CoCredito = Model.CoCredito,
                CoCuotaProceso = Model.CuotaProceso.CoCuotaProceso,
                //CoTipoCuota = EnuTipoGeneral.Urbano.TipoCuota.Inicial,
                CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
            };
        }

        private void MnuCuotaNuevoPenalidad_Click(object? sender, EventArgs e)
        {
            CuotaModel model = GetCuotaModel();
            model.CoTipoCuota = EnuTipoGeneral.Urbano.TipoCuota.Penalidad;

            FrmCuotaGetById frm = new(model);
            frm.Refresh += new EventHandler(OnRefreshCuota);
            Formu.Show(frm, this.MdiParent);
        }
        private void MnuCuotaNuevoInicial_Click(object? sender, EventArgs e)
        {
            CuotaModel model = GetCuotaModel();
            model.CoTipoCuota = EnuTipoGeneral.Urbano.TipoCuota.Inicial;

            FrmCuotaGetById frm = new(model);
            frm.Refresh += new EventHandler(OnRefreshCuota);
            Formu.Show(frm, this.MdiParent);
        }

        private void MnuCuotaNuevoSeparacion_Click(object? sender, EventArgs e)
        {
            CuotaModel model = GetCuotaModel();
            model.CoTipoCuota = EnuTipoGeneral.Urbano.TipoCuota.Separación;
            FrmCuotaGetById frm = new(model);
            frm.Refresh += new EventHandler(OnRefreshCuota);
            Formu.Show(frm, this.MdiParent);
        }

        private void MnuCuotaNuevoAbono_Click(object? sender, EventArgs e)
        {
            CuotaModel model = GetCuotaModel();
            model.CoTipoCuota = EnuTipoGeneral.Urbano.TipoCuota.Abono;

            FrmCuotaGetById frm = new(model);
            frm.Refresh += new EventHandler(OnRefreshCuota);
            Formu.Show(frm, this.MdiParent);
        }

        //private void MnuCuotaNuevoInicial_Click(object sender, EventArgs e)
        //{
        //}
        //private void MnuCuotaNuevoSeparacion_Click(object sender, EventArgs e)
        //{

        //}

    }
}

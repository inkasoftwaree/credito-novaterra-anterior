using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

using static Mozo.Control.GridModel;

namespace Logistica.Credito.CreditoConsulta
{
    partial class FrmCreditoGetById
    {
        public void Cuota_Actualiza_Click(object? sender, EventArgs e) => GetAllCuota();




        private void GrdCuotaConfig()
        {
            MasterDetailSettingModel mDS = new();

            Button BtnExporta = new Button();
            BtnExporta.Click += BtnCuotaExporta_Click;
            BtnExporta.Text = "Exportar";
            mDS.SettingMaster.ButtonLst.Add(BtnExporta);

            mDS.SettingMaster.HeaderLst = new(){
                new() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton },
                new() { Title="Concepto", Name= "NoTipoCuotaProcesoNuPeriodo", Col=1,TypeControl = eGrid.TypeControl.ColumnTooltip  },
                new() { Title="Amortización", Name= "SsAmortizacion",TypeData = eGrid.TypeData.Decimal, Col=1  },
                new() { Title="Interes", Name= "SsInteres", TypeData = eGrid.TypeData.Decimal, Col=1  },
                new() { Title="Mora", Name= "SsMora", TypeData = eGrid.TypeData.Decimal, Col=1  },
                new() { Title="Total", Name= "SsCuota", TypeData = eGrid.TypeData.Decimal, Col=1  },
                new() { Title="Vencimiento", Name= "FeVencimiento",TypeData = eGrid.TypeData.Date, Col=1  },
                new() { Title="Cancelado", Name= "CuotaVenta.SsMonto",TypeData = eGrid.TypeData.Decimal, Col=1  }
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
                        new() { Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton },
                        new() { Title="Fecha", Name= "FeDocumento", Col=1, TypeData= eGrid.TypeData.Date,TypeControl = eGrid.TypeControl.ColumnTooltip  },
                        new() { Title="Tipo", Name= "NoTipoDocumentoTributario", Col=1  },
                        new() { Title="Documento", Name= "NoDocumento", Col=1 },
                        new() { Title="Monto", Name= "SsMonto", Col=1, TypeData = eGrid.TypeData.Decimal  },
                        new() { Title="Monto asignado", Name= "CuotaVenta.SsMonto", Col=1, TypeData = eGrid.TypeData.Decimal  }
                    },
                    NameSource = "VentaLst",
                    Title = "Comprobantes",
                    Event = new() { Row_Paint = Venta_Row_Paint, Tooltip_Paint = Venta_Tooltip_Paint }
                    //Venta_Row_Paint
                }
             );



            GrdCuota.Setting(mDS);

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







        public void OnRefreshCuota(object? sender, EventArgs e)
        {
            GetById();
        }
        private void BtnCuotaSale_Click(object? sender, EventArgs e) => this.Hide2();







    }
}

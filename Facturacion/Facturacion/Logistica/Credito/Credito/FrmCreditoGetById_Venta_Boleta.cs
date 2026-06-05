using Logistica.Credito.Venta;
using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Credito
{
    partial class FrmCreditoGetById
    {
        public void GrdVenta_Actualiza_Click(object? sender, EventArgs e) => GetAllBoleta();
        private void GrdDocumentoConfig()
        {

            VentaModel Venta = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoTipoDocumentoTributario = EnuTipoGeneral.Contabilidad.DocumentoTributario.Boleta
            };

            MasterDetailSettingModel mDS = new();
            Button BtnNuevo = new()
            {
                Text = "Nuevo",
                Tag = Venta
            };
            BtnNuevo.Click += Venta_New_Click;
            mDS.SettingMaster.ButtonLst.Add(BtnNuevo);

            mDS.SettingMaster.HeaderLst = new() {
              new() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton },
              new() { Title="Tipo", Name= "NoTipoDocumentoTributario", Col=1, TypeControl=eGrid.TypeControl.ColumnTooltip },
              new() { Title="Documento", Name= "NoDocumento", Col=1 },
              new() { Title="Fecha", Name= "FeDocumento", Col=1, TypeData = eGrid.TypeData.Date },
              new() { Title="Monto", Name= "SsMonto", Col=1, TypeData = eGrid.TypeData.Decimal },
              new() { Title="Nota Crédito", Name= "NotaCredito.NuDocumento", Col=1},
              new() { Title="Boleta Reemplazo", Name= "VentaReemplazo.NuDocumento", Col=1},
              new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click =Venta_Delete_Clik, Event_Paint = Venta_Delete_Paint  },
              new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click =Venta_Edit_Click, Event_Paint = Venta_Edit_Paint  }
            };

            mDS.SettingDetailList.Add(
             new GridSettingModel()
             {
                 HeaderLst = new() {
                    //new() { Title="Medio", Name= "NoMedioPago", Col=1  },
                    new() { Title="Fecha", Name= "FeOperacion", Col=1, TypeData= eGrid.TypeData.Date,TypeControl=eGrid.TypeControl.ColumnTooltip },
                    new() { Title="Banco", Name= "NoBancoSigla", Col=1  },
                    new() { Title="Operación", Name= "NuOperacion", Col=1  },
                    new() { Title="POST", Name= "NuOperacion2", Col=1  },
                    new() { Title="Monto", Name= "SsMonto", Col=1, TypeData = eGrid.TypeData.Decimal  }
                 },
                 NameSource = "DocPagoLst",
                 Title = "Recibos",
                 Event = { Tooltip_Paint = GrdDocPago_Tooltip_Paint }

             });

            mDS.SettingMaster.ShowRefresh = true;
            mDS.SettingMaster.FlDetails = 1;
            mDS.SettingMaster.Title = "Listado de Comprobantes";

            mDS.SettingMaster.Event.Row_Paint += GrdVenta_Row_Paint;
            mDS.SettingMaster.Event.Tooltip_Paint += GrdVenta_Tooltip_Paint;
            GrdDocumento.Actualiza_Click += GrdVenta_Actualiza_Click;

            GrdDocumento.Setting(mDS);

        }


        private void GrdDocPago_Tooltip_Paint(object? sender, GridEventArgs e)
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
        private void GetAllBoleta()
        {
            VentaBusiness bVenta = new();
            DocPagoBusiness bDocPago = new();
            VentaModel Venta = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito
            };

            List<VentaModel> VentaLst = bVenta.GetAllByCredito(Venta).ToList();
            VentaLst = VentaLst.OrderByDescending(x => x.FeDocumento).ToList();

            List<DocPagoModel> DocPagoLst = bDocPago.GetAllByCredito(new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito
            }).ToList();


            foreach (VentaModel item in VentaLst)
            {
                item.DocPagoLst = DocPagoLst.FindAll(x => x.VentaDocPago?.CoVenta == item.CoVenta);
                DocPagoModel footer = new()
                {
                    SsMonto = item.DocPagoLst.Sum(x => x.SsMonto),
                    FlFooter = 1
                };
                //footer.NuOperacion = "Totales";
                item.DocPagoLst.Add(footer);
            }

            if (VentaLst.Count() > 0)
            {
                VentaModel footer = new()
                {
                    SsMonto = VentaLst.Sum(x => x.SsMonto),
                    FlFooter = 1
                };
                footer.NoTipoDocumentoTributarioSigla = "Totales";
                VentaLst.Add(footer);
            }
            GrdDocumento.Bind(VentaLst);
        }

        private void GrdVenta_Row_Paint(object? sender, GridEventArgs e)
        {
            if (e.Row != null)
            {
                VentaModel? model = (VentaModel)e.Model;
                if (model.CoEstReg == 0)
                {
                    e.Row.DefaultCellStyle.ForeColor = Color.Red;
                }

            }
        }

        private void GrdVenta_Tooltip_Paint(object? sender, GridEventArgs e)
        {
            DataGridViewCell cell = e.Cell;
            if (cell != null)
            {
                VentaModel model = (VentaModel)e.Model;

                if (e.ColName == "NoTipoDocumentoTributario")
                {
                    if (model.TxDescripcion.NoNulo())
                    {
                        ((TextAndImageCell)cell).Image = Properties.Resources.Tooltip;
                        cell.ToolTipText = model.TxDescripcion;
                    }
                }
            }
        }


        public void Venta_Edit_Paint(object? sender, GridEventArgs e)
        {
            if (e.Button != null)
            {
                VentaModel? model = e.Model as VentaModel;
                if (model.CuotaVenta != null)
                {
                    if (model.CuotaVenta.CoCuota > 0)
                    {
                        e.Button.Blank();
                    }
                }
            }
        }
        public void Venta_Delete_Paint(object? sender, GridEventArgs e)
        {
            if (e.Button != null)
            {
                VentaModel? model = e.Model as VentaModel;
                if (model.CuotaVenta != null)
                {
                    if (model.CuotaVenta.CoCuota > 0)
                    {
                        e.Button.Blank();
                    }
                }
            }
        }

        public void Venta_Edit_Click(object? sender, EventArgs e)
        {
            VentaModel? model = sender as VentaModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmVentaGetById frm = new(model);
            frm.eRefreshParent += OnRefreshVenta;
            Formu.Show(frm, this.MdiParent);
        }

        public void Venta_Delete_Clik(object? sender, EventArgs e)
        {
            VentaModel? model = sender as VentaModel;
            VentaBusiness bVenta = new();
            bVenta.DeleteById(model);
            GetById();

            this.Info("Se elimino el Documento.");
        }


        private void Venta_New_Click(object? sender, EventArgs e)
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
            Formu.Show(frm, this.MdiParent);
        }



        public void OnRefreshVenta(object? sender, EventArgsModel e) => GetById();

        private void BtnVentaSale_Click(object? sender, EventArgs e) => this.Hide2();

    }
}

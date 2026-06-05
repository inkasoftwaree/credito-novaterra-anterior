using Logistica.Credito.DocPago;
using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Credito
{
    partial class FrmCreditoGetById
    {
        public void DocPago_Actualiza_Click(object? sender, EventArgs e) => GetAllDocPago();

        private void GrdDocPagoConfig()
        {
            MasterDetailSettingModel mDS = new();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += DocPago_New_Click;
            BtnNuevo.Text = "Nuevo";
            mDS.SettingMaster.ButtonLst.Add(BtnNuevo);

            mDS.SettingMaster.HeaderLst = new(){
                 new() { Title="Fecha", Name= "FeOperacion", Col=1,TypeData = eGrid.TypeData.Date, TypeControl=eGrid.TypeControl.ColumnTooltip},
                new() { Title="Banco", Name= "NoBancoSigla", Col=1},
                new() { Title="Operación", Name= "NuOperacion", Col=1},
                new() { Title="POS-Autorización", Name= "NuOperacion2", Col=1},
                new() { Title="Monto", Name= "SsMonto", Col=1,TypeData = eGrid.TypeData.Decimal},
                new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = DocPago_Edit_Click, Event_Paint = DocPago_Edit_Paint },
                new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = DocPago_Delete_Click, Event_Paint = DocPago_Delete_Paint }
            };

            mDS.SettingMaster.ShowRefresh = true;
            mDS.SettingMaster.Title = "Listado de Recibos";

            mDS.SettingMaster.Event.Tooltip_Paint += DocPago_Tooltip_Paint;
            GrdDocPago.Actualiza_Click += DocPago_Actualiza_Click;

            GrdDocPago.Setting(mDS);

        }

        private void DocPago_New_Click(object? sender, EventArgs e)
        {

        }

        private void GetAllDocPago()
        {
            DocPagoBusiness bDocPago = new();
            DocPagoModel DocPago = new()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCredito = Model.CoCredito,
                CoCreditoRef = Model.CoCreditoRef
            };
            List<DocPagoModel> lst = bDocPago.GetAllByCredito(DocPago).ToList();
            lst = lst.OrderByDescending(x => x.FeOperacion).ToList();
            if (lst.Count() > 0)
            {
                DocPagoModel footer = new()
                {
                    SsMonto = lst.Sum(x => x.SsMonto),
                    FlFooter = 1
                };

                lst.Add(footer);
            }
            GrdDocPago.Bind(lst);
        }

        private void DocPago_Tooltip_Paint(object? sender, GridEventArgs e)
        {
            DataGridViewCell cell = e.Cell;
            if (cell != null)
            {
                DocPagoModel model = (DocPagoModel)e.Model;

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


        public void DocPago_Edit_Paint(object? sender, GridEventArgs e)
        {
            if (e.Button != null)
            {
                DocPagoModel? model = e.Model as DocPagoModel;
                if (model.VentaDocPago?.CoVenta > 0)
                {
                    e.Button.Blank();
                }
            }
        }

        public void DocPago_Delete_Paint(object? sender, GridEventArgs e)
        {
            if (e.Button != null)
            {
                DocPagoModel? model = e.Model as DocPagoModel;
                if (model.VentaDocPago?.CoVenta > 0)
                {
                    e.Button.Blank();
                }
            }
        }

        public void DocPago_Edit_Click(object? sender, EventArgs e)
        {
            DocPagoModel? model = sender as DocPagoModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;
            FrmDocPagoGetById frm = new(model);
            frm.eRefreshEdit += new EventHandler(RefreshDocPago);
            Formu.Show(frm, this.MdiParent);
        }
        public void DocPago_Delete_Click(object? sender, EventArgs e)
        {
            DocPagoModel? model = sender as DocPagoModel;
            DocPagoBusiness bDocPago = new();
            bDocPago.Delete(model);
            GetById();
        }
        public void RefreshDocPago(object? sender, EventArgs e) => GetById();

        private void BtnDocPagoSale_Click(object? sender, EventArgs e) => this.Hide2();
        //private void BtnDocPagoNuevo_Click(object sender, EventArgs e)
        //{
        //    DocPagoModel model = new()
        //    {
        //        CoEmpresa = Model.CoEmpresa,
        //        CoProyecto = Model.CoProyecto,
        //        CoCredito = Model.CoCredito,
        //        CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo
        //    };

        //    FrmDocPagoGetById frm = new(model);
        //    frm.Refresh += new EventHandler(RefreshDocPago);
        //    Formu.Show(frm, this.MdiParent);
        //}


    }
}

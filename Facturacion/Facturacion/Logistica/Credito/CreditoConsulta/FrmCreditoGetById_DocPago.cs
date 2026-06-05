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
        public void DocPago_Actualiza_Click(object? sender, EventArgs e) => GetAllDocPago();

        private void GrdDocPagoConfig()
        {
            MasterDetailSettingModel mDS = new();

            mDS.SettingMaster.HeaderLst = new(){
                 new() { Title="Fecha", Name= "FeOperacion", Col=1,TypeData = eGrid.TypeData.Date, TypeControl=eGrid.TypeControl.ColumnTooltip},
                new() { Title="Banco", Name= "NoBancoSigla", Col=1},
                new() { Title="Operación", Name= "NuOperacion", Col=1},
                new() { Title="POS-Autorización", Name= "NuOperacion2", Col=1},
                new() { Title="Monto", Name= "SsMonto", Col=1,TypeData = eGrid.TypeData.Decimal}
            };

            mDS.SettingMaster.ShowRefresh = true;
            mDS.SettingMaster.Title = "Listado de Recibos";

            mDS.SettingMaster.Event.Tooltip_Paint += DocPago_Tooltip_Paint;
            GrdDocPago.Actualiza_Click += DocPago_Actualiza_Click;

            GrdDocPago.Setting(mDS);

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


        public void RefreshDocPago(object? sender, EventArgs e) => GetById();

        private void BtnDocPagoSale_Click(object? sender, EventArgs e) => this.Hide2();



    }
}

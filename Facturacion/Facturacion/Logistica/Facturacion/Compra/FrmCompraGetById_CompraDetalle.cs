using Logistica.Facturacion.CompraDetalle;
using Logistica.Helper;

using Mozo.Control;
using Mozo.FacturacionBusiness;
using Mozo.Model;
using Mozo.Model.Facturacion;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Facturacion.Compra
{
    public partial class FrmCompraGetById
    {
        //Impuesto Selectivo al Consumo
        private void GrdCompraDetalleConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.ButtonLst = new List<Button>();
            st.ShowSearch = false;

            Button BtnNuevo = new Button();
            BtnNuevo.Click += CompraDetalle_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {
               new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click= CompraDetalle_EstReg_Click },

               new HeaderModel() { Title="Artículo", Name= "Articulo.NoArticuloCompletoCorto", Col=2 },
               new HeaderModel() { Title="Precio unitario", Name= "SsPrecio", Col=1, TypeData=eGrid.TypeData.Decimal },
               new HeaderModel() { Title="Descuento", Name= "SsDescuento", Col=1, TypeData = eGrid.TypeData.Decimal },
               new HeaderModel() { Title="Impuesto", Name= "SsImpuesto", Col=1, TypeData = eGrid.TypeData.Decimal },
               new HeaderModel() { Title="Qt", Name= "QtArticulo", Col=1, TypeData = eGrid.TypeData.Number },
               new HeaderModel() { Title="Precio total", Name= "SsPrecioTotal", Col=1, TypeData = eGrid.TypeData.Decimal },
               new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = CompraDetalle_Edit_Click },
               new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = CompraDetalle_Delete_Click }
            };

            GrdCompraDetalle.Titulo = "Detalle de la compra";

            GrdCompraDetalle.Config(st);
        }
        private void GetDetalleCompraAll()
        {
            CompraDetalleBusiness bCompraDetalle = new();

            IEnumerable<CompraDetalleModel> lst = bCompraDetalle.GetAll(new CompraDetalleModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoCompra = Model.CoCompra,
            });

            GrdCompraDetalle.Bind(lst);

        }

        private void CompraDetalle_Nuevo_Click(object? sender, EventArgs e)
        {
            CompraDetalleModel model = new();
            model.CoEmpresa = Model.CoEmpresa;
            model.CoCompra = Model.CoCompra;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmCompraDetalleGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(RefreshStock);
            Formu.Show(frm, this.MdiParent);
        }
        private void CompraDetalle_Edit_Click(object? sender, EventArgs e)
        {
            CompraDetalleModel? model = (CompraDetalleModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmCompraDetalleGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(RefreshStock);
            Formu.Show(frm, this.MdiParent);
        }

        private void CompraDetalle_Delete_Click(object? sender, EventArgs e)
        {
            CompraDetalleModel? model = (CompraDetalleModel?)sender;
            CompraDetalleBusiness bCompraDetalle = new();
            bCompraDetalle.Delete(model);
            this.Info("Se elimino el registro.");
            GetDetalleCompraAll();
        }


        public void RefreshStock(object? sender, EventArgs e) => GetDetalleCompraAll();

        private void CompraDetalle_EstReg_Click(object? sender, EventArgs e)
        {
            CompraDetalleModel? model = (CompraDetalleModel?)sender;
            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                CoEstReg = model.CoEstReg,
                Id = model.CoCompraDetalle
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }


        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            CompraDetalleBusiness bCompraDetalle = new();
            bCompraDetalle.UpdateState(new CompraDetalleModel() { CoEmpresa = model.CoEmpresa, CoCompraDetalle = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetDetalleCompraAll();
        }

    }

}

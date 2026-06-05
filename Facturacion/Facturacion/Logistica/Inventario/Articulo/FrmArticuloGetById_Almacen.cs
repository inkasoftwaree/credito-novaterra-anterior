using Logistica.Helper;
using Logistica.Inventario.ArticuloStock;

using Mozo.Control;
using Mozo.InventarioBusiness;
using Mozo.Model.Inventario;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Inventario.Articulo
{
    public partial class FrmArticuloGetById
    {
        private void GrdArticuloStockConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.ButtonLst = new List<Button>();
            st.ShowSearch = false;

            Button BtnNuevo = new Button();
            BtnNuevo.Click += ArticuloStock_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);



            st.HeaderLst = new List<HeaderModel> {
               new HeaderModel() { Title="Local", Name= "NoLocal", Col=2 },
               new HeaderModel() { Title="Almacen", Name= "NoAlmacen", Col=1 },
               new HeaderModel() { Title="Stock Max.", Name= "QtMinima", Col=1, TypeData = eGrid.TypeData.Number },
               new HeaderModel() { Title="Stock Min.", Name= "QtMaxima", Col=1, TypeData = eGrid.TypeData.Number },
               new HeaderModel() { Title="", Name= "NoDefault", Col=1, TypeData = eGrid.TypeData.Number },
               new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = ArticuloStock_Edit_Click },
               new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = ArticuloStock_Delete_Click }
            };

            GrdArticuloStock.Titulo = "Stock mínimo y máximo";
            GrdArticuloStock.Config(st);

        }
        private void GetArticuloStockAll()
        {
            ArticuloStockBusiness bArticuloStock = new();

            IEnumerable<ArticuloStockModel> lst = bArticuloStock.GetAll(new ArticuloStockModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoArticulo = Model.CoArticulo,
            }).ToList();

            GrdArticuloStock.Bind(lst);

        }

        private void ArticuloStock_Nuevo_Click(object? sender, EventArgs e)
        {
            ArticuloStockModel model = new();
            model.CoEmpresa = Model.CoEmpresa;
            model.CoArticulo = Model.CoArticulo;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmArticuloStockGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(RefreshStock);
            Formu.Show(frm, this.MdiParent);
        }
        private void ArticuloStock_Edit_Click(object? sender, EventArgs e)
        {
            ArticuloStockModel? model = (ArticuloStockModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmArticuloStockGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(RefreshStock);
            Formu.Show(frm, this.MdiParent);
        }

        private void ArticuloStock_Delete_Click(object? sender, EventArgs e)
        {
            ArticuloStockModel? model = (ArticuloStockModel?)sender;
            ArticuloStockBusiness bArticuloStock = new();
            bArticuloStock.Delete(model);
            this.Info("Se elimino el registro.");
            GetArticuloStockAll();
        }


        public void RefreshStock(object? sender, EventArgs e) => GetArticuloStockAll();



    }

}

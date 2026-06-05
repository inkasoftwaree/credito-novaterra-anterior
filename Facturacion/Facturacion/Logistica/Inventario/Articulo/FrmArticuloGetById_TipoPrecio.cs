using Logistica.Helper;
using Logistica.Inventario.ArticuloPrecio;

using Mozo.Control;
using Mozo.InventarioBusiness;
using Mozo.Model.Inventario;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Inventario.Articulo
{
    public partial class FrmArticuloGetById
    {
        private void GrdTipoPrecioConfig(string? noInputSearch = null)
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.ButtonLst = new List<Button>();
            st.ShowHead = false;
            st.ShowFooter = false;
            st.HeaderLst = new List<HeaderModel> {
               new HeaderModel() { Title="Tipo", Name= "NoTipoPrecio", Col=2 },
               new HeaderModel() { Title="%", Name= "NoMargen", Col=1 },
               new HeaderModel() { Title="Precio", Name= "SsPrecio", Col=1, TypeData = eGrid.TypeData.Decimal },
               new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = ArticuloPrecio_Edit_Click }

            };
            GrdTipoPrecio.Titulo = "Precios Ventas";
            GrdTipoPrecio.Config(st);
        }
        private void GetArticuloPrecioAll(string? noInputSearch = null)
        {
            ArticuloPrecioBusiness bArticuloPrecio = new();
            IEnumerable<ArticuloPrecioModel> lst = bArticuloPrecio.GetAll(new ArticuloPrecioModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoArticulo = Model.CoArticulo,
            });
            GrdTipoPrecio.Bind(lst);
        }
        private void ArticuloPrecio_Edit_Click(object? sender, EventArgs e)
        {
            ArticuloPrecioModel? model = (ArticuloPrecioModel?)sender;

            if (model.CoArticuloPrecio == null)
            {
                model.CoEstadoPagina = CoEstadoPagina.Nuevo;
            }
            else
            {
                model.CoEstadoPagina = CoEstadoPagina.Edicion;
            }

            FrmArticuloPrecioGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }




        public void Refresh(object? sender, EventArgs e) => GetArticuloPrecioAll();




        private void BtnArticuloBusca_Click(object sender, EventArgs e)
        {
            GetArticuloPrecioAll();
        }

    }

}

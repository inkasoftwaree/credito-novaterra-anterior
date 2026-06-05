using Logistica.Helper;
using Logistica.Inventario.ArticuloNorma;

using Mozo.Control;
using Mozo.InventarioBusiness;
using Mozo.Model;
using Mozo.Model.Inventario;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Inventario.Clase
{
    public partial class FrmClaseGetById
    {
        private void GrdArticuloNormaConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.ButtonLst = new List<Button>();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += ArticuloNorma_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {

               new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click= ArticuloNorma_EstReg_Click },
               new HeaderModel() { Title="Nombres", Name= "NoArticuloNorma", Col=2 },
               new HeaderModel() { Title="Tributo", Name= "CoSunat", Col=0.3 },
               new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = ArticuloNorma_Delete_Click },
               new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = ArticuloNorma_Edit_Click }

            };

            GrdArticuloNorma.Search_KeyPress -= ArticuloNorma_Search_KeyPress;
            GrdArticuloNorma.Search_KeyPress += ArticuloNorma_Search_KeyPress;

            GrdArticuloNorma.Titulo = "Listado de Productos";

            GrdArticuloNorma.Config(st);

        }

        private void GetArticuloNormaAll(string? noInputSearch = null)
        {
            ArticuloNormaBusiness bArticuloNorma = new();

            IEnumerable<ArticuloNormaModel> lst = bArticuloNorma.GetAll(new ArticuloNormaModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa,
                    CoSegmentoGrupo = Model.CoSegmentoGrupo,
                    CoSegmento = Model.CoSegmento,
                    CoFamilia = Model.CoFamilia,
                    CoClase = Model.CoClase,
                    NoInputSearch = noInputSearch
                }
            });

            GrdArticuloNorma.Bind(lst);
        }

        private void ArticuloNorma_Search_KeyPress(object? sender, EventArgs e) => GetArticuloNormaAll((string?)sender);

        private void ArticuloNorma_Edit_Click(object? sender, EventArgs e)
        {
            ArticuloNormaModel? model = (ArticuloNormaModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmArticuloNormaGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void ArticuloNorma_Delete_Click(object? sender, EventArgs e)
        {
            ArticuloNormaModel? model = (ArticuloNormaModel?)sender;
            ArticuloNormaBusiness bClase = new();
            bClase.Delete(model);
            this.Info("Se elimino el registro.");
            GetArticuloNormaAll();
        }

        private void ArticuloNorma_EstReg_Click(object? sender, EventArgs e)
        {
            ArticuloNormaModel? model = (ArticuloNormaModel?)sender;
            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                CoEstReg = model.CoEstReg,
                Id = model.CoArticuloNorma
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }
        private void ArticuloNorma_Nuevo_Click(object? sender, EventArgs e)
        {
            ArticuloNormaModel model = new();
            model.CoEmpresa = Model.CoEmpresa;
            model.CoSegmentoGrupo = Model.CoSegmentoGrupo;
            model.CoSegmento = Model.CoSegmento;
            model.CoFamilia = Model.CoFamilia;
            model.CoClase = Model.CoClase;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmArticuloNormaGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        public void Refresh(object? sender, EventArgs e) => GetArticuloNormaAll();
        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)sender;
            ArticuloNormaBusiness bArticuloNorma = new();

            bArticuloNorma.UpdateState(new ArticuloNormaModel() { CoEmpresa = model.CoEmpresa, CoArticuloNorma = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetArticuloNormaAll();

        }



        private void BtnArticuloBusca_Click(object sender, EventArgs e)
        {
            GetArticuloNormaAll();
        }

        private void BtnArticuloSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

    }

}

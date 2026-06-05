using Logistica.Helper;
using Logistica.Inventario.Clase;

using Mozo.Control;
using Mozo.InventarioBusiness;
using Mozo.Model;
using Mozo.Model.Inventario;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Inventario.Familia
{
    public partial class FrmFamiliaGetById
    {
        private void GrdClaseConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.ButtonLst = new List<Button>();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += Clase_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {

               new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click= Clase_EstReg_Click },
               new HeaderModel() { Title="Nombres", Name= "NoClase", Col=2 },
               new HeaderModel() { Title="Tributo", Name= "CoSunat", Col=0.3 },
               new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = Clase_Delete_Click },
               new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Clase_Edit_Click }

            };

            GrdClase.Search_KeyPress -= Clase_Search_KeyPress;
            GrdClase.Search_KeyPress += Clase_Search_KeyPress;

            GrdClase.Titulo = "Listado de Clases";
            GrdClase.Config(st);

        }

        private void GetClaseAll(string? noInputSearch = null)
        {
            ClaseBusiness bClase = new();
            IEnumerable<ClaseModel> lst = bClase.GetAll(new ClaseModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa,
                    CoSegmentoGrupo = Model.CoSegmentoGrupo,
                    CoSegmento = Model.CoSegmento,
                    CoFamilia = Model.CoFamilia,
                    NoInputSearch = noInputSearch
                }
            });
            GrdClase.Bind(lst);
        }

        private void Clase_Search_KeyPress(object? sender, EventArgs e) => GetClaseAll((string?)sender);

        private void Clase_Edit_Click(object? sender, EventArgs e)
        {
            ClaseModel? model = (ClaseModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmClaseGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void Clase_Delete_Click(object? sender, EventArgs e)
        {
            ClaseModel? model = (ClaseModel?)sender;
            ClaseBusiness bClase = new();
            bClase.Delete(model);
            this.Info("Se elimino el registro.");
            GetClaseAll();
        }

        private void Clase_EstReg_Click(object? sender, EventArgs e)
        {
            ClaseModel? model = (ClaseModel?)sender;
            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                CoEstReg = model.CoEstReg,
                Id = model.CoClase
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }
        private void Clase_Nuevo_Click(object? sender, EventArgs e)
        {
            ClaseModel model = new();
            model.CoEmpresa = Model.CoEmpresa;
            model.CoSegmentoGrupo = Model.CoSegmentoGrupo;
            model.CoSegmento = Model.CoSegmento;
            model.CoFamilia = Model.CoFamilia;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmClaseGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        public void Refresh(object? sender, EventArgs e) => GetClaseAll();
        private void OnRefreshState(object? sender, EventArgsModel e)
        {

            BaseModel? model = (BaseModel?)e.Model;
            ClaseBusiness bClase = new();

            bClase.UpdateState(new ClaseModel() { CoEmpresa = model.CoEmpresa, CoClase = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");

            GetClaseAll();

        }



        private void BtnArticuloBusca_Click(object sender, EventArgs e)
        {
            GetClaseAll();
        }

        private void BtnArticuloSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

    }

}

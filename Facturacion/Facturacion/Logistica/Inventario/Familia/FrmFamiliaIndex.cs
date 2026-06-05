using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.InventarioBusiness;
using Mozo.Model;
using Mozo.Model.Inventario;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Inventario.Familia
{
    public partial class FrmFamiliaIndex : Form
    {
        public FrmFamiliaIndex()
        {
            InitializeComponent();
        }

        private void GrdFamiliaConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.ButtonLst = new List<Button>();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += Familia_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {

               new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click= Familia_EstReg_Click },
               new HeaderModel() { Title="Nombres", Name= "NoFamilia", Col=2 },
               new HeaderModel() { Title="Tributo", Name= "CoSunat", Col=0.3 },
               new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = Familia_Delete_Click },
               new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Familia_Edit_Click }

            };

            GrdFamilia.Search_KeyPress -= Familia_Search_KeyPress;
            GrdFamilia.Search_KeyPress += Familia_Search_KeyPress;

            GrdFamilia.Titulo = "Listado de Familias";

            GrdFamilia.Config(st);
        }

        private void GetFamiliaAll(string? noInputSearch = null)
        {

            if (CoSegmentoGrupo.SelectedValue == null) { "Seleccione el Grupo de Segmento".Answer(); return; }

            if (CoSegmento.SelectedValue == null) { "Seleccione el Segmento".Answer(); return; }

            FamiliaBusiness bFamilia = new();
            IEnumerable<FamiliaModel> lst = bFamilia.GetAll(new FamiliaModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa,
                    CoSegmentoGrupo = CoSegmentoGrupo.SelectedValue.Text().Num(),
                    CoSegmento = CoSegmento.SelectedValue.Text().Num(),
                    NoInputSearch = noInputSearch,
                    CoEstReg = CoEstReg.SelectedValue.Text().Num()
                }
            });

            GrdFamilia.Bind(lst);

        }

        private void Familia_Search_KeyPress(object? sender, EventArgs e) => GetFamiliaAll((string?)sender);

        private void Familia_Edit_Click(object? sender, EventArgs e)
        {
            FamiliaModel? model = (FamiliaModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmFamiliaGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void Familia_Delete_Click(object? sender, EventArgs e)
        {
            FamiliaModel? model = (FamiliaModel?)sender;
            FamiliaBusiness bFamilia = new();
            bFamilia.Delete(model);
            this.Info("Se elimino el registro.");
            GetFamiliaAll();
        }

        private void Familia_EstReg_Click(object? sender, EventArgs e)
        {
            FamiliaModel? model = (FamiliaModel?)sender;
            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                CoEstReg = model.CoEstReg,
                Id = model.CoFamilia
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }
        private void Familia_Nuevo_Click(object? sender, EventArgs e)
        {
            FamiliaModel model = new();
            model.CoSegmentoGrupo = CoSegmentoGrupo.SelectedValue.Text().Num();
            model.CoSegmento = CoSegmento.SelectedValue.Text().Num();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmFamiliaGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        public void Refresh(object? sender, EventArgs e) => GetFamiliaAll();
        private void OnRefreshState(object? sender, EventArgsModel e)
        {

            BaseModel? model = (BaseModel?)e.Model;
            FamiliaBusiness bFamilia = new();

            bFamilia.UpdateState(new FamiliaModel() { CoEmpresa = model.CoEmpresa, CoFamilia = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetFamiliaAll();

        }

        private void FrmArticuloIndex_Load(object sender, EventArgs e)
        {
            GrdFamiliaConfig();
            ControlLoad.CboTipoGeneral(CoEstReg, EnuTipoGeneral.EstadoRegistro_, ".:Todos:.", false);
            ControlLoad.CboTipo(CoSegmentoGrupo, EnuTipo.Inventario.ArticuloGrupoSegmento, ".:Todos:.", false);
        }

        private void BtnArticuloBusca_Click(object sender, EventArgs e)
        {
            GetFamiliaAll();
        }

        private void CoSegmentoGrupo_SelectedIndexChanged(object sender, EventArgs e)
        {
            InventarioControl.PopulateSegmento(CoSegmento, CoSegmentoGrupo.SelectedValue.Text().Num());
        }

        private void BtnArticuloSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

    }

}

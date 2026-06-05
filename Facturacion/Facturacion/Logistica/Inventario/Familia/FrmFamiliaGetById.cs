using Logistica.Helper;

using Mozo.InventarioBusiness;
using Mozo.Model.Inventario;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Inventario.Familia
{
    public partial class FrmFamiliaGetById : Form
    {
        public FamiliaModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmFamiliaGetById(FamiliaModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            GrdClase.Visible = false;
            FamiliaBusiness bClase = new();
            FamiliaModel? model = bClase.GetById(Model);
            if (model != null)
            {
                Model = model;
                NoFamilia.Text = Model.NoFamilia;
                NoFamiliaSimple.Text = Model.NoFamiliaSimple;
                CoSunat.Text = Model.CoSunat;
                GetClaseAll();
                GrdClase.Visible = true;
            }
            else
            {

            }
        }

        private void FrmArticuloGetById_Load(object sender, EventArgs e)
        {
            GrdClaseConfig();
            GetById();
        }

        private void BtnMarcaGraba_Click(object sender, EventArgs e)
        {

            FamiliaBusiness bFamilia = new();

            Model.NoFamilia = NoFamilia.Text;
            Model.NoFamiliaSimple = NoFamiliaSimple.Text;
            Model.CoSunat = CoSunat.Text;

            if (!Formu.IsModelValid(Model)) { return; }

            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoFamilia = bFamilia.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bFamilia.Update(Model);
            }

            if (RefreshPadre != null) RefreshPadre(Model, e);
            this.Success("Se actualizo el registro.");
            this.Hide2();
        }

        private void BtnMarcaSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }
    }
}

using Logistica.Helper;

using Mozo.InventarioBusiness;
using Mozo.Model.Inventario;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Inventario.Clase
{
    public partial class FrmClaseGetById : Form
    {
        public ClaseModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmClaseGetById(ClaseModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            GrdArticuloNorma.Visible = false;
            ClaseBusiness bClase = new();
            ClaseModel? model = bClase.GetById(Model);
            if (model != null)
            {
                Model = model;
                NoClase.Text = Model.NoClase;
                NoClaseSimple.Text = Model.NoClaseSimple;
                CoSunat.Text = Model.CoSunat;
                GrdArticuloNorma.Visible = true;
                GetArticuloNormaAll();
            }
            else
            {

            }
        }

        private void FrmArticuloGetById_Load(object sender, EventArgs e)
        {
            GrdArticuloNormaConfig();
            GetById();
        }

        private void BtnMarcaGraba_Click(object sender, EventArgs e)
        {

            ClaseBusiness bClase = new();

            Model.NoClase = NoClase.Text;
            Model.NoClaseSimple = NoClaseSimple.Text;
            Model.CoSunat = CoSunat.Text;


            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoClase = bClase.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bClase.Update(Model);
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

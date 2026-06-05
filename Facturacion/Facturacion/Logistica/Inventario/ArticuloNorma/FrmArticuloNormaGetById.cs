using Logistica.Helper;

using Mozo.InventarioBusiness;
using Mozo.Model.Inventario;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Inventario.ArticuloNorma
{
    public partial class FrmArticuloNormaGetById : Form
    {
        public ArticuloNormaModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmArticuloNormaGetById(ArticuloNormaModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            ArticuloNormaBusiness bArticuloNorma = new();
            ArticuloNormaModel? model = bArticuloNorma.GetById(Model);
            if (model != null)
            {
                Model = model;
                NoArticuloNorma.Text = Model.NoArticuloNorma;
                NoArticuloNormaSimple.Text = Model.NoArticuloNormaSimple;
                CoSunat.Text = Model.CoSunat;
            }
            else
            {

            }
        }

        private void FrmArticuloGetById_Load(object sender, EventArgs e)
        {
            GetById();
        }

        private void BtnMarcaGraba_Click(object sender, EventArgs e)
        {

            ArticuloNormaBusiness bArticuloNorma = new();

            Model.NoArticuloNorma = NoArticuloNorma.Text;
            Model.NoArticuloNormaSimple = NoArticuloNormaSimple.Text;
            Model.CoSunat = CoSunat.Text;


            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoArticuloNorma = bArticuloNorma.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bArticuloNorma.Update(Model);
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

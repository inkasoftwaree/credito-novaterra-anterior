using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.InventarioBusiness;
using Mozo.Model.Inventario;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Inventario.ArticuloPrecio
{
    public partial class FrmArticuloPrecioGetById : Form
    {
        public ArticuloPrecioModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmArticuloPrecioGetById(ArticuloPrecioModel model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            ArticuloPrecioBusiness bArticuloPrecio = new();
            ArticuloPrecioModel? model = bArticuloPrecio.GetById(Model);
            if (model != null)
            {
                Model = model;
                PqMargen.Text = ((Model.PqMargen ?? 0) * 100).NumFormatExcel();
            }
            else
            {

            }
        }

        private void FrmArticuloGetById_Load(object sender, EventArgs e)
        {
            PqMargen.KeyPress += Numeric.ValidateDecimal;
            GetById();
        }

        private void BtnMarcaGraba_Click(object sender, EventArgs e)
        {
            ArticuloPrecioBusiness bArticuloPrecio = new();

            Model.PqMargen = PqMargen.Text.Deci() / 100;
            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoArticuloPrecio = bArticuloPrecio.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bArticuloPrecio.Update(Model);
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

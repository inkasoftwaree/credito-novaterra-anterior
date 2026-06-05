using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.InventarioBusiness;
using Mozo.Model.Inventario;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Inventario.ArticuloStock
{
    public partial class FrmArticuloStockGetById : Form
    {
        public ArticuloStockModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmArticuloStockGetById(ArticuloStockModel model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            ArticuloStockBusiness bArticuloStock = new();
            ArticuloStockModel? model = bArticuloStock.GetById(Model);
            if (model != null)
            {
                Model = model;
                CoAlmacen.SelectedValue = Model.CoAlmacen;
                QtMinima.Text = Model.QtMinima.Text();
                QtMaxima.Text = Model.QtMaxima.Text();
                FlDefault.Checked = Model.FlDefault == 1 ? true : false;
            }
            else
            {

            }
        }
        public void PopulateAlmacen()
        {
            AlmacenBusiness bAlmacen = new();
            List<AlmacenModel> lst = bAlmacen.GetAllActive(new AlmacenModel() { CoEmpresa = Model.CoEmpresa }).ToList();
            lst.Insert(0, new AlmacenModel() { NoAlmacen = ".:Seleccionar:." });
            CoAlmacen.DisplayMember = "NoLocalAndAlmacen";
            CoAlmacen.ValueMember = "CoAlmacen";
            CoAlmacen.DataSource = lst;
            CoAlmacen.Refresh();
        }
        private void FrmArticuloGetById_Load(object sender, EventArgs e)
        {
            QtMaxima.KeyPress += Numeric.ValidateNumeric;
            QtMinima.KeyPress += Numeric.ValidateNumeric;
            PopulateAlmacen();
            GetById();
        }

        private void BtnMarcaGraba_Click(object sender, EventArgs e)
        {
            ArticuloStockBusiness bArticuloStock = new();

            Model.CoAlmacen = CoAlmacen.SelectedValue.Text().Num();
            Model.QtInicial = 0;
            Model.QtMinima = QtMinima.Text.Num();
            Model.QtMaxima = QtMaxima.Text.Num();
            Model.FlDefault = FlDefault.Checked == true ? 1 : 0;
            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoArticuloStock = bArticuloStock.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bArticuloStock.Update(Model);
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

using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Seguridad.Menu
{
    public partial class FrmMenuGetById : Form
    {
        public MenuModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmMenuGetById(MenuModel model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            MenuBusiness bMenu = new();
            MenuModel? model = bMenu.GetById(Model);
            if (model != null)
            {
                Model = model;
                NuOrden.Text = Model.NuOrden.Text();
                NoMenu.Text = Model.NoMenu;

                CoEstReg.Checked = Model.CoEstReg == 1 ? true : false;
            }
            else
            {
                CoEstReg.Checked = true;
                //MarcaModel? OrdenNext = bMenu.GetOrdenNext(Model);
                //if (OrdenNext != null)
                //{
                //    NuOrden.Text = OrdenNext.NuOrden.Text();
                //}
            }
        }

        private void FrmArticuloGetById_Load(object sender, EventArgs e)
        {
            GetById();
        }

        private void BtnMarcaGraba_Click(object sender, EventArgs e)
        {

            MenuBusiness bMenu = new();
            Model.NuOrden = NuOrden.Text.Num();
            Model.NoMenu = NoMenu.Text;
            Model.CoEstReg = CoEstReg.Checked == true ? 1 : 0;
            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoMenu = bMenu.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bMenu.Update(Model);
            }

            if (RefreshPadre != null) RefreshPadre(Model, e);
            this.Success("Se actualizo el registro.");
            this.Hide2();
        }

        private void BtnMarcaSale_Click(object sender, EventArgs e) =>
            this.Hide2();
    }
}

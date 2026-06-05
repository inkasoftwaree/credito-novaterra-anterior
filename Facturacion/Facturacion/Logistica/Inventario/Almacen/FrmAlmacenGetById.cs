using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.EmpresaBusiness;
using Mozo.InventarioBusiness;
using Mozo.Model.Empresa;
using Mozo.Model.Inventario;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Inventario.Almacen
{
    public partial class FrmAlmacenGetById : Form
    {
        public AlmacenModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmAlmacenGetById(AlmacenModel model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            AlmacenBusiness bAlmacen = new();
            AlmacenModel? model = bAlmacen.GetById(Model);
            if (model != null)
            {
                Model = model;
                CoLocal.SelectedValue = Model.CoLocal;
                NoAlmacen.Text = Model.NoAlmacen;
                FlPrincipal.Checked = Model.FlPrincipal == 1 ? true : false;
            }
            else
            {

            }
        }
        public void PopulateLocal()
        {
            LocalBusiness bLocal = new();
            List<LocalModel> lst = bLocal.GetAllActivo(new LocalModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();
            lst.Insert(0, new LocalModel() { NoLocal = ".:Seleccionar:." });
            CoLocal.DisplayMember = "NoLocal";
            CoLocal.ValueMember = "CoLocal";
            CoLocal.DataSource = lst;
            CoLocal.Refresh();
        }
        private void FrmArticuloGetById_Load(object sender, EventArgs e)
        {
            PopulateLocal();
            GetById();
        }

        private void BtnMarcaGraba_Click(object sender, EventArgs e)
        {
            AlmacenBusiness bAlmacen = new();

            Model.CoLocal = CoLocal.SelectedValue.Text().Num();
            Model.NoAlmacen = NoAlmacen.Text;
            Model.FlPrincipal = FlPrincipal.Checked == true ? 1 : 0;
            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoAlmacen = bAlmacen.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bAlmacen.Update(Model);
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

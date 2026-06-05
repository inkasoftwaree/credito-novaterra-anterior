using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.EmpresaBusiness;
using Mozo.Model.Empresa;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Empresa.Local
{
    public partial class FrmLocalGetById : Form
    {
        public LocalModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmLocalGetById(LocalModel model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            LocalBusiness bLocal = new();
            LocalModel? model = bLocal.GetById(Model);
            if (model != null)
            {
                Model = model;
                NoLocal.Text = Model.NoLocal;
                NoDireccion.Text = Model.NoDireccion;
                NoCodigoPostal.Text = Model.NoCodigoPostal;

                ControlLoad.CboUbigeo(CoDepartamento, CoProvincia, CoDistrito, Model.CoDepartamento, model.CoProvincia, model.CoDistrito);
            }
            else
            {
                ControlLoad.CboUbigeo(CoDepartamento, CoProvincia, CoDistrito);
            }
        }
        private void FrmArticuloGetById_Load(object sender, EventArgs e)
        {

            GetById();
        }

        private void BtnMarcaGraba_Click(object sender, EventArgs e)
        {
            LocalBusiness bLocal = new();
            Model.NoLocal = NoLocal.Text;
            Model.NoDireccion = NoDireccion.Text;
            Model.NoCodigoPostal = NoCodigoPostal.Text;

            Model.CoUbigeo = CoDepartamento.SelectedValue.Text() + CoProvincia.SelectedValue.Text() + CoDistrito.SelectedValue.Text();
            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoLocal = bLocal.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bLocal.Update(Model);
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

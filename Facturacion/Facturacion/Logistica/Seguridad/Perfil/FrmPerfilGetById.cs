using Logistica.Helper;

using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Seguridad.Perfil
{
    public partial class FrmPerfilGetById : Form
    {
        public PerfilModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmPerfilGetById(PerfilModel model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            PerfilBusiness bPerfil = new();
            PerfilModel? model = bPerfil.GetById(Model);
            if (model != null)
            {
                Model = model;
                NoPerfil.Text = Model.NoPerfil;
                FlDefault.Checked = Model.FlDefault == 1 ? true : false;
            }
            else
            {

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

            PerfilBusiness bPerfil = new();
            Model.NoPerfil = NoPerfil.Text;
            Model.FlDefault = FlDefault.Checked == true ? 1 : 0;
            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoPerfil = bPerfil.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bPerfil.Update(Model);
            }

            if (RefreshPadre != null) RefreshPadre(Model, e);
            this.Success("Se actualizo el registro");
            this.Hide2();
        }

        private void BtnMarcaSale_Click(object sender, EventArgs e) => this.Hide2();

    }
}

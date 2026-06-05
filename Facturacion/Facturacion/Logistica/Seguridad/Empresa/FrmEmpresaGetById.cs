using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Seguridad.Empresa
{
    public partial class FrmEmpresaGetById : Form
    {
        EmpresaModel? Model { get; set; }
        public event EventHandler? Refresh;

        //public TipoModel? Model { get; set; }
        //public event EventHandler? eRefresh;

        public event EventHandler? ePersonaDescendiente;
        public FrmEmpresaGetById(EmpresaModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            EmpresaBusiness bEmpresa = new();
            EmpresaModel model = bEmpresa.GetById(Model);

            if (model != null)
            {
                Model = model;

                NoEmpresa.Text = model.NoEmpresa;
                NoEmpresaCorto.Text = model.NoEmpresaCorto;
                NuDocumento.Text = model.NuDocumento;

                NoDireccion.Text = model.NoDireccion;

                ControlLoad.CboUbigeo(CoDepartamento, CoProvincia, CoDistrito, Model.CoDepartamento, model.CoProvincia, model.CoDistrito);
                GetModuloAll();
            }
            else
            {

            }
        }
        private void FrmPersonaGetById_Load(object sender, EventArgs e)
        {
            GrdModuloConfig();
            GetById();
        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide();
        }

        private void BtnPersonaGraba_Click(object sender, EventArgs e)
        {
            EmpresaBusiness bEmpresa = new();

            Model.NuDocumento = NuDocumento.Text;
            Model.NoEmpresa = NoEmpresa.Text;
            Model.NoEmpresaCorto = NoEmpresaCorto.Text;

            Model.NoDireccion = NoDireccion.Text;


            Model.CoUbigeo = CoDepartamento.SelectedValue.Text() + CoProvincia.SelectedValue.Text() + CoDistrito.SelectedValue.Text();

            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoEmpresa = bEmpresa.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bEmpresa.Update(Model);
            }
            Refresh(Model, null);
            this.Success("Se actualizo el registro.");
            this.Hide2();
        }

        private void TabPersona_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (Model.CoEstadoPagina == EnuCommon.CoEstadoPagina.Nuevo)
            {
                TabEmpresa.SelectedTab = TabEmpresaDatoPrinccipal;
            }

        }
        private void BtnTipoPersonaSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }



        private void BtnPersonaDescendienteSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

        private void BtnPersonaTrabajoSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

        private void BtnTelCorSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

        //private void BtnEmpresaModuloSale_Click(object sender, EventArgs e)
        //{

        //}
    }
}

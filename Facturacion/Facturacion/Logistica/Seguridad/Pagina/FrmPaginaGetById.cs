using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Seguridad.Pagina
{
    public partial class FrmPaginaGetById : Form
    {

        public PaginaModel? Model { get; set; }
        public event EventHandler? RefreshPadre;

        public FrmPaginaGetById(PaginaModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        public void PopulateArea()
        {
            ModuloBusiness bModulo = new();
            List<ModuloModel> lst = bModulo.GetAllActivo().ToList();
            lst.Add(new ModuloModel() { CoModulo = -1, NoModulo = "Seguridad" });
            lst.Insert(0, new ModuloModel() { NoModulo = ".:Seleccionar:." });
            CoArea.DisplayMember = "NoModulo";
            CoArea.ValueMember = "CoModulo";
            CoArea.DataSource = lst;
            CoArea.Refresh();
        }
        private void GetById()
        {
            PaginaBusiness bPagina = new();
            PaginaModel? model = bPagina.GetById(Model);
            if (model != null)
            {
                Model = model;


                NuOrden.Text = Model.NuOrden.Text();
                NoOpcion.Text = Model.NoOpcion;


                CoArea.SelectedValue = Model.CoArea;
                NoControlador.Text = Model.NoControlador;
                NoAccion.Text = Model.NoAccion;
                CoEstReg.Checked = Model.CoEstReg == 1 ? true : false;
            }
            else
            {
                CoArea.SelectedValue = Model.CoArea;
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
            PopulateArea();
            GetById();
        }

        private void BtnMarcaGraba_Click(object sender, EventArgs e)
        {
            PaginaBusiness bPagina = new();
            Model.NuOrden = NuOrden.Text.Num();
            Model.NoOpcion = NoOpcion.Text;

            Model.CoArea = CoArea.SelectedValue.Text().Num();
            Model.NoControlador = NoControlador.Text;
            Model.NoAccion = NoAccion.Text;
            Model.CoTipoPagina = EnuTipoGeneral.Seguridad.TipoPagina.Pagina;
            Model.CoEstReg = CoEstReg.Checked == true ? 1 : 0;

            if (!Formu.IsModelValid(Model)) { return; }

            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoPagina = bPagina.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bPagina.Update(Model);
            }

            if (RefreshPadre != null) RefreshPadre(Model, e);
            this.Success("Se actualizo el registro.");
            this.Hide2();
        }

        private void BtnMarcaSale_Click(object sender, EventArgs e) =>
            this.Hide2();

    }
}

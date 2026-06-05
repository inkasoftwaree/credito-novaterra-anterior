using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.InventarioBusiness;
using Mozo.Model.Inventario;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Inventario.Marca
{
    public partial class FrmMarcaGetById : Form
    {
        public MarcaModel? Model { get; set; }
        public event EventHandler? RefreshPadre;
        public FrmMarcaGetById(MarcaModel model)
        {
            InitializeComponent();
            Model = model;
        }

        private void GetById()
        {
            MarcaBusiness bMarca = new();
            MarcaModel? model = bMarca.GetById(Model);
            if (model != null)
            {
                Model = model;
                NuOrden.Text = Model.NuOrden.Text();
                NoMarca.Text = Model.NoMarca;
                TxDescripcion.Text = Model.TxDescripcion;
            }
            else
            {

                MarcaModel? OrdenNext = bMarca.GetOrdenNext(Model);
                if (OrdenNext != null)
                {
                    NuOrden.Text = OrdenNext.NuOrden.Text();
                }
            }
        }

        private void FrmArticuloGetById_Load(object sender, EventArgs e)
        {
            GetById();
        }

        private void BtnMarcaGraba_Click(object sender, EventArgs e)
        {

            MarcaBusiness bMarca = new();

            Model.NuOrden = NuOrden.Text.Num();
            Model.NoMarca = NoMarca.Text;
            Model.TxDescripcion = TxDescripcion.Text;


            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoMarca = bMarca.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bMarca.Update(Model);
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

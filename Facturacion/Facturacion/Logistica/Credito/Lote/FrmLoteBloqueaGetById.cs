using Logistica.Helper;

using Mozo.CreditoBusiness;
using Mozo.Model.Urbano;

namespace Logistica.Credito.Lote
{
    public partial class FrmLoteBloqueaGetById : Form
    {
        public LoteModel Model { get; set; }
        public event EventHandler eRefreshParent;
        public FrmLoteBloqueaGetById(LoteModel? model)
        {
            InitializeComponent();
            Model = model;
        }



        private void GetById()
        {
            LoteBusiness bLote = new();
            LoteModel model = bLote.GetById(Model);
            if (model != null)
            {
                Model = model;

                this.Text = "Manzana " + Model.NoManzana + "- Lote " + Model.NuLote;
                FlBloqueado.Checked = Model.FlBloqueado == 1 ? true : false;
                TxDescripcion.Text = model.TxDescripcion;
            }
        }
        private void BtnLoteGraba_Click(object sender, EventArgs e)
        {

            LoteBusiness bLote = new();

            Model.FlBloqueado = FlBloqueado.Checked == true ? 1 : 0;
            Model.TxDescripcion = TxDescripcion.Text;

            bLote.UpdateBloquea(Model);

            if (eRefreshParent != null)
                eRefreshParent(Model, null);
            this.Success("Se actualizo el registro.");
            this.Hide2();
        }




        private void BtnLoteSale_Click(object sender, EventArgs e) => Close();

        private void FrmLoteGetById_Load(object sender, EventArgs e)
        {
            GetById();
        }





    }
}

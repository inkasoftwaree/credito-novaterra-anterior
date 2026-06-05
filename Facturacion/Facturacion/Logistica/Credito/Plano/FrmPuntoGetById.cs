using Logistica.Helper;

namespace Logistica.Credito.Plano
{
    public partial class FrmPuntoGetById : Form
    {
        //public pointf Model { get; set; }

        public event EventHandler eRefresh;
        public FrmPuntoGetById()
        {
            InitializeComponent();
        }

        private void BtnGraba_Click(object sender, EventArgs e)
        {
            PointF pointF = new(float.Parse(X.Text), float.Parse(Y.Text));
            eRefresh(pointF, null);
            this.Hide2();
        }

        private void BtnSale_Click(object sender, EventArgs e) => this.Hide2();

    }
}

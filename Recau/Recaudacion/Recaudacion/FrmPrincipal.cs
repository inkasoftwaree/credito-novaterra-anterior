namespace Recaudacion
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        private void pagosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmPago frmPagos = new FrmPago();
            frmPagos.StartPosition = FormStartPosition.CenterScreen;
            frmPagos.MdiParent = this;
            frmPagos.Show();
        }

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {

        }
    }
}

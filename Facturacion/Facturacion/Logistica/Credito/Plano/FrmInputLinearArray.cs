namespace Logistica.Credito.Plano
{
    public partial class FrmInputLinearArray : Form
    {
        private FrmGraphics graphics = new FrmGraphics();
        public FrmInputLinearArray(Form callFrom)
        {
            graphics = callFrom as FrmGraphics;
            InitializeComponent();
        }

        private void FrmInputLinearArray_Load(object sender, EventArgs e)
        {
            Direction.SelectedIndex = 0;
        }

        private void Accept_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.OK;
        }

        private void Cabcel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

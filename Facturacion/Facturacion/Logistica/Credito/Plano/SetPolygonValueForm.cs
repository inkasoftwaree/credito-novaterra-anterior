namespace Logistica.Credito.Plano
{
    public partial class SetPolygonValueForm : Form
    {
        public SetPolygonValueForm()
        {
            InitializeComponent();
        }
        public int SidesQty { get; set; }


        public int Inscribed { get; set; }

        private void Accept_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Sides.Text) || Convert.ToInt32(Sides.Text) < 3)
            {
                MessageBox.Show("Sides entry is not correct ", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);

                Sides.Focus(); ;
                return;
            }

            SidesQty = Convert.ToInt32(Sides.Text);
            Inscribed = Inscribed2.SelectedIndex;
            this.DialogResult = DialogResult.OK;

        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void SetPolygonValueForm_Load(object sender, EventArgs e)
        {
            Text = "Polygon setting";
            Inscribed2.SelectedIndex = 0;
            this.Left = Screen.PrimaryScreen.WorkingArea.Width - Width - 20;

            this.Top = Screen.PrimaryScreen.WorkingArea.Height - Width - 20;

        }
    }
}

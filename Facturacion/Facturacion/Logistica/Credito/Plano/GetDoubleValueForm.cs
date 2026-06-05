namespace Logistica.Credito.Plano
{
    public partial class GetDoubleValueForm : Form
    {
        public GetDoubleValueForm()
        {
            InitializeComponent();
        }
        public string Title { get; set; }
        public double ResultValue { get; set; }
        private void Accept_Click(object sender, EventArgs e)
        {
            if (!string.IsNullOrEmpty(Value.Text))
            {
                ResultValue = Convert.ToDouble(Value.Text);
                this.DialogResult = DialogResult.OK;

            }
            else
            {
                MessageBox.Show("Input values is not correct", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Value.Focus();
                return;
            }
        }

        private void GetDoubleValueForm_Load(object sender, EventArgs e)
        {
            Text = "Get " + Title + " Value";
            Left = Screen.PrimaryScreen.WorkingArea.Width - Width - 20;
            Top = Screen.PrimaryScreen.WorkingArea.Height - Height - 20;
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}

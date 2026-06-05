using Logistica.Helper.Grafico;
using Logistica.Model.Grafico;

namespace Logistica.Credito.Plano
{
    public partial class FrmTextEditor : Form
    {
        private FrmGraphics frmGraphics = new();
        public FrmTextEditor(Form callingForm)
        {
            frmGraphics = callingForm as FrmGraphics;
            InitializeComponent();
        }
        public VectorMe3 Position { get; set; }
        private void FrmTextEditor_Load(object sender, EventArgs e)
        {
            Alignment.DataSource = Enum.GetValues(typeof(TextAlignment2));
            Left = Screen.PrimaryScreen.WorkingArea.Width - Width - 20;
            Top = Screen.PrimaryScreen.WorkingArea.Height - Height - 40;

        }

        private void Accept_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(Textt.Text))
            {
                MessageBox.Show("Input textBox cannot be empty", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Textt.Focus();
                return;
            }

            if (string.IsNullOrEmpty(Heightt.Text))
            {
                MessageBox.Show("Text Height cannot be null or empty", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Heightt.Focus();
                return;
            }

            this.DialogResult = DialogResult.OK;
        }

        private void Cancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void Input_TextChange(object? sender, EventArgs e)
        {
            frmGraphics.tempText = new Textt(Textt.Text, Position);

            frmGraphics.tempText.Alignment = (TextAlignment2)Alignment.SelectedIndex;

            frmGraphics.tempText.Heigth = double.Parse(Heightt.Text);

            frmGraphics.tempText.FontFamliyName = FontName.Text;
            frmGraphics.tempText.Rotation = double.Parse(Rotation.Text);
        }


    }
}

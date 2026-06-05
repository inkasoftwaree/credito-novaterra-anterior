using Mozo.Comun.Helper.Enu;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;

namespace Recaudacion
{
    public partial class FrmSearchPersona : Form
    {
        //public delegate SomeEventHandler(object sender, EventArgs e);
        public event EventHandler SetPersona;

        //public FrmSearchPersona()
        //{
        //    InitializeComponent();
        //}

        // private TextBox TxtCliente;
        // PersonaModel Cliente;
        public FrmSearchPersona()
        {
            InitializeComponent();
            //TxtCliente = txtCliente;
            //Cliente= cliente;
        }

        private void TxtBuscar_TextChanged(object sender, EventArgs e)
        {

            PersonaBusiness personaBusiness = new PersonaBusiness();
            List<PersonaModel> PersonaLst = personaBusiness.GetAllActive(new PersonaModel() { CoTipoPersona = EnuTipoGeneral.TipoPersona.Urbano.Cliente.CoTipoPersona, NoInputSearch = TxtBuscar.Text });


            dgwPersona.DataSource = null;
            //Set AutoGenerateColumns False
            dgwPersona.AutoGenerateColumns = false;

            //Set Columns Count
            dgwPersona.ColumnCount = 3;

            //Add Columns

            dgwPersona.Columns[0].Name = "NoDocumento";
            dgwPersona.Columns[0].HeaderText = "Documento";
            dgwPersona.Columns[0].DataPropertyName = "NoDocumento";
            dgwPersona.Columns[0].Width = 100;

            dgwPersona.Columns[1].Name = "NoNombreCompleto";
            dgwPersona.Columns[1].HeaderText = "Nombre Completo";
            dgwPersona.Columns[1].DataPropertyName = "NoNombreCompleto";
            dgwPersona.Columns[1].Width = 250;


            DataGridViewButtonColumn uninstallButtonColumn = new DataGridViewButtonColumn();
            //uninstallButtonColumn.CellTemplate = new DataGridViewTextBoxCell() { Value="Aceptar"};
            uninstallButtonColumn.Name = "Select";
            uninstallButtonColumn.Text = "Seleccionar";
            uninstallButtonColumn.HeaderText = "Selección";
            uninstallButtonColumn.UseColumnTextForButtonValue = true;

            int columnIndex = 2;
            if (dgwPersona.Columns["Select"] == null)
            {
                dgwPersona.Columns.Insert(columnIndex, uninstallButtonColumn);
            }


            if (PersonaLst.Count > 0)
            {

                dgwPersona.DataSource = PersonaLst;
            }

            dgwPersona.CellClick -= dgwPersona_CellClick;
            dgwPersona.CellClick += dgwPersona_CellClick;
        }

        private void FrmSearchPersona_Load(object sender, EventArgs e)
        {
            this.ActiveControl = TxtBuscar;
        }

        //dataGridViewSoftware.CellClick += dataGridViewSoftware_CellClick;
        private void dgwPersona_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgwPersona.Columns["Select"].Index)
            {
                if (dgwPersona.CurrentRow == null) return;
                PersonaModel? Persona = dgwPersona.CurrentRow.DataBoundItem as PersonaModel;
                if (Persona == null) return;
                //TxtCliente.Text = Persona.NoNombreCompleto;
                if (SetPersona != null)
                {
                    SetPersona(Persona, null);
                }

                //CoCliente.Text = Persona.CoPersona.Text();
                this.Hide();
            }
        }

        private void dgwPersona_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
    }
}

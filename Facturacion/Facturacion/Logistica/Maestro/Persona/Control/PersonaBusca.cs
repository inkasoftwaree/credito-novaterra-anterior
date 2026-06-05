using Mozo.Comun.Helper.Enu;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;

namespace Logistica.Maestro.Persona.Control
{
    public partial class PersonaBusca : UserControl
    {
        public event EventHandler? eSelectPersona;
        public TipoSeleccionModel? TipoPersona { get; set; }
        public PersonaModel? GetPersona
        {
            get
            {

                PersonaModel? persona = CoPersona.Tag as PersonaModel;
                return persona;

            }
        }
        // TipoSeleccionModel? ModelTipoPersona { get; set; }
        public PersonaBusca()
        {
            InitializeComponent();

        }
        //public void SetTipoPersona(TipoSeleccionModel? modelTipoPersona)
        //{
        //    ModelTipoPersona = modelTipoPersona;
        //}
        private void BtnEntidadBusca_Click(object sender, EventArgs e)
        {
            //PersonaModel model = new(TipoPersona);
            //model.Filter = new();
            //model.Filter.CoEmpresa = GlobalWin.Credential?.CoEmpresa;
            //model.CoEmpresa = GlobalWin.Credential?.CoEmpresa;



            FrmPersonaSearch frm = new(TipoPersona);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.SetSelectPersona += OnSelectPersona;
            frm.MdiParent = this.ParentForm.MdiParent;
            frm.Show();
        }

        public void OnSelectPersona(object? sender, EventArgs e)
        {
            PersonaModel? model = sender as PersonaModel;
            //CoCliente = Cliente.CoPersona;
            CoPersona.Text = model.NoNombreCompleto;
            CoPersona.Tag = model;
            if (eSelectPersona != null)
            {
                eSelectPersona(model, e);
            }
        }

        public void SetPersona(int? coPersona)
        {
            PersonaBusiness bPersona = new();
            PersonaModel model = new()
            {
                CoEmpresa = GlobalWin.Credential?.CoEmpresa,
                CoPersona = coPersona
            };
            model = bPersona.GetById(model);
            if (model != null)
            {
                CoPersona.Text = model.NoNombreCompleto;
                CoPersona.Tag = model;
            }
            else
            {
                CoPersona.Text = null;
                CoPersona.Tag = null;
            }
        }

        private void CoPersona_TextChanged(object sender, EventArgs e)
        {

        }
    }
}

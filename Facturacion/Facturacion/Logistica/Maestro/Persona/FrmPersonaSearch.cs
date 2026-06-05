using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Control;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Maestro.Persona
{
    public partial class FrmPersonaSearch : Form
    {
        public TipoSeleccionModel? Model { get; set; }
        public event EventHandler? SetSelectPersona;

        //public event EventHandler Refresh;
        public FrmPersonaSearch(TipoSeleccionModel? model)
        {
            InitializeComponent();
            Model = model;
        }

        private void BtnSale_Click(object sender, EventArgs e) => this.Hide2();

        private void GrdPersonaConfig()
        {
            SettingDvModel st = new();
            st.Font = new Font("Verdana", 9);
            st.HeaderLst = new List<HeaderModel> {
                new HeaderModel() { Title="Documento", Name= "NoDocumento", Col=2 },
                new HeaderModel() { Title="Nombre Completo", Name= "NoNombreCompleto", Col=2},
                new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton , Event_Click = Edit_Click},
                new HeaderModel() {Name = "Select",  TypeControl = eGrid.TypeControl.SelectButton, Event_Click = Select_Click}
            };
            GrdPersona.Titulo = "Listado de " + Model.TxTitulo;
            GrdPersona.Config(st);
        }

        private void GetAll()
        {
            PersonaBusiness bPersona = new();
            PersonaModel persona = new PersonaModel(Model);
            persona.Filter.NoInputSearch = NoPersona.Text;
            IEnumerable<PersonaModel> lst = bPersona.GetAllActivo(persona).ToList();
            GrdPersona.Bind(lst);
        }
        private void NoPersona_TextChanged(object sender, EventArgs e)
        {
            GetAll();
        }

        public void Edit_Click(object? sender, EventArgs e)
        {
            PersonaModel? model = sender as PersonaModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmPersonaGetById frm = new(model);
            frm.Refresh += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void Select_Click(object? sender, EventArgs e)
        {
            PersonaModel? model = sender as PersonaModel;
            SetSelectPersona(model, e);
            this.Hide();
            //frm.Refresh += new EventHandler(Refresh);
        }
        public void Refresh(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAll();
        }

        private void FrmPersonaSearch_Load(object sender, EventArgs e)
        {
            this.ActiveControl = NoPersona;
            GrdPersonaConfig();
        }

        private void BtnPersonaNuevo_Click(object sender, EventArgs e)
        {
            PersonaModel persona = new(Model);
            persona.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmPersonaGetById frm = new(persona);
            frm.Refresh += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
    }
}

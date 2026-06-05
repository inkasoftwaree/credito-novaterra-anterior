using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Control;
using Mozo.MaestroBusiness;
using Mozo.Model.Maestro;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Maestro.Persona
{
    partial class FrmPersonaGetById
    {
        private void BtnPersonaDescendienteNuevo_Click(object sender, EventArgs e)
        {
            Button btnSender = (Button)sender;
            Point ptLowerLeft = new Point(0, btnSender.Height);
            ptLowerLeft = btnSender.PointToScreen(ptLowerLeft);
            MnuPersonaDescendiente.Show(ptLowerLeft);
        }

        private void GrdPersonaDescendienteConfig()
        {


            SettingDvModel st = new();
            st.ButtonLst = new List<Button>();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnPersonaDescendienteNuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);
            st.ShowSearch = false;


            st.HeaderLst = new List<HeaderModel> {
                    new HeaderModel() { Title="Tipo", Name= "NoTipoDescendiente", Col=1 },
                    new HeaderModel() { Title="Nombre Completo", Name= "Persona.NoNombreCompleto", Col=2 },
                    new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=PersonaDescendienteDelete_Click  },
                    new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=PersonaDescendiente_Edit_Click  },
                  };

            GrdPersonaDescendiente.Titulo = "Listado de Descendientes";
            GrdPersonaDescendiente.Config(st);

        }
        private void GetAllDescendiente()
        {

            PersonaDescendienteBusiness bPersonaDescendiente = new();
            IEnumerable<PersonaDescendienteModel> lst = bPersonaDescendiente.GetAll(new PersonaDescendienteModel()
            {
                CoEmpresa = Model.CoEmpresa,
                CoPersonaPadre = Model.CoPersona
            });
            GrdPersonaDescendiente.Bind(lst);
        }
        public void PersonaDescendienteDelete_Click(object sender, EventArgs e)
        {
            PersonaDescendienteModel? model = sender as PersonaDescendienteModel;
            PersonaDescendienteBusiness bPersonaDescendiente = new();
            bPersonaDescendiente.Delete(model);
            this.Info("Se elimino el registro.");
            GetAllDescendiente();
        }
        public void PersonaDescendiente_Edit_Click(object sender, EventArgs e)
        {
            PersonaDescendienteModel? personaDescendiente = sender as PersonaDescendienteModel;
            personaDescendiente.CoEstadoPagina = CoEstadoPagina.Edicion;

            PersonaModel model = new(EnuTipoGeneral.TipoPersona.Maestro.Descendiente);
            model.CoEmpresa = Model.CoEmpresa;
            model.CoPersona = personaDescendiente.CoPersonaHijo;
            model.CoTipoDescendiente = personaDescendiente.CoTipoDescendiente;
            model.CoPersonaPadre = Model.CoPersona;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmPersonaGetById frm = new(model);
            frm.ePersonaDescendiente += new EventHandler(OnPersonaDescendiente);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.MdiParent = this.MdiParent;
            frm.WindowState = FormWindowState.Normal;
            frm.Show();
        }
        public void OnPersonaDescendiente(object? sender, EventArgs e)
        {
            GetAllDescendiente();
        }

        public void PersonaDescendiente_Nuevo_Click(object sender, System.EventArgs e)
        {
            ToolStripMenuItem mnu = sender as ToolStripMenuItem;
            TipoModel descendiente = mnu.Tag as TipoModel;

            PersonaModel model = new(EnuTipoGeneral.TipoPersona.Maestro.Descendiente);
            model.CoEmpresa = Model.CoEmpresa;
            model.CoTipoDescendiente = descendiente.CoTipo;
            model.CoPersonaPadre = Model.CoPersona;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmPersonaGetById frm = new(model);
            frm.ePersonaDescendiente += new EventHandler(OnPersonaDescendiente);
            frm.StartPosition = FormStartPosition.CenterScreen;
            frm.MdiParent = this.MdiParent;
            frm.WindowState = FormWindowState.Normal;
            frm.Show();
        }

        private void MenuPersonaDescendiente()
        {
            TipoBusiness tipoBusiness = new();
            IEnumerable<TipoModel> lst = tipoBusiness.GetAllActivo(new TipoModel() { Filter = new() { CoEmpresa = Model.CoEmpresa, CoGrupo = EnuTipo.Maestro.PersonaDescendiente.CoGrupo } });
            foreach (TipoModel tipo in lst)
            {
                ToolStripMenuItem menu = new ToolStripMenuItem(tipo.NoTipo, null, PersonaDescendiente_Nuevo_Click);
                menu.Tag = tipo;
                MnuPersonaDescendiente.Items.Add(menu);
            }
        }

    }
}

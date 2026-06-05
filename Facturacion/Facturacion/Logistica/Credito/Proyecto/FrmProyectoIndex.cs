

using Logistica.Helper;

using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Proyecto
{
    public partial class FrmProyectoIndex : Form
    {
        public FrmProyectoIndex()
        {
            InitializeComponent();
        }

        private void FrmProyectoIndex_Load(object sender, EventArgs e)
        {
            DvgProyectoConfig();
            GetAll();
        }

        private void DvgProyectoConfig()
        {


            SettingDvModel st = new();
            st.ButtonLst = new List<Button>();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnNuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);



            st.HeaderLst = new List<HeaderModel> {
                new HeaderModel() { Title="Proyecto", Name= "NoProyecto", Col=1 },
                new HeaderModel() { Title="Partida", Name= "NuPartida", Col=1 },
                 new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=Delete_Click },
                new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=Edit_Click }
            };

            DvgProyecto.Titulo = "Listado de Proyectos";
            DvgProyecto.Config(st);
        }

        private void GetAll()
        {

            ProyectoBusiness bProyecto = new();
            IEnumerable<ProyectoModel> lst = bProyecto.GetAll(new ProyectoModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();

            DvgProyecto.Bind(lst);
        }

        public void Edit_Click(object sender, EventArgs e)
        {
            ProyectoModel? model = sender as ProyectoModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmProyectoGetById frm = new(model);
            frm.Refresh += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void Delete_Click(object sender, EventArgs e)
        {
            ProyectoModel? model = sender as ProyectoModel;
            ProyectoBusiness bProyecto = new();
            bProyecto.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }

        private void BtnNuevo_Click(object sender, EventArgs e)
        {
            ProyectoModel model = new();
            model.CoEmpresa = GlobalWin.Credential?.CoEmpresa;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmProyectoGetById frm = new(model);
            frm.Refresh += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }


        public void Refresh(object? sender, EventArgs e)
        {
            GetAll();
        }



        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }


    }
}

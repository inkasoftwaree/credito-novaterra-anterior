using Logistica.Credito.Etapa;
using Logistica.Helper;

using Mozo.Control;
using Mozo.CreditoBusiness;
using Mozo.Model;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Proyecto
{
    public partial class FrmProyectoGetById : Form
    {
        public ProyectoModel? Model { get; set; }
        public event EventHandler Refresh;


        private void GetById()
        {
            GrdEtapa.Visible = false;


            ProyectoBusiness bProyecto = new();
            ProyectoModel model = bProyecto.GetById(Model);
            if (model != null)
            {
                Model = model;


                NoProyecto.Text = model.NoProyecto;
                NuPartida.Text = model.NuPartida;
                NoDireccion.Text = model.NoDireccion;

                GrdEtapa.Visible = true;
                GetAllEtapa();
            }

        }

        public FrmProyectoGetById(ProyectoModel model)
        {
            InitializeComponent();
            Model = model;

        }

        private void FrmProyectoGetById_Load(object sender, EventArgs e)
        {
            GrdEtapaConfig();
            GetById();
        }

        private void BtnGraba_Click(object sender, EventArgs e)
        {
            //if (!FormBase.IsValidForm(this)) { return; }

            ProyectoBusiness bProyecto = new();

            Model.NoProyecto = NoProyecto.Text;
            Model.NoDireccion = NoDireccion.Text;
            Model.NuPartida = NuPartida.Text;


            if (!Formu.IsModelValid(Model)) { return; }
            if (Model.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                Model.CoProyecto = bProyecto.Insert(Model);
            }
            else if (Model.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bProyecto.Update(Model);
                Model.CoEstadoPagina = CoEstadoPagina.Edicion;
            }

            Refresh(Model, null);

            GetById();
            this.Success("Se actualizo el registro.");
            //this.Hide();


        }

        private void BtnSale_Click(object sender, EventArgs e) => this.Hide2();


        private void GrdEtapaConfig()
        {
            SettingDvModel st = new();
            st.ButtonLst = new List<Button>();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnNuevoEtapa_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);
            st.HeaderLst = new() {
                    new() {Name = "CoEstReg", TypeData= eGrid.TypeData.Number, TypeControl = eGrid.TypeControl.EstRegButton, Event_Click= Etapa_EstReg_Click },
                    new () { Title = "Etapa", Name = "NoEtapa", Col=1 },
                    new () { Title = "TEA", Name ="PqTEA", Col=1, TypeData = eGrid.TypeData.Decimal },
                    new () { Title = "ITF", Name = "PqITF", Col=1, TypeData = eGrid.TypeData.Decimal, FormatNumber="0.0000" },
                    new () {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=Delete_Click },
                new () {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=Edit_Click }
            };
            GrdEtapa.Titulo = "Listado de Etapas";
            GrdEtapa.Config(st);
        }

        private void Etapa_EstReg_Click(object? sender, EventArgs e)
        {
            EtapaModel? model = (EtapaModel?)sender;
            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                Id = model.CoEtapa,
                CoEstReg = model.CoEstReg
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshStateEtapa;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshStateEtapa(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            EtapaBusiness bEtapa = new();
            bEtapa.UpdateState(new EtapaModel() { CoEmpresa = model.CoEmpresa, CoEtapa = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetAllEtapa();
        }

        private void GetAllEtapa()
        {
            EtapaBusiness bEtapa = new();
            IEnumerable<EtapaModel> lst = bEtapa.GetAll(new EtapaModel() { CoEmpresa = Model.CoEmpresa, CoProyecto = Model.CoProyecto }).ToList();

            GrdEtapa.Bind(lst);
        }

        public void Edit_Click(object sender, EventArgs e)
        {
            EtapaModel? model = sender as EtapaModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;


            FrmEtapaGetById frm = new(model);
            frm.Refresh += new EventHandler(RefreshEtapa);
            Formu.Show(frm, this.MdiParent);
        }
        public void Delete_Click(object sender, EventArgs e)
        {
            EtapaModel? model = sender as EtapaModel;
            EtapaBusiness bEtapa = new();
            bEtapa.Delete(model);
            this.Info("Se elimino el registro.");
            GetAllEtapa();
        }

        private void BtnNuevoEtapa_Click(object sender, EventArgs e)
        {
            EtapaModel model = new EtapaModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoProyecto = Model.CoProyecto,
                CoEtapa = null,
                CoEstadoPagina = CoEstadoPagina.Nuevo
            };

            FrmEtapaGetById frm = new(model);
            frm.Refresh += new EventHandler(RefreshEtapa);
            Formu.Show(frm, this.MdiParent);
        }
        public void RefreshEtapa(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAllEtapa();
        }

    }
}

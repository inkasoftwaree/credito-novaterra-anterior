using Logistica.Helper;

using Mozo.Control;

using Mozo.CreditoBusiness;
using Mozo.Model;
using Mozo.Model.Seguridad;
using Mozo.Model.Urbano;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Credito.Bono
{
    public partial class FrmBonoIndex : Form
    {
        public FrmBonoIndex()
        {
            InitializeComponent();
        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide();
        }
        private void BtnBonoNuevo_Click(object sender, EventArgs e)
        {
            BonoModel model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmBonoGetById frm = new(model);
            frm.Refresh += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }


        public void Refresh(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAll();
        }


        private void GrdBonoConfig()
        {

            SettingDvModel st = new();
            st.ButtonLst = new List<Button>();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnBonoNuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {
                              new HeaderModel() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click = Bono_EstReg_Click },
                              new HeaderModel() { Title="Tipo", Name= "NoTipoBono", Col=1 },
                              new HeaderModel() { Title="Entidad", Name= "NoNombreCompleto", Col=2},
                              new HeaderModel() { Title="Fecha", Name= "FeBono",TypeData = eGrid.TypeData.Date, Col=1},
                              new HeaderModel() { Title="Monto", Name= "SsBono",TypeData = eGrid.TypeData.Decimal, Col=1 },
                              new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click = Bono_Delete_Click },
                              new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click = Bono_Edit_Click }

            };

            GrdBono.Titulo = "Listado de Bonos";
            GrdBono.Config(st);
        }
        private void GetAll()
        {
            BonoBusiness bBono = new();
            List<BonoModel> lst = bBono.GetAll(new BonoModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa
            }).ToList();

            lst = lst.OrderByDescending(x => x.FeBono).ToList();

            GrdBono.Bind(lst);
        }

        private void Bono_EstReg_Click(object? sender, EventArgs e)
        {
            BonoModel? model = (BonoModel)sender;

            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                CoEstReg = model.CoEstReg,
                Id = model.CoBono
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            BonoBusiness bBono = new();
            bBono.UpdateState(new BonoModel() { CoEmpresa = model.CoEmpresa, CoBono = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetAll();
        }


        public void Bono_Edit_Click(object? sender, EventArgs e)
        {
            BonoModel? model = sender as BonoModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;


            FrmBonoGetById frm = new(model);
            frm.Refresh += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void Bono_Delete_Click(object? sender, EventArgs e)
        {
            BonoModel? model = sender as BonoModel;
            BonoBusiness bBono = new();
            bBono.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }




        private void FrmBonoIndex_Load(object sender, EventArgs e)
        {
            GrdBonoConfig();
            GetAll();
        }
    }
}

using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.MaestroBusiness;
using Mozo.Model;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Maestro.Tipo
{
    public partial class FrmTipoIndex : Form
    {
        public FrmTipoIndex()
        {
            InitializeComponent();
        }

        private void PopulateGrupo()
        {
            TipoBusiness bTipo = new();
            List<TipoModel> lst = bTipo.GetAllGrupo(new TipoModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoModulo = CoModulo.SelectedValue.Text().Num() }).ToList();
            lst.Insert(0, new TipoModel() { NoTipo = ".:Todos:." });
            CoGrupo.DisplayMember = "NoTipo";
            CoGrupo.ValueMember = "CoTipo";
            CoGrupo.DataSource = lst;
            CoGrupo.Refresh();
        }

        private void FrmTipoIndex_Load(object sender, EventArgs e)
        {
            ControlLoad.CboTipoGeneral(CoEstReg, EnuTipoGeneral.EstadoRegistro_, ".:Todos:.", false);
            CreditoControl.PopulateEmpresaModulo(CoModulo);

            GrdTipoConfig();
        }
        private void BtnLast_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnNext_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnPrevius_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnFirst_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void GrdTipoConfig()
        {
            MasterDetailSettingModel mDS = new();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += Tipo_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            mDS.SettingMaster.ButtonLst.Add(BtnNuevo);

            mDS.SettingMaster.ShowPagging = true;
            mDS.SettingMaster.ShowSearch = true;
            mDS.SettingMaster.ShowRefresh = true;

            GrdTipo.First_Click += BtnFirst_Click;
            GrdTipo.Previus_Click += BtnPrevius_Click;
            GrdTipo.Next_Click += BtnNext_Click;
            GrdTipo.Last_Click += BtnLast_Click;


            mDS.SettingMaster.HeaderLst = new(){
                new () {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click = Tipo_EstReg_Click },
                new () { Title="Orden", Name= "NuOrden",TypeData = eGrid.TypeData.Number,Col=0.3 },
                new () { Title="Nombre", Name= "NoTipo", Col=2  } ,
                new () { Title="Sigla", Name= "NoSigla", Col=1  },
                new () { Title="#", Name= "QtHijo", Col= 0.3, TypeData = eGrid.TypeData.Number},
                new () { Title="Valor", Name= "NoValor", Col=1  },
                new () { Title="", Name= "FlDefault", TypeControl = eGrid.TypeControl.CheckBox },
                new () {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=Tipo_Delete_Click },
                new () {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=Tipo_Edit_Click }
            };

            mDS.SettingMaster.Title = "Listado de Tipos";
            mDS.SettingMaster.Event.Checked_Changed += Tipo_Checked_Changed;

            GrdTipo.Search_KeyPress += Tipo_Search_KeyPress;
            GrdTipo.Actualiza_Click += Tipo_Actualiza_Click;


            GrdTipo.Setting(mDS);

        }

        private void GetAll(int? pageIndex = 0, string? noInputSearch = null)
        {

            if (CoGrupo.SelectedValue == null) { this.Warning("Seleccione Grupo"); return; }

            TipoBusiness bTipo = new();

            IEnumerable<TipoModel> lst = bTipo.GetAll(new TipoModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa,
                    CoGrupo = CoGrupo.SelectedValue.Text().Num(),
                    NoInputSearch = noInputSearch == null ? GrdTipo.SearchText : noInputSearch,
                    CoEstReg = CoEstReg.SelectedValue.Text().Num(),
                    PageIndex = pageIndex
                }
            });

            GrdTipo.Bind(lst);
        }

        private void Tipo_Actualiza_Click(object? sender, EventArgs e) => GetAll();

        private void Tipo_Search_KeyPress(object? sender, EventArgs e) => GetAll(null, (string?)sender);

        private void Tipo_Nuevo_Click(object? sender, EventArgs e)
        {
            TipoModel? model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoModulo = CoModulo.SelectedValue.Text().Num();
            model.CoGrupo = CoGrupo.SelectedValue.Text().Num();
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmTipoGetById frm = new(model);
            frm.eRefresh += new EventHandler(OnRefresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void Tipo_EstReg_Click(object? sender, EventArgs e)
        {
            TipoModel? model = (TipoModel?)sender;

            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                Id = model.CoTipo,
                CoEstReg = model.CoEstReg,
                CoGrupo = model.CoGrupo
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            TipoBusiness bTipo = new();
            bTipo.UpdateState(new TipoModel() { CoEmpresa = model.CoEmpresa, CoTipo = model.Id, CoEstReg = model.CoEstReg, CoGrupo = model.CoGrupo });
            this.Success("Se actualizo el estado.");
            GetAll();
        }

        private void Tipo_Checked_Changed(object? sender, EventArgs e)
        {
            HeaderModel? header = (HeaderModel?)sender;
            if (header != null)
            {
                TipoModel? tipo = (TipoModel?)header.Tag;
                tipo.FlDefault = (int?)header.Value ?? 0;
                TipoBusiness bTipo = new();
                bTipo.UpdateDefault(tipo);
                this.Success("Se actualizo el estado.");
                GetAll();
            }
        }

        public void Tipo_Edit_Click(object? sender, EventArgs e)
        {
            TipoModel? model = sender as TipoModel;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmTipoGetById frm = new(model);
            frm.eRefresh += new EventHandler(OnRefresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void Tipo_Delete_Click(object? sender, EventArgs e)
        {
            TipoModel? model = sender as TipoModel;
            TipoBusiness bTipo = new();
            bTipo.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }
        private void BtnTipoSale_Click(object? sender, EventArgs e) => this.Hide2();

        public void OnRefresh(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAll();
        }
        private void CoModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateGrupo();
        }

        private void BtnTipoBusca_Click(object sender, EventArgs e)
        {

            GetAll();
        }
    }
}

using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.EmpresaBusiness;
using Mozo.FacturacionBusiness;
using Mozo.Model;
using Mozo.Model.Empresa;
using Mozo.Model.Facturacion;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Facturacion.Correlativo
{
    public partial class FrmCorrelativoIndex : Form
    {

        public FrmCorrelativoIndex()
        {
            InitializeComponent();
            CoLocal.SelectedIndexChanged += CoLocal_SelectedIndexChanged;
            CoTipoDocumento.SelectedIndexChanged += CoTipoDocumento_SelectedIndexChanged;
            CoEstReg.SelectedIndexChanged += CoEstReg_SelectedIndexChanged;
            BtnCorrelativoSale.Click += BtnCorrelativoSale_Click;
        }

        private void CoEstReg_SelectedIndexChanged(object? sender, EventArgs e) => GetAll();

        private void CoTipoDocumento_SelectedIndexChanged(object? sender, EventArgs e) => GetAll();

        private void FrmPersonaIndex_Load(object sender, EventArgs e)
        {
            GrdCorrelativoSetting();
            ControlLoad.CboTipoGeneral(CoEstReg, EnuTipoGeneral.EstadoRegistro_, ".:Todos:.", false);

            ControlLoad.CboTipoGeneral(CoTipoDocumento, EnuTipoGeneral.Contabilidad.DocumentoTributario_, ".:Todos:.", false);

            PopulateLocal();

        }
        public void PopulateLocal()
        {
            LocalBusiness bLocal = new();
            List<LocalModel> lst = bLocal.GetAllActivo(new LocalModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa }).ToList();
            lst.Insert(0, new LocalModel() { NoLocal = ".:Seleccionar:." });
            CoLocal.DisplayMember = "NoLocal";
            CoLocal.ValueMember = "CoLocal";
            CoLocal.DataSource = lst;
            CoLocal.Refresh();
        }

        private void GrdCorrelativoSetting()
        {
            MasterDetailSettingModel mDS = new();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += Correlativo_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            mDS.SettingMaster.ButtonLst.Add(BtnNuevo);

            mDS.SettingMaster.HeaderLst = new() {
                  new() {Name = "CoEstReg", TypeData= eGrid.TypeData.Number, TypeControl = eGrid.TypeControl.EstRegButton, Event_Click = Correlativo_EstReg_Click},
                new() { Title="Local", Name= "NoLocal", Col=1 },
                new() { Title="Tipo documento", Name= "NoTipoDocumentoTributario",  Col=1 },
                new() { Title="Seie", Name= "NuSerie", Col=1 },
                new() { Title="N° concecutivo", Name= "NuDocumento", TypeData = eGrid.TypeData.Number, Col=1 },
                new () { Title="", Name= "FlDefecto", TypeControl = eGrid.TypeControl.CheckBox },
                new () {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click= Correlativo_Edit_Click },
                  new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click= Correlativo_Delete_Click },
            };
            mDS.SettingMaster.Event.Checked_Changed += Correlativo_Checked_Changed;
            mDS.SettingMaster.Title = "Listado de Correlativos";

            GrdCorrelativo.Setting(mDS);

        }

        private void Correlativo_EstReg_Click(object? sender, EventArgs e)
        {
            CorrelativoModel? model = (CorrelativoModel?)sender;

            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                Id = model.CoCorrelativo,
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
            CorrelativoBusiness bCorrelativo = new();
            bCorrelativo.UpdateState(new CorrelativoModel() { CoEmpresa = model.CoEmpresa, CoCorrelativo = model.Id, CoEstReg = model.CoEstReg, CoGrupo = model.CoGrupo });
            this.Success("Se actualizo el estado.");
            GetAll();
        }

        private void Correlativo_Checked_Changed(object? sender, EventArgs e)
        {
            HeaderModel? header = (HeaderModel?)sender;
            if (header != null)
            {
                CorrelativoModel? correlativo = (CorrelativoModel?)header.Tag;
                correlativo.FlDefecto = (int?)header.Value ?? 0;
                CorrelativoBusiness bCorrelativo = new();
                bCorrelativo.SetDefault(correlativo);
                GetAll();
            }
        }

        private void GetAll()
        {
            CorrelativoBusiness bCorrelativo = new();
            List<CorrelativoModel> lst = bCorrelativo.GetAll(new CorrelativoModel()
            {
                CoEmpresa = GlobalWin.Credential.CoEmpresa,
                CoLocal = CoLocal.SelectedValue.Text().Num(),
                CoTipoDocumento = CoTipoDocumento.SelectedValue.Text().Num(),
                CoEstReg = CoEstReg.SelectedValue.Text().Num()
            }).ToList();
            //lst = lst.OrderByDescending(x => x.FeCompra).ThenBy(y => y.CoTipoDocumento).ToList();

            GrdCorrelativo.Bind(lst);
        }

        private void Correlativo_Nuevo_Click(object? sender, EventArgs e)
        {
            CorrelativoModel model = new();
            //model.CoLocal = CoLocal;
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmCorrelativoGetById frm = new(model);
            frm.eRefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }



        public void Correlativo_Edit_Click(object? sender, EventArgs e)
        {
            CorrelativoModel? model = (CorrelativoModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmCorrelativoGetById frm = new(model);
            frm.eRefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void Correlativo_Delete_Click(object? sender, EventArgs e)
        {
            CorrelativoModel? model = (CorrelativoModel?)sender;
            CorrelativoBusiness bCorrelativo = new();
            bCorrelativo.Delete(model);
            this.Info("Se elimino el registro.");
            GetAll();
        }
        public void Refresh(object? sender, EventArgs e) => GetAll();

        private void BtnCorrelativoSale_Click(object? sender, EventArgs e) => this.Hide2();


        private void CoLocal_SelectedIndexChanged(object? sender, EventArgs e) => GetAll();
    }
}

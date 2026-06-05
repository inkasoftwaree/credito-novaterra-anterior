using System.Data;

using Logistica.Helper;
using Logistica.Maestro.Reporte.Persona;
using Logistica.Seguridad.Permiso;

using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Control;
using Mozo.MaestroBusiness;
using Mozo.Model;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Maestro.Persona
{
    public partial class FrmPersonaIndex : Form
    {
        public FrmPersonaIndex()
        {
            InitializeComponent();
        }

        private void PopulateTipoPersona()
        {

            TipoGeneralBusiness bTipoGeneral = new();
            List<TipoGeneralModel> lst = bTipoGeneral.GetAllActivoByModulo(new TipoGeneralModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoModulo = CoModulo.SelectedValue.Text().Num(), CoGrupo = EnuTipoGeneral.TipoPersona_ }).ToList();
            lst.Insert(0, new TipoGeneralModel() { NoTipo = ".:Todos:." });
            CoTipoPersona.DisplayMember = "NoTipo";
            CoTipoPersona.ValueMember = "CoTipo";
            CoTipoPersona.DataSource = lst;
            CoTipoPersona.Refresh();
        }
        private void FrmPersonaIndex_Load(object sender, EventArgs e)
        {
            ControlLoad.CboTipoGeneral(CoEstReg, EnuTipoGeneral.EstadoRegistro_, ".:Todos:.", false);
            CreditoControl.PopulateEmpresaModulo(CoModulo);
            GrdPersonaConfig();
        }

        public void BtnPersonaNuevo_Click(object? sender, EventArgs e)
        {
            if (CoModulo.SelectedValue is null)
            {
                MessageBox.Show("Seleccione el Proyecto");
                return;
            }

            PersonaModel model = new();
            model.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            model.CoModulo = CoModulo.SelectedValue.Text().Num();
            model.CoTipoPersona = CoTipoPersona.SelectedValue.Text().Num();
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmPersonaGetById frm = new(model);
            frm.Refresh += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        private void BtnLast_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnNext_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnPrevius_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void BtnFirst_Click(object? sender, EventArgs e) => GetAll((int?)((Button?)sender).Tag);
        private void GrdPersonaConfig()
        {
            MasterDetailSettingModel mDS = new();

            Button BtnNuevo = new Button();
            BtnNuevo.Click += BtnPersonaNuevo_Click;
            BtnNuevo.Text = "Nuevo";
            mDS.SettingMaster.ButtonLst.Add(BtnNuevo);

            Button BtnExportar = new Button();
            BtnExportar.Click += Persona_Exportar_Click;
            BtnExportar.Text = "Exportar";
            mDS.SettingMaster.ButtonLst.Add(BtnExportar);

            mDS.SettingMaster.ShowPagging = true;
            mDS.SettingMaster.ShowSearch = true;


            GrdPersona.First_Click += BtnFirst_Click;
            GrdPersona.Previus_Click += BtnPrevius_Click;
            GrdPersona.Next_Click += BtnNext_Click;
            GrdPersona.Last_Click += BtnLast_Click;


            mDS.SettingMaster.HeaderLst = new(){
                  new() {Name = "CoEstReg",  TypeControl = eGrid.TypeControl.EstRegButton, Event_Click=Persona_EstReg_Click },
                     new() { Title="Documento", Name= "NoDocumento", Col=1 },
                    new() { Title="Nombres", Name= "NoNombreCompleto", Col=2 },
                      new() { Title="Login", Name= "Permiso.NoUsuario", Col=1 },
                    new() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=PersonaDelete_Click },
                    new() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=Persona_Edit_Click },
                    new() {Name = "Setting",  TypeControl = eGrid.TypeControl.SettingButton, Event_Click=Persona_Setting_Click }
            };

            mDS.SettingMaster.ShowRefresh = true;
            mDS.SettingMaster.Title = "Listado de Personas";

            GrdPersona.Search_KeyPress += Persona_Search_KeyPress;
            mDS.SettingMaster.Event.Row_Paint += Persona_Row_Paint;
            GrdPersona.Actualiza_Click += Persona_Actualiza_Click;

            GrdPersona.Setting(mDS);

        }

        private void Persona_Actualiza_Click(object? sender, EventArgs e) => GetAll();



        private void GetAll(int? pageIndex = 0, string? noInputSearch = null)
        {
            //if (CoModulo.SelectedValue is null)
            //{
            //    "Seleccione la Módulo".showInformation(); return;
            //}

            PersonaBusiness bPersona = new();
            List<PersonaModel> lst = bPersona.GetAll(new PersonaModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa,
                    CoModulo = CoModulo.SelectedValue.Text().Num(),
                    CoTipoPersona = CoTipoPersona.SelectedValue.Text().Num(),
                    CoTipoDocumento = null,
                    NoInputSearch = noInputSearch == null ? GrdPersona.SearchText : noInputSearch,
                    CoEstReg = CoEstReg.SelectedValue.Text().Num(),
                    PageIndex = pageIndex
                }
            }).ToList();
            lst = lst.OrderBy(x => x.NoApellidoP).ThenBy(y => y.NoApellidoM).ToList();
            GrdPersona.Bind(lst);
        }

        private void Persona_Exportar_Click(object? sender, EventArgs e)
        {
            RptPersona rpt = new();
            rpt.GetAll(new PersonaModel()
            {
                Filter = new()
                {
                    CoEmpresa = GlobalWin.Credential.CoEmpresa,
                    CoModulo = CoModulo.SelectedValue.Text().Num(),
                    CoTipoPersona = CoTipoPersona.SelectedValue.Text().Num(),
                    CoTipoDocumento = null,
                    //NoInputSearch = noInputSearch,
                    CoEstReg = CoEstReg.SelectedValue.Text().Num()
                }
            });
        }

        private void Persona_Search_KeyPress(object? sender, EventArgs e) => GetAll(null, (string?)sender);
        private void Persona_EstReg_Click(object? sender, EventArgs e)
        {
            PersonaModel? model = (PersonaModel?)sender;

            BaseModel Base = new()
            {
                CoEmpresa = model.CoEmpresa,
                CoEstReg = model.CoEstReg,
                Id = model.CoPersona
            };
            FrmCoEstReg frm = new(Base);
            frm.eRefreshState += OnRefreshState;
            Formu.Show(frm, this.MdiParent);
        }

        private void OnRefreshState(object? sender, EventArgsModel e)
        {
            BaseModel? model = (BaseModel?)e.Model;
            PersonaBusiness bPersona = new();
            bPersona.UpdateState(new PersonaModel() { CoEmpresa = model.CoEmpresa, CoPersona = model.Id, CoEstReg = model.CoEstReg });
            this.Success("Se actualizo el estado.");
            GetAll();
        }

        private void Persona_Setting_Click(object? sender, EventArgs e)
        {
            PersonaModel? model = (PersonaModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmPermisoGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        public void Persona_Row_Paint(object? sender, GridEventArgs e)
        {
            if (e.Row != null)
            {
                PersonaModel? model = (PersonaModel?)e.Model;

                //if (model.CoEstadoBono != null)
                //{
                //    Color color = System.Drawing.ColorTranslator.FromHtml(model.NoEstadoBonoColor);

                //    e.Row.Cells["NoModoPago"].Style.BackColor = color;
                //    e.Row.Cells["NoModoPago"].ToolTipText = model.NoEstadoBono;
                //}

            }
        }



        public void Persona_Edit_Click(object? sender, EventArgs e)
        {
            PersonaModel? model = (PersonaModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmPersonaGetById frm = new(model);
            frm.Refresh += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }
        public void PersonaDelete_Click(object? sender, EventArgs e)
        {
            PersonaModel? model = (PersonaModel?)sender;
            PersonaBusiness bPersona = new();
            bPersona.Delete(model);
            this.Info("Se elimino el regisro.");
            GetAll();
        }
        public void Refresh(object? sender, EventArgs e)
        {
            GetAll();
        }

        private void BtnSale_Click(object sender, EventArgs e) => this.Hide2();


        private void CoModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulateTipoPersona();
        }

        private void BtnPersonaBusca_Click(object sender, EventArgs e)
        {
            GetAll();
        }

        private void BtnPersonaSale_Click(object sender, EventArgs e) => this.Hide2();
    }
}

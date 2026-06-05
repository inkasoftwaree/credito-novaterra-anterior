using System.Data;

using Logistica.Helper;
using Logistica.Seguridad.ConfigModulo;
using Logistica.Seguridad.ModuloUsuario;

using Mozo.Comun.Helper.Enu;
using Mozo.Control;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;
using static Mozo.Control.GridModel;

namespace Logistica.Seguridad.Permiso
{
    public partial class FrmPermisoGetById : Form
    {
        public PersonaModel? Persona { get; set; }
        public PermisoModel? Model { get; set; }

        public event EventHandler? RefreshPadre;
        public FrmPermisoGetById(PersonaModel? persona)
        {
            InitializeComponent();
            Persona = persona;
        }

        private void GetById()
        {
            PermisoBusiness bPermiso = new();
            Persona = bPermiso.GetById(new PermisoModel() { CoPersona = Persona.CoPersona });
            NoPersona.Text = Persona.NoNombreCompleto;
            Model = Persona.Permiso;
            if (Model != null)
            {
                Persona.CoEstadoPagina = EnuCommon.CoEstadoPagina.Edicion;
                NoUsuario.Text = Model.NoUsuario;
                NoClave.Text = Model.NoClave;

                GrdModuloUsuario.Visible = true;

                GetAllModuloUsuario();

            }
            else
            {
                Persona.CoEstadoPagina = EnuCommon.CoEstadoPagina.Nuevo;
            }
        }
        private void GrdModuloUsuarioConfig()
        {
            SettingDvModel st = new();
            st.Font = new System.Drawing.Font("Verdana", 10);
            st.ShowSearch = false;
            st.ButtonLst = new List<Button>();
            Button BtnNuevo = new Button();
            BtnNuevo.Click += ModuloUsuario_Nuevo_Click;
            BtnNuevo.Text = "Nuevo";
            st.ButtonLst.Add(BtnNuevo);

            st.HeaderLst = new List<HeaderModel> {
                new HeaderModel() { Title="Módulo", Name= "NoModulo", Col=1.5 },
                new HeaderModel() { Title = "Perfil", Name = "NoPerfil", Col =1 },
                new HeaderModel() { Title = "Expiración", Name = "FeExpiracion", Col = 0.7, TypeData= eGrid.TypeData.Date },
                new HeaderModel() {Name = "Delete",  TypeControl = eGrid.TypeControl.DeleteButton, Event_Click=ModuloUsuario_Delete_Clik  },
                new HeaderModel() {Name = "Edit",  TypeControl = eGrid.TypeControl.EditButton, Event_Click=ModuloUsuario_Edit_Clik  },
                 new HeaderModel() {Name = "Config",  TypeControl = eGrid.TypeControl.SettingButton, Event_Click=ModuloUsuario_Config_Clik  }
            };

            GrdModuloUsuario.Titulo = "Lista de Módulos";
            GrdModuloUsuario.Config(st);
            GrdModuloUsuario.Visible = false;
        }
        private void GetAllModuloUsuario()
        {
            ModuloUsuarioBusiness bModuloUsuario = new();
            ModuloUsuarioModel ModuloUsuario = new()
            {
                CoEmpresa = Persona.CoEmpresa,
                CoPersona = Persona.CoPersona
            };
            List<ModuloUsuarioModel> lst = bModuloUsuario.GetAllPersona(ModuloUsuario).ToList();
            lst = lst.OrderByDescending(x => x.FeExpiracion).ToList();
            DataGridView dgv = GrdModuloUsuario.Bind(lst);
        }

        private void ModuloUsuario_Config_Clik(object? sender, EventArgs e)
        {
            ModuloUsuarioModel? model = (ModuloUsuarioModel?)sender;

            if (model.CoModulo == EnuSeguridad.Modulo.Facturacion.CoModulo)
            {
                FrmFacturacionConfig frm = new(model);
                frm.RefreshPadre += new EventHandler(Refresh);
                Formu.Show(frm, this.MdiParent);

            }
            else if (model.CoModulo == EnuSeguridad.Modulo.Urbano.CoModulo)
            {
                FrmCreditoConfig frm = new(model);
                frm.RefreshPadre += new EventHandler(Refresh);
                Formu.Show(frm, this.MdiParent);

            }
        }

        private void ModuloUsuario_Edit_Clik(object? sender, EventArgs e)
        {
            ModuloUsuarioModel? model = (ModuloUsuarioModel?)sender;
            model.CoEstadoPagina = CoEstadoPagina.Edicion;
            FrmModuloUsuarioGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);

        }

        private void ModuloUsuario_Delete_Clik(object? sender, EventArgs e)
        {
            ModuloUsuarioBusiness bModuloUsuario = new();
            ModuloUsuarioModel model = (ModuloUsuarioModel)sender;
            bModuloUsuario.Delete(model);
            this.Info("Se elimino el registro.");
            GetAllModuloUsuario();
        }
        public void ModuloUsuario_Nuevo_Click(object? sender, EventArgs e)
        {
            ModuloUsuarioModel model = new();
            model.CoEmpresa = Persona.CoEmpresa;
            model.CoPersona = Persona.CoPersona;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmModuloUsuarioGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        public void Refresh(object? sender, EventArgs e) => GetAllModuloUsuario();

        private void FrmPermisoGetById_Load(object sender, EventArgs e)
        {
            GrdModuloUsuarioConfig();
            GetById();
        }

        private void BtnPermisoSale_Click(object sender, EventArgs e) => this.Hide2();

        private void BtnPermisoGraba_Click(object sender, EventArgs e)
        {
            PermisoBusiness bPermiso = new();
            PermisoModel permiso = new();
            permiso.CoEmpresa = Persona.CoEmpresa;
            permiso.CoPersona = Persona.CoPersona;
            permiso.NoUsuario = NoUsuario.Text;
            permiso.NoClave = NoClave.Text;
            if (!Formu.IsModelValid(permiso)) { return; }
            if (Persona.CoEstadoPagina == CoEstadoPagina.Nuevo)
            {
                permiso.CoPermiso = bPermiso.Insert(permiso);
            }
            else if (Persona.CoEstadoPagina == CoEstadoPagina.Edicion)
            {
                bPermiso.Update(permiso);
            }

            GetById();
            this.Success("Se grabaron los cambios.");
            Refresh(permiso, null);
        }
    }
}


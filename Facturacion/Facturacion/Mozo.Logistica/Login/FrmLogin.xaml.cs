using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

using Mozo.Comun.Helper.Global;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness.Login;

using static Mozo.Comun.Helper.Enu.EnuSeguridad;

namespace Mozo.Logistica.Login
{
    /// <summary>
    /// Interaction logic for FrmLogin.xaml
    /// </summary>
    public partial class FrmLogin : Window
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void BtnIngresa_Click(object sender, RoutedEventArgs e)
        {
            if (NoUsuario.Text.EsNulo() || NoClave.Password.EsNulo())
            {
                MessageBox.Show("Ingrese Usuario o Clave");
                return;
            }

            MenuBusiness bMenu = new();
            PermisoBusiness bPermiso = new PermisoBusiness();
            PermisoModel permiso = new();
            permiso.NoUsuario = NoUsuario.Text;
            permiso.NoClave = NoClave.Password;
            PersonaModel persona = bPermiso.GetByUser(permiso);

            if (persona == null)
            {
                MessageBox.Show("Usuario no existe");
                return;
            }
            else
            {
                GlobalCredentialModel Credential = new();
                Credential.CoEmpresa = persona.CoEmpresa;
                Credential.CoPersona = persona.CoPersona;
                Credential.NoPersona = persona.NoPersona;
                Credential.NoApellidoP = persona.NoApellidoP;
                Credential.NoApellidoM = persona.NoApellidoM;
                Credential.Permiso = new();
                Credential.Permiso.CoPermiso = persona.Permiso.CoPermiso;
                Credential.Permiso.NoUsuario = persona.Permiso.NoUsuario;
                Credential.Permiso.CoLang = persona.Permiso.CoLang;

                //return bMenu.GetAllModulo(new ModuloUsuarioModel() { CoEmpresa = Credential.CoEmpresa, CoModulo = CoModulo, CoPersona = Credential.CoPersona });
                

                GlobalMenuModel Menu = new GlobalMenuModel();
                Menu.ModuloUsuarioCol = bMenu.GetAllModulo(new ModuloUsuarioModel() { CoEmpresa = Credential.CoEmpresa, CoPersona = Credential.CoPersona });

                //[JsonPropertyName("Token")] public GlobalCredentialTokenModel Token { get; set; }
                //[JsonPropertyName("Empresa")] public GlobalCredentialEmpresaModel Empresa { get; set; }
                //[JsonPropertyName("Permiso")] public GlobalCredentialPermisoModel Permiso { get; set; }
                //[JsonPropertyName("Ingreso")] public GlobalCredentialIngresoModel Ingreso { get; set; }

                GlobalWin.Credential = Credential;

                FrmPrincipal frm = new FrmPrincipal();
                frm.Show();
                this.Hide();

            }
        }

    }
}
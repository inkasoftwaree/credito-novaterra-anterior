using Mozo.Comun.Helper.Global;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness.Login;

namespace Logistica.Login
{
    public partial class FrmLogin : Form
    {
        public FrmLogin()
        {
            InitializeComponent();
        }

        private void BtnAcepta_Click(object sender, EventArgs e)
        {
            if (TxtUsuario.Text.EsNulo() || TxtClave.Text.EsNulo())
            {
                MessageBox.Show("Ingrese Usuario o Clave");
                return;
            }

            PermisoBusiness bPermiso = new PermisoBusiness();
            PermisoModel permiso = new();
            permiso.NoUsuario = TxtUsuario.Text;
            permiso.NoClave = TxtClave.Text;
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

                //[JsonPropertyName("Token")] public GlobalCredentialTokenModel Token { get; set; }
                //[JsonPropertyName("Empresa")] public GlobalCredentialEmpresaModel Empresa { get; set; }
                //[JsonPropertyName("Permiso")] public GlobalCredentialPermisoModel Permiso { get; set; }
                //[JsonPropertyName("Ingreso")] public GlobalCredentialIngresoModel Ingreso { get; set; }

                GlobalWin.Credential = Credential;

                FrmPrincipal principal = new FrmPrincipal();
                principal.Show();
                Hide();
            }

        }

    }
}

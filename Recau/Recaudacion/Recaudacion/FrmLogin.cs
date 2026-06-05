using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness.Login;

namespace Recaudacion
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

            PermisoBusiness permisoBusiness = new();
            PermisoModel permiso = new();
            permiso.NoUsuario = TxtUsuario.Text;
            permiso.NoClave = TxtClave.Text;
            PersonaModel persona = permisoBusiness.GetByUser(permiso);

            if (persona == null)
            {
                MessageBox.Show("Usuario no existe");
                return;
            }
            else
            {
                EnuCommon.USER_DEFAULT = persona.CoPersona;
                FrmPrincipal principal = new FrmPrincipal();
                principal.Show();
                this.Hide();

            }



        }
    }
}

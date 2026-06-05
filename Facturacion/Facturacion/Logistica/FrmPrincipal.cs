using Logistica.Helper;

using Mozo.Comun.Helper.Enu;
//using Logistica.Inventario.Articulo;
using Mozo.Comun.Helper.Global;
using Mozo.Model.ConfigModule;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness.Login;

namespace Logistica
{
    public partial class FrmPrincipal : Form
    {
        public FrmPrincipal()
        {
            InitializeComponent();
        }

        MenuStrip? MnuStrip;
        ToolStripMenuItem? MnuStripItem;

        private void FrmPrincipal_Load(object sender, EventArgs e)
        {
            MnuStrip = new MenuStrip();
            this.Controls.Add(MnuStrip);
            MenuBusiness bMenu = new();

            List<ModuloUsuarioModel> ModuloLst = bMenu.GetAllModulo(new ModuloUsuarioModel() { CoEmpresa = GlobalWin.Credential.CoEmpresa, CoPersona = GlobalWin.Credential.CoPersona });

            foreach (ModuloUsuarioModel moduloUsuario in ModuloLst)
            {
                if (moduloUsuario.CoModulo == EnuSeguridad.Modulo.Urbano.CoModulo)
                {
                    if (moduloUsuario.TxConfiguracion.NoNulo())
                    {
                        GlobalWin.CreditoConfig = moduloUsuario.TxConfiguracion.Deserializa<CreditoConfigModel>();
                    }
                }
                else if (moduloUsuario.CoModulo == EnuSeguridad.Modulo.Facturacion.CoModulo)
                {
                    if (moduloUsuario.TxConfiguracion.NoNulo())
                    {
                        GlobalWin.FacturacionConfig = moduloUsuario.TxConfiguracion.Deserializa<FacturacionConfigModel>();
                    }
                }

                MnuStripItem = new ToolStripMenuItem(moduloUsuario.NoModulo);
                MnuStripItem.Font = new Font("Verdana", 11);
                foreach (MenuModel menu in moduloUsuario.MenuCol)
                {
                    ToolStripMenuItem tMenu = new ToolStripMenuItem(moduloUsuario.CoModulo + "X" + menu.CoMenu);
                    tMenu.Text = menu.NoMenu.Mayuscula();
                    tMenu.Enabled = false;
                    MnuStripItem.DropDownItems.Add(tMenu);
                    ToolStripSeparator lMenu = new ToolStripSeparator();
                    MnuStripItem.DropDownItems.Add(lMenu);
                    SubMenu(MnuStripItem, menu.PaginalCol);
                }
                MnuStrip.Items.Add(MnuStripItem);
            }
        }

        public void SubMenu(ToolStripMenuItem mnu, List<PaginaModel> PaginaLst)
        {
            foreach (PaginaModel pagina in PaginaLst)
            {
                if (pagina.NoControlador == "Evento_Independiente")
                {
                    if (pagina.NoAccion == "BackupBaseDato")
                    {
                        ToolStripMenuItem SSMenu = new ToolStripMenuItem(pagina.NoOpcion, null, new EventHandler(SeguridadBackup_Click));
                        mnu.DropDownItems.Add(SSMenu);
                    }
                }
                else
                {
                    ToolStripMenuItem SSMenu = new ToolStripMenuItem(pagina.NoOpcion, null, new EventHandler(ChildClick));
                    SSMenu.Tag = pagina;
                    mnu.DropDownItems.Add(SSMenu);
                }
            }
        }

        private void ChildClick(object? sender, EventArgs e)
        {
            PaginaModel? model = (PaginaModel)((ToolStripMenuItem)sender).Tag;
            string formtocall = "Logistica." + model.NoArea + "." + model.NoControlador + "." + model.NoAccion;
            Form frm = Activator.CreateInstance(Type.GetType(formtocall)) as Form;
            Formu.Show(frm, this);
        }

        private void SeguridadBackup_Click(object sender, EventArgs e)
        {
            SaveFileDialog Sfd = new SaveFileDialog();
            Sfd.FileName = "Log" + DateTime.Now.ToString("yyyyMMddHHmmss");
            Sfd.Filter = "SqlServer|*.bak";
            Sfd.Title = "Guardar Archivo en bak";
            if (Sfd.ShowDialog() == DialogResult.OK)
            {
                BackupBusiness backupBusiness = new();
                backupBusiness.Save(Sfd.FileName);
            }
        }

        private void FrmPrincipal_FormClosing(object sender, FormClosingEventArgs e)
        {
            Application.Exit();
        }
    }
}

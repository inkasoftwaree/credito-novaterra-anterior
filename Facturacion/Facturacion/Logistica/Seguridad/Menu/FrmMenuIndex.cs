using Logistica.Helper;
using Logistica.Seguridad.Pagina;

using Mozo.Comun.Helper.Global;
using Mozo.Model;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

using static Mozo.Comun.Helper.Enu.EnuCommon;

namespace Logistica.Seguridad.Menu
{
    public partial class FrmMenuIndex : Form
    {
        public FrmMenuIndex()
        {
            InitializeComponent();
        }
        private bool flLoad = false;
        static ImageList _imageList;
        public static ImageList ImageList
        {
            get
            {
                if (_imageList == null)
                {
                    _imageList = new ImageList();
                    _imageList.Images.Add("Activo", Properties.Resources.Activo);
                    _imageList.Images.Add("Inactivo", Properties.Resources.Inactivo);
                }
                return _imageList;
            }
        }


        public void PopulateModulo()
        {
            ModuloBusiness bModulo = new();
            List<ModuloModel> lst = bModulo.GetAllActivoSinArea().ToList();
            lst.Insert(0, new ModuloModel() { NoModulo = ".:Seleccionar:." });
            CoModulo.DisplayMember = "NoModulo";
            CoModulo.ValueMember = "CoModulo";
            CoModulo.DataSource = lst;
            CoModulo.Refresh();
        }

        private void FrmPersonaIndex_Load(object sender, EventArgs e)
        {
            PopulateModulo();
            flLoad = true;
        }

        private void GetAll()
        {
            if (flLoad == false) return;
            ModuloModel modulo = (ModuloModel)CoModulo.SelectedItem;
            if (modulo.CoModulo == null)
            {
                MessageBox.Show("Seleccione el Módulo");
                return;
            }

            MenuBusiness bMenu = new();
            List<MenuModel> lst = bMenu.GetAllMenuAndPagina(new MenuModel()
            {
                CoModulo = modulo.CoModulo
            }).ToList();

            TrvMenu.Nodes.Clear();
            TrvMenu.ContextMenuStrip = MnuMenu;
            TrvMenu.ImageList = ImageList;

            TreeNode root = new();
            root.Name = modulo.CoModulo.Text();
            root.Text = modulo.NoModulo;
            root.Tag = modulo;

            if (lst.Count > 0)
            {
                foreach (MenuModel menu in lst)
                {
                    TreeNode nodMenu = new();
                    nodMenu.Name = modulo.CoModulo.Text() + "|" + menu.CoMenu.Text();
                    nodMenu.Text = menu.NuOrden + " - " + menu.NoMenu;
                    nodMenu.Tag = menu;
                    if (menu.CoEstReg == 1)
                    {
                        nodMenu.ImageKey = "Activo";
                        nodMenu.SelectedImageKey = "Activo";
                    }
                    else
                    {
                        nodMenu.ImageKey = "Inactivo";
                        nodMenu.SelectedImageKey = "Inactivo";
                    }

                    foreach (PaginaModel pagina in menu.PaginalCol.AsNotNull())
                    {

                        TreeNode nodPagina = new();
                        nodPagina.Name = menu.CoMenu + "|" + pagina.CoPagina.Text();
                        nodPagina.Text = pagina.NuOrden + " - " + pagina.NoOpcion;
                        nodPagina.Tag = pagina;

                        if (pagina.CoEstReg == 1)
                        {
                            nodPagina.ImageKey = "Activo";
                            nodPagina.SelectedImageKey = "Activo";
                        }
                        else
                        {
                            nodPagina.ImageKey = "Inactivo";
                            nodPagina.SelectedImageKey = "Inactivo";
                        }
                        nodPagina.Checked = pagina.CoEstReg2;

                        nodMenu.Nodes.Add(nodPagina);

                    }

                    root.Nodes.Add(nodMenu);

                }

            }
            TrvMenu.Nodes.Add(root);
            TrvMenu.ExpandAll();// .SelectedNode.ExpandAll();


        }

        private void RefreshState(object? sender, EventArgs e)
        {
            BaseModel? model = (BaseModel)sender;
            MenuBusiness bMenu = new();
            bMenu.UpdateState(new MenuModel() { CoMenu = model.Id, CoEstReg = model.CoEstReg });
            "Se actualizo el estado.".Answer();
            GetAll();
        }


        public void Refresh(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAll();
        }

        private void BtnSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

        private void BtnPersonaBusca_Click(object sender, EventArgs e)
        {
            GetAll();
        }

        private void BtnPersonaSale_Click(object sender, EventArgs e)
        {
            this.Hide2();
        }

        private void MnuMenu_Opening(object sender, System.ComponentModel.CancelEventArgs e)
        {
            MnuMenuAdd.Visible = false;
            MnuMenuEdit.Visible = false;
            MnuMenuDelete.Visible = false;
            MnuMenuSeparator.Visible = false;
            MnuPaginaAdd.Visible = false;
            MnuPaginaDelete.Visible = false;
            MnuPaginaEdit.Visible = false;


            ContextMenuStrip cms = (ContextMenuStrip)sender;
            TreeView tr = (TreeView)cms.SourceControl;

            if (tr.SelectedNode == null) return;

            object model = tr.SelectedNode.Tag;
            if (model is ModuloModel)
            {
                MnuMenuAdd.Visible = true;
            }
            else if (model is MenuModel)
            {
                MnuMenuEdit.Visible = true;
                MnuMenuDelete.Visible = true;
                MnuMenuSeparator.Visible = true;
                MnuPaginaAdd.Visible = true;
            }
            else if (model is PaginaModel)
            {
                MnuPaginaDelete.Visible = true;
                MnuPaginaEdit.Visible = true;
            }


        }

        private void MnuMenuAdd_Click(object sender, EventArgs e)
        {

            ToolStripMenuItem myItem = (ToolStripMenuItem)sender;
            ContextMenuStrip cms = (ContextMenuStrip)myItem.Owner;
            TreeView tr = (TreeView)cms.SourceControl;
            ModuloModel modulo = (ModuloModel)tr.SelectedNode.Tag;


            MenuModel model = new();
            model.CoEmpresa = modulo.CoEmpresa;
            model.CoModulo = modulo.CoModulo;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmMenuGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void MnuMenuEdit_Click(object sender, EventArgs e)
        {

            ToolStripMenuItem myItem = (ToolStripMenuItem)sender;
            ContextMenuStrip cms = (ContextMenuStrip)myItem.Owner;
            TreeView tr = (TreeView)cms.SourceControl;
            MenuModel menu = (MenuModel)tr.SelectedNode.Tag;
            menu.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmMenuGetById frm = new(menu);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void MnuMenuDelete_Click(object sender, EventArgs e)
        {
            if ("Esta seguro de eliminar el Menú".Question(MessageBoxButtons.YesNo) == DialogResult.No) { return; }

            ToolStripMenuItem myItem = (ToolStripMenuItem)sender;
            ContextMenuStrip cms = (ContextMenuStrip)myItem.Owner;
            TreeView tr = (TreeView)cms.SourceControl;
            MenuModel menu = (MenuModel)tr.SelectedNode.Tag;

            MenuBusiness bMenu = new();
            bMenu.Delete(menu);
            GetAll();
        }

        private void MnuPaginaAdd_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem myItem = (ToolStripMenuItem)sender;
            ContextMenuStrip cms = (ContextMenuStrip)myItem.Owner;
            TreeView tr = (TreeView)cms.SourceControl;
            MenuModel menu = (MenuModel)tr.SelectedNode.Tag;


            PaginaModel model = new();
            model.CoEmpresa = menu.CoEmpresa;
            model.CoModulo = menu.CoModulo;
            model.CoMenu = menu.CoMenu;
            model.CoArea = menu.CoModulo;
            model.CoEstadoPagina = CoEstadoPagina.Nuevo;

            FrmPaginaGetById frm = new(model);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void MnuPaginaEdit_Click(object sender, EventArgs e)
        {
            ToolStripMenuItem myItem = (ToolStripMenuItem)sender;
            ContextMenuStrip cms = (ContextMenuStrip)myItem.Owner;
            TreeView tr = (TreeView)cms.SourceControl;
            PaginaModel menu = (PaginaModel)tr.SelectedNode.Tag;
            menu.CoEstadoPagina = CoEstadoPagina.Edicion;

            FrmPaginaGetById frm = new(menu);
            frm.RefreshPadre += new EventHandler(Refresh);
            Formu.Show(frm, this.MdiParent);
        }

        private void MnuPaginaDelete_Click(object sender, EventArgs e)
        {
            if ("Esta seguro de eliminar la Página".Question(MessageBoxButtons.YesNo) == DialogResult.No) { return; }

            ToolStripMenuItem myItem = (ToolStripMenuItem)sender;
            ContextMenuStrip cms = (ContextMenuStrip)myItem.Owner;
            TreeView tr = (TreeView)cms.SourceControl;
            PaginaModel menu = (PaginaModel)tr.SelectedNode.Tag;

            PaginaBusiness bPagina = new();
            bPagina.Delete(menu);
            GetAll();
        }

        private void CoModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetAll();
        }
    }
}

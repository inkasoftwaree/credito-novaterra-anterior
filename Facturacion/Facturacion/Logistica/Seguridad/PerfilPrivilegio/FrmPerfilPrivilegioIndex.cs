using Logistica.Helper;

using Mozo.Comun.Helper.Global;
using Mozo.Model;
using Mozo.Model.Seguridad;
using Mozo.SeguridadBusiness;

namespace Logistica.Seguridad.PerfilPrivilegio
{
    public partial class FrmPerfilPrivilegioIndex : Form
    {
        public FrmPerfilPrivilegioIndex()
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

        public void PopulatePerfil()
        {
            PerfilBusiness bPerfil = new();
            List<PerfilModel> lst = bPerfil.GetAllActivo(new PerfilModel() { CoModulo = CoModulo.SelectedValue.Text().Num() }).ToList();
            lst.Insert(0, new PerfilModel() { NoPerfil = ".:Seleccionar:." });
            CoPerfil.DisplayMember = "NoPerfil";
            CoPerfil.ValueMember = "CoPerfil";
            CoPerfil.DataSource = lst;
            CoPerfil.Refresh();
        }
        private void FrmPersonaIndex_Load(object sender, EventArgs e)
        {
            PopulateModulo();
            flLoad = true;
        }

        private void GetAll(int? pageIndex = 0, string? noInputSearch = null)
        {
            if (flLoad == false) return;
            ModuloModel modulo = (ModuloModel)CoModulo.SelectedItem;
            if (modulo.CoModulo == null)
            {
                return;
            }
            PerfilModel perfil = (PerfilModel)CoPerfil.SelectedItem;

            if (perfil.CoPerfil == null)
            {
                return;
            }
            //MzGrid.SettingDvModel<MenuModel> st = new();
            //st.Font = new System.Drawing.Font("Verdana", 10);
            //st.Pagging = true;
            //st.ButtonLst = new List<Button>();
            //st.ShowSearch = false;

            //Button BtnNuevo = new Button();
            //BtnNuevo.Click += Menu_Nuevo_Click;
            //BtnNuevo.Text = "Nuevo";
            //st.ButtonLst.Add(BtnNuevo);

            PerfilPrivilegioBusiness PerfilPrivilegio = new();

            List<MenuModel> lst = PerfilPrivilegio.GetAll(new PerfilModel()
            {
                CoModulo = modulo.CoModulo,
                CoPerfil = perfil.CoPerfil
            }).ToList();

            //st.Source = lst;


            //TreeNode root = new TreeNode("Root Node");
            //foreach (DataRow row in ds.Tables[0].Rows)
            //{
            //    TreeNode NewNode = new TreeNode(row["Name"].ToString());

            //    root.ChildNodes.Add(NewNode);
            //}

            TrvMenu.Nodes.Clear();
            TrvMenu.CheckBoxes = true;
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



                    foreach (PaginaModel pagina in menu.PaginalCol)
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
            this.Success("Se actualizo el estado.");
            GetAll();
        }




        public void Refresh(object? sender, EventArgs e)
        {
            //ProyectoModel? model = sender as ProyectoModel;
            GetAll();
        }

        private void BtnSale_Click(object sender, EventArgs e) =>
            this.Hide2();



        private void BtnPersonaSale_Click(object sender, EventArgs e) =>
            this.Hide2();


        private void CheckAllChildNodes(TreeNode treeNode, bool nodeChecked)
        {
            foreach (TreeNode node in treeNode.Nodes)
            {
                node.Checked = nodeChecked;
                if (node.Nodes.Count > 0)
                {
                    // If the current node has child nodes, call the CheckAllChildsNodes method recursively.
                    this.CheckAllChildNodes(node, nodeChecked);
                }
            }
        }
        private void TrvMenu_AfterCheck(object sender, TreeViewEventArgs e)
        {
            if (e.Action != TreeViewAction.Unknown)
            {
                if (e.Node.Nodes.Count > 0)
                {
                    /* Calls the CheckAllChildNodes method, passing in the current 
                    Checked value of the TreeNode whose checked state changed. */
                    this.CheckAllChildNodes(e.Node, e.Node.Checked);
                }
            }
        }
        private void SaveNodes(TreeNode treeNode)
        {
            PerfilPrivilegioBusiness bPerfilPrivilegio = new();

            //foreach (var item in c.PerfilPrivilegioCol)
            //{
            //    item.CoUsuarioLogin = c.CoUsuarioLogin;
            //    _perfilPrivilegioService.Insert(item);
            //}

            foreach (TreeNode node in treeNode.Nodes)
            {
                object model = node.Tag;
                if (model is PaginaModel)
                {
                    PaginaModel pagina = (PaginaModel)model;
                    if (node.Checked)
                    {

                        PerfilPrivilegioModel? PerfilPrivilegio = new();
                        PerfilPrivilegio.CoModulo = CoModulo.SelectedValue.Text().Num();
                        PerfilPrivilegio.CoMenu = pagina.CoMenu;
                        PerfilPrivilegio.CoPerfil = CoPerfil.SelectedValue.Text().Num();
                        PerfilPrivilegio.CoPagina = pagina.CoPagina;
                        PerfilPrivilegio.CoPaginaPadre = 0;
                        bPerfilPrivilegio.Insert(PerfilPrivilegio);


                    }
                }
                if (node.Nodes.Count > 0)
                {
                    // If the current node has child nodes, call the CheckAllChildsNodes method recursively.
                    this.SaveNodes(node);
                }
            }
        }
        private void BtnMenuGraba_Click(object sender, EventArgs e)
        {
            PerfilPrivilegioBusiness bPerfilPrivilegio = new();

            bPerfilPrivilegio.Delete(new PerfilPrivilegioModel { CoPerfil = CoPerfil.SelectedValue.Text().Num(), CoModulo = CoModulo.SelectedValue.Text().Num() });
            SaveNodes(TrvMenu.TopNode);
            this.Success("Se actualizo el registro.");
            GetAll();
        }

        private void CoModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            PopulatePerfil();
        }

        private void CoPerfil_SelectedIndexChanged(object sender, EventArgs e)
        {
            GetAll();
        }
    }
}

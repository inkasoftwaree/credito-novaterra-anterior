using Mozo.Comun.Helper.Enu;
using Mozo.Comun.Helper.Global;
using Mozo.MaestroBusiness;
using Mozo.Model;
using Mozo.Model.Maestro;
using Mozo.Model.Seguridad;

namespace Logistica.Helper
{
    public static class ControlLoad
    {
        public static void SelVal(this ComboBox cbo, object? value)
        {
            if (value != null)
            {
                cbo.SelectedValue = value;
            }
            else
            {
                if (cbo.DataSource != null)
                {
                    cbo.SelectedIndex = 0;
                }
            }
        }

        public static void Hide2(this Form frm)
        {
            frm.Hide();
            frm.Dispose();
        }

        //public static void showError(this string text) => MessageBox.Show(text, "¡Error!", MessageBoxButtons.OK, MessageBoxIcon.Error);
        //public static DialogResult showInformation(this string text, MessageBoxButtons btn = MessageBoxButtons.OK)
        //{
        //    return MessageBox.Show(text, "Información", btn, MessageBoxIcon.Information);
        //}

        private static void ToastTopLeft(this Form frm, string text, int IdIcono)
        {
            FrmToasts toast = new(IdIcono);
            toast.Content = text;

            toast.StartPosition = FormStartPosition.Manual;
            toast.MdiParent = frm.MdiParent;


            toast.Width = 220;
            toast.Height = 120;




            toast.Left = 10;
            toast.Top = 5;

            toast.Show();
        }


        private static void ToastCenter(this Form frm, string text, int IdIcono)
        {
            FrmToasts toast = new(IdIcono);
            toast.Content = text;

            toast.StartPosition = FormStartPosition.Manual;
            toast.MdiParent = frm.MdiParent;


            toast.Width = 250;
            toast.Height = 120;

            //this.Left = Screen.PrimaryScreen.WorkingArea.Width - Width - 20;
            //this.Top = Screen.PrimaryScreen.WorkingArea.Height - Width - 20;


            toast.Left = Screen.PrimaryScreen.WorkingArea.Width / 2;
            toast.Top = Screen.PrimaryScreen.WorkingArea.Height / 2;

            toast.Show();
        }

        public static void Success(this Form frm, string text = "Exito") => ToastTopLeft(frm, text, 1);
        public static void Warning(this Form frm, string text = "Advertencia") => ToastTopLeft(frm, text, 2);
        public static void Info(this Form frm, string text = "Información", bool center = false)
        {
            if (!center)
                ToastTopLeft(frm, text, 3);
            else
                ToastCenter(frm, text, 3);

        }
        public static void Danger(this Form frm, string text = "Peligro") => ToastTopLeft(frm, text, 4);




        public static DialogResult Question(this string text, MessageBoxButtons btn = MessageBoxButtons.OK) => MessageBox.Show(text, "¿Pregunta?", btn, MessageBoxIcon.Question);
        public static DialogResult Answer(this string text, MessageBoxButtons btn = MessageBoxButtons.OK) => MessageBox.Show(text, "¡Atención!", btn, MessageBoxIcon.Information);


        private static ToolTip toolTip1 = new();
        private static void CboTipoGeneral_DropDownClosed(object sender, EventArgs e)
        {
            ComboBox comboBox1 = (ComboBox)sender;
            toolTip1.Hide(comboBox1);
        }
        private static void CboTipoGeneral_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox comboBox1 = (ComboBox)sender;
            if (e.Index < 0) { return; }
            //string text = comboBox1.GetItemText(comboBox1.Items[e.Index]);
            TipoGeneralModel? model = comboBox1.Items[e.Index] as TipoGeneralModel;
            e.DrawBackground();
            using (SolidBrush br = new SolidBrush(e.ForeColor))
            { e.Graphics.DrawString(model.NoSigla, e.Font, br, e.Bounds); }
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            { toolTip1.Show(model.NoTipo, comboBox1, e.Bounds.Right, e.Bounds.Bottom); }
            e.DrawFocusRectangle();
        }


        private static void CboTipo_DropDownClosed(object sender, EventArgs e)
        {
            ComboBox comboBox1 = (ComboBox)sender;
            toolTip1.Hide(comboBox1);
        }

        private static void CboTipo_DrawItem(object sender, DrawItemEventArgs e)
        {
            ComboBox comboBox1 = (ComboBox)sender;
            if (e.Index < 0) { return; }
            //string text = comboBox1.GetItemText(comboBox1.Items[e.Index]);
            TipoModel? model = comboBox1.Items[e.Index] as TipoModel;
            e.DrawBackground();
            using (SolidBrush br = new SolidBrush(e.ForeColor))
            { e.Graphics.DrawString(model.NoSigla, e.Font, br, e.Bounds); }
            if ((e.State & DrawItemState.Selected) == DrawItemState.Selected)
            { toolTip1.Show(model.NoTipo, comboBox1, e.Bounds.Right, e.Bounds.Bottom); }
            e.DrawFocusRectangle();
        }

        //public static List<TipoGeneralModel> GetAllTipoGeneral(int coGrupo)
        //{
        //    TipoGeneralBusiness tipoBusiness = new();
        //    List<TipoGeneralModel> lst = tipoBusiness.GetAllActivo(new TipoGeneralModel() { CoGrupo = coGrupo }).ToList();
        //    lst = lst.OrderBy(x => x.NuOrden).ToList();
        //    return lst;
        //}

        public static void CboTipoGeneral(ComboBox cbo, int coGrupo, string? txMessage = null, bool flDefault = true, bool flSigla = false, int[]? arrDelete = null)
        {
            TipoGeneralBusiness tipoBusiness = new();
            List<TipoGeneralModel> lst = tipoBusiness.GetAllActivo(new TipoGeneralModel() { CoGrupo = coGrupo }).ToList();

            if (arrDelete != null)
            {
                foreach (int i in arrDelete)
                {
                    lst.RemoveAll(x => x.CoTipo == i);
                }
            }

            lst = lst.OrderBy(x => x.NuOrden).ToList();
            if (txMessage.NoNulo())
            {
                TipoGeneralModel itemSelect = new() { NoTipo = txMessage };
                lst.Insert(0, itemSelect);
                //lst.Insert(0, new TipoGeneralModel() { NoTipo = txMessage });
            }
            TipoGeneralModel? Default = null;
            if (flDefault)
            {
                Default = lst.FirstOrDefault(x => x.FlDefault == 1);
            }
            if (flSigla == false)
            {
                cbo.DisplayMember = "NoTipo";
            }
            else
            {
                cbo.DisplayMember = "NoSigla";

                cbo.DrawMode = DrawMode.OwnerDrawFixed;
                cbo.DrawItem += CboTipoGeneral_DrawItem;
                cbo.DropDownClosed += CboTipoGeneral_DropDownClosed;
            }

            cbo.ValueMember = "CoTipo";
            cbo.DataSource = lst;
            if (Default != null && flDefault == true)
            {
                cbo.SelectedValue = Default.CoTipo;
            }
            cbo.Refresh();
        }

        public static void CboTipo(ComboBox cbo, TipoSeleccionModel? TipoSeleccion, string? txMessage = null, bool flDefault = true, bool flSigla = false)
        {
            TipoSeleccion.CoEmpresa = GlobalWin.Credential.CoEmpresa;
            TipoBusiness loteBusiness = new();
            List<TipoModel> lst = loteBusiness.GetAllActivo(new TipoModel(TipoSeleccion)).ToList();
            lst = lst.OrderBy(x => x.NuOrden).ToList();
            if (txMessage.NoNulo())
            {
                lst.Insert(0, new TipoModel() { NoTipo = txMessage, NoSigla = txMessage });
                //lst.Insert(0, new TipoModel() { NoTipo = txMessage });
            }
            cbo.DataSource = null;

            TipoModel Default = null;
            if (flDefault)
            {
                Default = lst.FirstOrDefault(x => x.FlDefault == 1);
            }
            if (flSigla == false)
            {
                cbo.DisplayMember = "NoTipo";
            }
            else
            {
                cbo.DisplayMember = "NoSigla";

                cbo.DrawMode = DrawMode.OwnerDrawFixed;
                cbo.DrawItem += CboTipo_DrawItem;
                cbo.DropDownClosed += CboTipo_DropDownClosed;
            }
            cbo.ValueMember = "CoTipo";
            cbo.DataSource = lst;
            if (Default != null && flDefault == true)
            {
                cbo.SelectedValue = Default.CoTipo;
            }
            cbo.Refresh();
        }

        public static void CboUbigeo(ComboBox cboDepartamento,
            ComboBox cboProvincia,
            ComboBox cboDistrito,
            string? CoDepartamento = null,
            string? CoProvincia = null,
            string? CoDistrito = null)
        {

            UbigeoModel SelectDepatamento = new() { NoDepartamento = ".:Seleccionar:.", CoDepartamento = "00" };
            UbigeoModel SelectProvincia = new() { NoProvincia = ".:Seleccionar:.", CoProvincia = "00" };
            UbigeoModel SelectDistrito = new() { NoDistrito = ".:Seleccionar:.", CoDistrito = "00" };
            List<UbigeoModel> lstDepartamento = new();
            List<UbigeoModel> lstProvincia = new();
            List<UbigeoModel> lstDistrito = new();

            UbigeoBusiness bUbigeo = new();
            lstDepartamento = bUbigeo.GetAllDepartamento(new UbigeoModel()).ToList();
            lstDepartamento = lstDepartamento.OrderBy(x => x.CoDepartamento).ToList();
            lstDepartamento.Insert(0, SelectDepatamento);

            cboDepartamento.DisplayMember = "NoDepartamento";
            cboDepartamento.ValueMember = "CoDepartamento";
            cboDepartamento.DataSource = lstDepartamento;
            if (CoDepartamento != null)
            {
                cboDepartamento.SelectedValue = CoDepartamento;
            }
            cboDepartamento.Refresh();

            cboDepartamento.SelectedIndexChanged -= new EventHandler(CoDepartamento_SelectedIndexChanged);
            cboDepartamento.SelectedIndexChanged += new EventHandler(CoDepartamento_SelectedIndexChanged);

            if (CoProvincia != null)
            {
                lstProvincia = bUbigeo.GetAllProvincia(new UbigeoModel() { CoDepartamento = CoDepartamento }).ToList();
                lstProvincia = lstProvincia.OrderBy(x => x.CoProvincia).ToList();
                lstProvincia.Insert(0, SelectProvincia);
            }
            else
            {
                lstProvincia.Insert(0, SelectProvincia);
            }

            cboProvincia.DisplayMember = "NoProvincia";
            cboProvincia.ValueMember = "CoProvincia";
            cboProvincia.DataSource = lstProvincia;
            if (CoProvincia != null) cboProvincia.SelectedValue = CoProvincia;

            cboProvincia.Refresh();


            if (CoDistrito != null)
            {
                lstDistrito = bUbigeo.GetAllDistrito(new UbigeoModel() { CoDepartamento = CoDepartamento, CoProvincia = CoProvincia }).ToList();
                lstDistrito = lstDistrito.OrderBy(x => x.CoDistrito).ToList();
                lstDistrito.Insert(0, SelectDistrito);
            }
            else
            {
                lstDistrito.Insert(0, SelectDistrito);
            }
            cboDistrito.DisplayMember = "NoDistrito";
            cboDistrito.ValueMember = "CoDistrito";
            cboDistrito.DataSource = lstDistrito;
            if (CoDistrito != null) cboDistrito.SelectedValue = CoDistrito;
            cboDistrito.Refresh();

            cboProvincia.SelectedIndexChanged -= new EventHandler(CoProvincia_SelectedIndexChanged);
            cboProvincia.SelectedIndexChanged += new EventHandler(CoProvincia_SelectedIndexChanged);

        }


        private static void CoDepartamento_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox CoDepartamento = (ComboBox)sender;
            Control? ctrlContainer = CoDepartamento.Parent;
            Control? ctrProvincia = ctrlContainer?.Controls.Find("CoProvincia", true).FirstOrDefault();

            if (ctrProvincia != null)
            {
                ComboBox CoProvincia = (ComboBox)ctrProvincia;
                UbigeoModel SelectProvincia = new() { NoProvincia = ".:Seleccionar:.", CoProvincia = "00" };

                UbigeoBusiness bUbigeo = new();
                List<UbigeoModel> lst = bUbigeo.GetAllProvincia(new UbigeoModel() { CoDepartamento = CoDepartamento.SelectedValue.Text() }).ToList();
                lst = lst.OrderBy(x => x.CoProvincia).ToList();
                lst.Insert(0, SelectProvincia);

                CoProvincia.DisplayMember = "NoProvincia";
                CoProvincia.ValueMember = "CoProvincia";
                CoProvincia.DataSource = lst;
                CoProvincia.Refresh();
            }



        }

        private static void CoProvincia_SelectedIndexChanged(object sender, EventArgs e)
        {
            ComboBox CoProvincia = (ComboBox)sender;
            Control? ctrlContainer = CoProvincia.Parent;
            Control? ctrDepartamento = ctrlContainer?.Controls.Find("CoDepartamento", true).FirstOrDefault();
            Control? ctrDistrito = ctrlContainer?.Controls.Find("CoDistrito", true).FirstOrDefault();

            if (ctrDepartamento != null & ctrDistrito != null)
            {
                ComboBox CoDepartamento = (ComboBox)ctrDepartamento;
                ComboBox CoDistrito = (ComboBox)ctrDistrito;

                UbigeoModel SelectDistrito = new() { NoDistrito = ".:Seleccionar:.", CoDistrito = "00" };

                UbigeoBusiness bUbigeo = new();
                List<UbigeoModel> lst = bUbigeo.GetAllDistrito(new UbigeoModel() { CoDepartamento = CoDepartamento.SelectedValue.Text(), CoProvincia = CoProvincia.SelectedValue.Text() }).ToList();
                lst = lst.OrderBy(x => x.CoDistrito).ToList();
                lst.Insert(0, SelectDistrito);

                CoDistrito.DisplayMember = "NoDistrito";
                CoDistrito.ValueMember = "CoDistrito";
                CoDistrito.DataSource = lst;
                CoDistrito.Refresh();
            }


        }


        public static void Nulo(this DataGridViewImageCell button)
        {
            button.Value = Properties.Resources.Nulo;
            button.Tag = "EventNull";
        }

        public static void Blank(this DataGridViewImageCell button)
        {
            button.Value = EmptyImage();
            button.Tag = "EventNull";
        }
        private static Image EmptyImage()
        {
            try
            {
                Bitmap EmptyPic = new Bitmap(1, 1);
                EmptyPic.SetPixel(0, 0, System.Drawing.Color.Transparent);
                return EmptyPic;
            }
            catch (Exception ex)
            {
                return null;
            }
        }

    }
}

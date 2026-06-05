namespace Logistica.Seguridad.Menu
{
    partial class FrmMenuIndex
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            groupBox1 = new GroupBox();
            BtnMenuSale = new Button();
            Criterio = new GroupBox();
            label1 = new Label();
            CoModulo = new ComboBox();
            TrvMenu = new TreeView();
            MnuMenuEdit = new ToolStripMenuItem();
            MnuMenuDelete = new ToolStripMenuItem();
            MnuMenuSeparator = new ToolStripSeparator();
            MnuPaginaAdd = new ToolStripMenuItem();
            MnuMenu = new ContextMenuStrip(components);
            MnuMenuAdd = new ToolStripMenuItem();
            MnuPaginaEdit = new ToolStripMenuItem();
            MnuPaginaDelete = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            Criterio.SuspendLayout();
            MnuMenu.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnMenuSale);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(956, 0);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(115, 486);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnMenuSale
            // 
            BtnMenuSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnMenuSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnMenuSale.Location = new Point(7, 446);
            BtnMenuSale.Margin = new Padding(5);
            BtnMenuSale.Name = "BtnMenuSale";
            BtnMenuSale.Size = new Size(100, 30);
            BtnMenuSale.TabIndex = 8;
            BtnMenuSale.Text = "Salir";
            BtnMenuSale.UseVisualStyleBackColor = true;
            BtnMenuSale.Click += BtnPersonaSale_Click;
            // 
            // Criterio
            // 
            Criterio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Criterio.Controls.Add(label1);
            Criterio.Controls.Add(CoModulo);
            Criterio.Location = new Point(0, 0);
            Criterio.Name = "Criterio";
            Criterio.Size = new Size(950, 70);
            Criterio.TabIndex = 8;
            Criterio.TabStop = false;
            Criterio.Text = "Criterio";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 30);
            label1.Name = "label1";
            label1.Size = new Size(69, 18);
            label1.TabIndex = 1;
            label1.Text = "Módulo:";
            // 
            // CoModulo
            // 
            CoModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoModulo.FormattingEnabled = true;
            CoModulo.Location = new Point(80, 30);
            CoModulo.Name = "CoModulo";
            CoModulo.Size = new Size(300, 26);
            CoModulo.TabIndex = 0;
            CoModulo.SelectedIndexChanged += CoModulo_SelectedIndexChanged;
            // 
            // TrvMenu
            // 
            TrvMenu.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TrvMenu.Location = new Point(0, 70);
            TrvMenu.Name = "TrvMenu";
            TrvMenu.Size = new Size(950, 415);
            TrvMenu.TabIndex = 9;
            // 
            // MnuMenuEdit
            // 
            MnuMenuEdit.Name = "MnuMenuEdit";
            MnuMenuEdit.Size = new Size(175, 22);
            MnuMenuEdit.Text = "Editar";
            MnuMenuEdit.Click += MnuMenuEdit_Click;
            // 
            // MnuMenuDelete
            // 
            MnuMenuDelete.Name = "MnuMenuDelete";
            MnuMenuDelete.Size = new Size(175, 22);
            MnuMenuDelete.Text = "Eliminar";
            MnuMenuDelete.Click += MnuMenuDelete_Click;
            // 
            // MnuMenuSeparator
            // 
            MnuMenuSeparator.Name = "MnuMenuSeparator";
            MnuMenuSeparator.Size = new Size(172, 6);
            // 
            // MnuPaginaAdd
            // 
            MnuPaginaAdd.Name = "MnuPaginaAdd";
            MnuPaginaAdd.Size = new Size(175, 22);
            MnuPaginaAdd.Text = "Añadir Pagina";
            MnuPaginaAdd.Click += MnuPaginaAdd_Click;
            // 
            // MnuMenu
            // 
            MnuMenu.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            MnuMenu.Items.AddRange(new ToolStripItem[] { MnuMenuAdd, MnuMenuEdit, MnuMenuDelete, MnuMenuSeparator, MnuPaginaAdd, MnuPaginaEdit, MnuPaginaDelete });
            MnuMenu.Name = "MnuMenu";
            MnuMenu.Size = new Size(176, 142);
            MnuMenu.Opening += MnuMenu_Opening;
            // 
            // MnuMenuAdd
            // 
            MnuMenuAdd.Name = "MnuMenuAdd";
            MnuMenuAdd.Size = new Size(175, 22);
            MnuMenuAdd.Text = "Añadir Menú";
            MnuMenuAdd.Click += MnuMenuAdd_Click;
            // 
            // MnuPaginaEdit
            // 
            MnuPaginaEdit.Name = "MnuPaginaEdit";
            MnuPaginaEdit.Size = new Size(175, 22);
            MnuPaginaEdit.Text = "Editar";
            MnuPaginaEdit.Click += MnuPaginaEdit_Click;
            // 
            // MnuPaginaDelete
            // 
            MnuPaginaDelete.Name = "MnuPaginaDelete";
            MnuPaginaDelete.Size = new Size(175, 22);
            MnuPaginaDelete.Text = "Eliminar";
            MnuPaginaDelete.Click += MnuPaginaDelete_Click;
            // 
            // FrmMenuIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1071, 486);
            Controls.Add(TrvMenu);
            Controls.Add(Criterio);
            Controls.Add(groupBox1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmMenuIndex";
            Text = "Menus";
            Load += FrmPersonaIndex_Load;
            groupBox1.ResumeLayout(false);
            Criterio.ResumeLayout(false);
            Criterio.PerformLayout();
            MnuMenu.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Button BtnMenuSale;
        private GroupBox Criterio;
        private Label label1;
        private ComboBox CoModulo;
        private Mozo.Control.MzGrid GrdMenu;
        private TreeView TrvMenu;
        private ToolStripMenuItem MnuMenuEdit;
        private ToolStripMenuItem MnuMenuDelete;
        private ToolStripSeparator MnuMenuSeparator;
        private ToolStripMenuItem MnuPaginaAdd;
        private ContextMenuStrip MnuMenu;
        private ToolStripMenuItem MnuMenuAdd;
        private ToolStripMenuItem MnuPaginaDelete;
        private ToolStripMenuItem MnuPaginaEdit;
    }
}
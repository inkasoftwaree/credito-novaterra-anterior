namespace Logistica.Seguridad.PerfilPrivilegio
{
    partial class FrmPerfilPrivilegioIndex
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
            groupBox1 = new GroupBox();
            BtnPrivilegioGraba = new Button();
            BtnPrivilegioSale = new Button();
            Criterio = new GroupBox();
            label2 = new Label();
            CoPerfil = new ComboBox();
            label1 = new Label();
            CoModulo = new ComboBox();
            TrvMenu = new TreeView();
            groupBox1.SuspendLayout();
            Criterio.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnPrivilegioGraba);
            groupBox1.Controls.Add(BtnPrivilegioSale);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(956, 0);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(115, 486);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnPrivilegioGraba
            // 
            BtnPrivilegioGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnPrivilegioGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnPrivilegioGraba.Location = new Point(7, 30);
            BtnPrivilegioGraba.Margin = new Padding(0);
            BtnPrivilegioGraba.Name = "BtnPrivilegioGraba";
            BtnPrivilegioGraba.Size = new Size(100, 30);
            BtnPrivilegioGraba.TabIndex = 74;
            BtnPrivilegioGraba.Text = "Graba";
            BtnPrivilegioGraba.UseVisualStyleBackColor = true;
            BtnPrivilegioGraba.Click += BtnMenuGraba_Click;
            // 
            // BtnPrivilegioSale
            // 
            BtnPrivilegioSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnPrivilegioSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnPrivilegioSale.Location = new Point(7, 446);
            BtnPrivilegioSale.Margin = new Padding(5);
            BtnPrivilegioSale.Name = "BtnPrivilegioSale";
            BtnPrivilegioSale.Size = new Size(100, 30);
            BtnPrivilegioSale.TabIndex = 8;
            BtnPrivilegioSale.Text = "Salir";
            BtnPrivilegioSale.UseVisualStyleBackColor = true;
            BtnPrivilegioSale.Click += BtnPersonaSale_Click;
            // 
            // Criterio
            // 
            Criterio.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            Criterio.Controls.Add(label2);
            Criterio.Controls.Add(CoPerfil);
            Criterio.Controls.Add(label1);
            Criterio.Controls.Add(CoModulo);
            Criterio.Location = new Point(0, 0);
            Criterio.Name = "Criterio";
            Criterio.Size = new Size(950, 70);
            Criterio.TabIndex = 8;
            Criterio.TabStop = false;
            Criterio.Text = "Criterio";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(390, 30);
            label2.Name = "label2";
            label2.Size = new Size(43, 18);
            label2.TabIndex = 3;
            label2.Text = "Perfil";
            // 
            // CoPerfil
            // 
            CoPerfil.DropDownStyle = ComboBoxStyle.DropDownList;
            CoPerfil.FormattingEnabled = true;
            CoPerfil.Location = new Point(460, 30);
            CoPerfil.Name = "CoPerfil";
            CoPerfil.Size = new Size(300, 26);
            CoPerfil.TabIndex = 2;
            CoPerfil.SelectedIndexChanged += CoPerfil_SelectedIndexChanged;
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
            TrvMenu.AfterCheck += TrvMenu_AfterCheck;
            // 
            // FrmPerfilPrivilegioIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1071, 486);
            Controls.Add(TrvMenu);
            Controls.Add(Criterio);
            Controls.Add(groupBox1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPerfilPrivilegioIndex";
            Text = "Privilegios";
            Load += FrmPersonaIndex_Load;
            groupBox1.ResumeLayout(false);
            Criterio.ResumeLayout(false);
            Criterio.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Button BtnPrivilegioSale;
        private GroupBox Criterio;
        private Label label1;
        private ComboBox CoModulo;
        private Mozo.Control.MzGrid GrdMenu;
        private TreeView TrvMenu;
        private Button BtnPrivilegioGraba;
        private Label label2;
        private ComboBox CoPerfil;
    }
}
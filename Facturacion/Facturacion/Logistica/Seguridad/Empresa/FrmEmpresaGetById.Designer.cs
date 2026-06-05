namespace Logistica.Seguridad.Empresa
{
    partial class FrmEmpresaGetById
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
            TabEmpresaModulo = new TabPage();
            GrdModulo = new Mozo.Control.MzGrid();
            groupBox6 = new GroupBox();
            BtnTelCorSale = new Button();
            TabEmpresaDatoPrinccipal = new TabPage();
            groupBox1 = new GroupBox();
            NoEmpresa = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            NoEmpresaCorto = new TextBox();
            NuDocumento = new TextBox();
            groupBox4 = new GroupBox();
            BtnEmpresaGraba = new Button();
            Empresa = new Button();
            groupBox2 = new GroupBox();
            label8 = new Label();
            CoDepartamento = new ComboBox();
            label9 = new Label();
            NoDireccion = new TextBox();
            CoProvincia = new ComboBox();
            label10 = new Label();
            CoDistrito = new ComboBox();
            TabEmpresa = new TabControl();
            MnuPersonaDescendiente = new ContextMenuStrip(components);
            BtnEmpresaModuloSale = new Button();
            TabEmpresaModulo.SuspendLayout();
            groupBox6.SuspendLayout();
            TabEmpresaDatoPrinccipal.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox2.SuspendLayout();
            TabEmpresa.SuspendLayout();
            SuspendLayout();
            // 
            // TabEmpresaModulo
            // 
            TabEmpresaModulo.Controls.Add(GrdModulo);
            TabEmpresaModulo.Controls.Add(groupBox6);
            TabEmpresaModulo.Location = new Point(4, 27);
            TabEmpresaModulo.Name = "TabEmpresaModulo";
            TabEmpresaModulo.Padding = new Padding(3);
            TabEmpresaModulo.Size = new Size(619, 540);
            TabEmpresaModulo.TabIndex = 1;
            TabEmpresaModulo.Text = "Módulos";
            TabEmpresaModulo.UseVisualStyleBackColor = true;
            // 
            // GrdModulo
            // 
            GrdModulo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdModulo.Location = new Point(0, 0);
            GrdModulo.Margin = new Padding(0);
            GrdModulo.Name = "GrdModulo";
            GrdModulo.Size = new Size(500, 537);
            GrdModulo.TabIndex = 36;
            // 
            // groupBox6
            // 
            groupBox6.Controls.Add(BtnEmpresaModuloSale);
            groupBox6.Controls.Add(BtnTelCorSale);
            groupBox6.Dock = DockStyle.Right;
            groupBox6.Location = new Point(501, 3);
            groupBox6.Name = "groupBox6";
            groupBox6.Size = new Size(115, 534);
            groupBox6.TabIndex = 35;
            groupBox6.TabStop = false;
            groupBox6.Text = "Opciones";
            // 
            // BtnTelCorSale
            // 
            BtnTelCorSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnTelCorSale.Location = new Point(9, 498);
            BtnTelCorSale.Name = "BtnTelCorSale";
            BtnTelCorSale.Size = new Size(100, 30);
            BtnTelCorSale.TabIndex = 6;
            BtnTelCorSale.Text = "Salir";
            BtnTelCorSale.UseVisualStyleBackColor = true;
            BtnTelCorSale.Click += BtnTelCorSale_Click;
            // 
            // TabEmpresaDatoPrinccipal
            // 
            TabEmpresaDatoPrinccipal.Controls.Add(groupBox1);
            TabEmpresaDatoPrinccipal.Controls.Add(groupBox4);
            TabEmpresaDatoPrinccipal.Controls.Add(groupBox2);
            TabEmpresaDatoPrinccipal.Location = new Point(4, 27);
            TabEmpresaDatoPrinccipal.Name = "TabEmpresaDatoPrinccipal";
            TabEmpresaDatoPrinccipal.Padding = new Padding(3);
            TabEmpresaDatoPrinccipal.Size = new Size(619, 540);
            TabEmpresaDatoPrinccipal.TabIndex = 0;
            TabEmpresaDatoPrinccipal.Text = "Datos Principales";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(NoEmpresa);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(NoEmpresaCorto);
            groupBox1.Controls.Add(NuDocumento);
            groupBox1.Location = new Point(0, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(490, 150);
            groupBox1.TabIndex = 25;
            groupBox1.TabStop = false;
            groupBox1.Text = "Datos principales:";
            // 
            // NoEmpresa
            // 
            NoEmpresa.Location = new Point(120, 30);
            NoEmpresa.MaxLength = 150;
            NoEmpresa.Name = "NoEmpresa";
            NoEmpresa.Size = new Size(360, 26);
            NoEmpresa.TabIndex = 18;
            NoEmpresa.Tag = "Ingrese Nombre";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 30);
            label1.Name = "label1";
            label1.Size = new Size(65, 18);
            label1.TabIndex = 0;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(10, 70);
            label2.Name = "label2";
            label2.Size = new Size(103, 18);
            label2.TabIndex = 1;
            label2.Text = "Nombre corto:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(10, 110);
            label3.Name = "label3";
            label3.Size = new Size(88, 18);
            label3.TabIndex = 2;
            label3.Text = "Documento:";
            // 
            // NoEmpresaCorto
            // 
            NoEmpresaCorto.Location = new Point(120, 70);
            NoEmpresaCorto.MaxLength = 80;
            NoEmpresaCorto.Name = "NoEmpresaCorto";
            NoEmpresaCorto.Size = new Size(140, 26);
            NoEmpresaCorto.TabIndex = 6;
            NoEmpresaCorto.Tag = "Ingrese Nombre";
            // 
            // NuDocumento
            // 
            NuDocumento.Location = new Point(120, 110);
            NuDocumento.MaxLength = 11;
            NuDocumento.Name = "NuDocumento";
            NuDocumento.Size = new Size(140, 26);
            NuDocumento.TabIndex = 7;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnEmpresaGraba);
            groupBox4.Controls.Add(Empresa);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Location = new Point(501, 3);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(115, 534);
            groupBox4.TabIndex = 28;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnEmpresaGraba
            // 
            BtnEmpresaGraba.Location = new Point(9, 25);
            BtnEmpresaGraba.Name = "BtnEmpresaGraba";
            BtnEmpresaGraba.Size = new Size(100, 30);
            BtnEmpresaGraba.TabIndex = 7;
            BtnEmpresaGraba.Text = "Grabar";
            BtnEmpresaGraba.UseVisualStyleBackColor = true;
            BtnEmpresaGraba.Click += BtnPersonaGraba_Click;
            // 
            // Empresa
            // 
            Empresa.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            Empresa.Location = new Point(6, 491);
            Empresa.Name = "Empresa";
            Empresa.Size = new Size(100, 30);
            Empresa.TabIndex = 6;
            Empresa.Text = "Salir";
            Empresa.UseVisualStyleBackColor = true;
            Empresa.Click += BtnSale_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(CoDepartamento);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(NoDireccion);
            groupBox2.Controls.Add(CoProvincia);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(CoDistrito);
            groupBox2.Location = new Point(0, 160);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(490, 180);
            groupBox2.TabIndex = 26;
            groupBox2.TabStop = false;
            groupBox2.Text = "Dirección:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(10, 80);
            label8.Name = "label8";
            label8.Size = new Size(107, 18);
            label8.TabIndex = 15;
            label8.Text = "Departamento:";
            // 
            // CoDepartamento
            // 
            CoDepartamento.DropDownStyle = ComboBoxStyle.DropDownList;
            CoDepartamento.FormattingEnabled = true;
            CoDepartamento.Location = new Point(10, 100);
            CoDepartamento.Name = "CoDepartamento";
            CoDepartamento.Size = new Size(140, 26);
            CoDepartamento.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(160, 80);
            label9.Name = "label9";
            label9.Size = new Size(69, 18);
            label9.TabIndex = 17;
            label9.Text = "Provincia:";
            // 
            // NoDireccion
            // 
            NoDireccion.Location = new Point(10, 22);
            NoDireccion.MaxLength = 300;
            NoDireccion.Multiline = true;
            NoDireccion.Name = "NoDireccion";
            NoDireccion.Size = new Size(470, 50);
            NoDireccion.TabIndex = 22;
            // 
            // CoProvincia
            // 
            CoProvincia.DropDownStyle = ComboBoxStyle.DropDownList;
            CoProvincia.FormattingEnabled = true;
            CoProvincia.Location = new Point(160, 100);
            CoProvincia.Name = "CoProvincia";
            CoProvincia.Size = new Size(140, 26);
            CoProvincia.TabIndex = 18;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(310, 80);
            label10.Name = "label10";
            label10.Size = new Size(57, 18);
            label10.TabIndex = 19;
            label10.Text = "Distrito:";
            // 
            // CoDistrito
            // 
            CoDistrito.DropDownStyle = ComboBoxStyle.DropDownList;
            CoDistrito.FormattingEnabled = true;
            CoDistrito.Location = new Point(310, 100);
            CoDistrito.Name = "CoDistrito";
            CoDistrito.Size = new Size(170, 26);
            CoDistrito.TabIndex = 20;
            // 
            // TabEmpresa
            // 
            TabEmpresa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TabEmpresa.Controls.Add(TabEmpresaDatoPrinccipal);
            TabEmpresa.Controls.Add(TabEmpresaModulo);
            TabEmpresa.Location = new Point(0, 0);
            TabEmpresa.Name = "TabEmpresa";
            TabEmpresa.SelectedIndex = 0;
            TabEmpresa.Size = new Size(627, 571);
            TabEmpresa.TabIndex = 29;
            TabEmpresa.SelectedIndexChanged += TabPersona_SelectedIndexChanged;
            // 
            // MnuPersonaDescendiente
            // 
            MnuPersonaDescendiente.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            MnuPersonaDescendiente.Name = "MnuPersonaDescendiente";
            MnuPersonaDescendiente.Size = new Size(61, 4);
            // 
            // BtnEmpresaModuloSale
            // 
            BtnEmpresaModuloSale.Location = new Point(10, 30);
            BtnEmpresaModuloSale.Name = "BtnEmpresaModuloSale";
            BtnEmpresaModuloSale.Size = new Size(100, 30);
            BtnEmpresaModuloSale.TabIndex = 8;
            BtnEmpresaModuloSale.Text = "Grabar";
            BtnEmpresaModuloSale.UseVisualStyleBackColor = true;
            BtnEmpresaModuloSale.Click += BtnEmpresaModuloSale_Click;
            // 
            // FrmEmpresaGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(627, 571);
            Controls.Add(TabEmpresa);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmEmpresaGetById";
            Text = "Persona";
            Load += FrmPersonaGetById_Load;
            TabEmpresaModulo.ResumeLayout(false);
            groupBox6.ResumeLayout(false);
            TabEmpresaDatoPrinccipal.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            TabEmpresa.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage TabEmpresaModulo;
        private TabPage TabEmpresaDatoPrinccipal;
        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox NoEmpresaCorto;
        private TextBox NuDocumento;
        private GroupBox groupBox4;
        private Button BtnEmpresaGraba;
        private Button Empresa;
        private GroupBox groupBox2;
        private Label label8;
        private ComboBox CoDepartamento;
        private Label label9;
        private TextBox NoDireccion;
        private ComboBox CoProvincia;
        private Label label10;
        private ComboBox CoDistrito;
        private TabControl TabEmpresa;
        private GroupBox groupBox6;
        private Button BtnTelCorSale;
        private ContextMenuStrip MnuPersonaDescendiente;
        private TextBox NoEmpresa;
        private Mozo.Control.MzGrid GrdModulo;
        private Button BtnEmpresaModuloSale;
    }
}
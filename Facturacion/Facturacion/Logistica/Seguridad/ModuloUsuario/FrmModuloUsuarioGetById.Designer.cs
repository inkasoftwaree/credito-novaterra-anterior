namespace Logistica.Seguridad.ModuloUsuario
{
    partial class FrmModuloUsuarioGetById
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
            CoModulo = new ComboBox();
            CoPerfil = new ComboBox();
            FeExpiracion = new DateTimePicker();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            groupBox4 = new GroupBox();
            BtnModuloUsuarioGraba = new Button();
            BtnModuloUsuarioSale = new Button();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // CoModulo
            // 
            CoModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoModulo.FormattingEnabled = true;
            CoModulo.Location = new Point(164, 9);
            CoModulo.Name = "CoModulo";
            CoModulo.Size = new Size(300, 26);
            CoModulo.TabIndex = 0;
            CoModulo.SelectedIndexChanged += CoModulo_SelectedIndexChanged;
            // 
            // CoPerfil
            // 
            CoPerfil.DropDownStyle = ComboBoxStyle.DropDownList;
            CoPerfil.FormattingEnabled = true;
            CoPerfil.Location = new Point(164, 50);
            CoPerfil.Name = "CoPerfil";
            CoPerfil.Size = new Size(300, 26);
            CoPerfil.TabIndex = 1;
            // 
            // FeExpiracion
            // 
            FeExpiracion.Location = new Point(164, 96);
            FeExpiracion.Name = "FeExpiracion";
            FeExpiracion.Size = new Size(120, 26);
            FeExpiracion.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(69, 18);
            label1.TabIndex = 3;
            label1.Text = "Módulo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 96);
            label2.Name = "label2";
            label2.Size = new Size(139, 18);
            label2.TabIndex = 4;
            label2.Text = "Fecha Expiración:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 50);
            label3.Name = "label3";
            label3.Size = new Size(50, 18);
            label3.TabIndex = 5;
            label3.Text = "Perfil:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnModuloUsuarioGraba);
            groupBox4.Controls.Add(BtnModuloUsuarioSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(538, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 140);
            groupBox4.TabIndex = 131;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnModuloUsuarioGraba
            // 
            BtnModuloUsuarioGraba.ImageAlign = ContentAlignment.MiddleLeft;
            BtnModuloUsuarioGraba.Location = new Point(8, 24);
            BtnModuloUsuarioGraba.Margin = new Padding(0);
            BtnModuloUsuarioGraba.Name = "BtnModuloUsuarioGraba";
            BtnModuloUsuarioGraba.Size = new Size(100, 30);
            BtnModuloUsuarioGraba.TabIndex = 12;
            BtnModuloUsuarioGraba.Text = "Grabar";
            BtnModuloUsuarioGraba.UseVisualStyleBackColor = true;
            BtnModuloUsuarioGraba.Click += BtnModuloUsuarioGraba_Click;
            // 
            // BtnModuloUsuarioSale
            // 
            BtnModuloUsuarioSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BtnModuloUsuarioSale.ImageAlign = ContentAlignment.MiddleLeft;
            BtnModuloUsuarioSale.Location = new Point(8, 92);
            BtnModuloUsuarioSale.Margin = new Padding(0);
            BtnModuloUsuarioSale.Name = "BtnModuloUsuarioSale";
            BtnModuloUsuarioSale.Size = new Size(100, 30);
            BtnModuloUsuarioSale.TabIndex = 13;
            BtnModuloUsuarioSale.Text = "Salir";
            BtnModuloUsuarioSale.UseVisualStyleBackColor = true;
            BtnModuloUsuarioSale.Click += BtnModuloUsuarioSale_Click;
            // 
            // FrmModuloUsuarioGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 140);
            Controls.Add(groupBox4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(FeExpiracion);
            Controls.Add(CoPerfil);
            Controls.Add(CoModulo);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmModuloUsuarioGetById";
            Text = "Agregar Módulo";
            Load += FrmModuloUsuarioGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ComboBox CoModulo;
        private ComboBox CoPerfil;
        private DateTimePicker FeExpiracion;
        private Label label1;
        private Label label2;
        private Label label3;
        private GroupBox groupBox4;
        private Button BtnModuloUsuarioGraba;
        private Button BtnModuloUsuarioSale;
    }
}
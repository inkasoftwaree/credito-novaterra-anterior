namespace Logistica.Seguridad.Perfil
{
    partial class FrmPerfilGetById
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
            label7 = new Label();
            NoPerfil = new TextBox();
            groupBox4 = new GroupBox();
            BtnPerfilSale = new Button();
            BtnPerfilGraba = new Button();
            FlDefault = new CheckBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(9, 10);
            label7.Name = "label7";
            label7.Size = new Size(65, 18);
            label7.TabIndex = 63;
            label7.Text = "Nombre:";
            // 
            // NoPerfil
            // 
            NoPerfil.Location = new Point(80, 10);
            NoPerfil.MaxLength = 150;
            NoPerfil.Name = "NoPerfil";
            NoPerfil.Size = new Size(200, 26);
            NoPerfil.TabIndex = 1;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnPerfilSale);
            groupBox4.Controls.Add(BtnPerfilGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(429, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 118);
            groupBox4.TabIndex = 73;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnPerfilSale
            // 
            BtnPerfilSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnPerfilSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnPerfilSale.Location = new Point(10, 78);
            BtnPerfilSale.Margin = new Padding(5);
            BtnPerfilSale.Name = "BtnPerfilSale";
            BtnPerfilSale.Size = new Size(100, 30);
            BtnPerfilSale.TabIndex = 8;
            BtnPerfilSale.Text = "Salir";
            BtnPerfilSale.UseVisualStyleBackColor = true;
            BtnPerfilSale.Click += BtnMarcaSale_Click;
            // 
            // BtnPerfilGraba
            // 
            BtnPerfilGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnPerfilGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnPerfilGraba.Location = new Point(10, 24);
            BtnPerfilGraba.Margin = new Padding(0);
            BtnPerfilGraba.Name = "BtnPerfilGraba";
            BtnPerfilGraba.Size = new Size(100, 30);
            BtnPerfilGraba.TabIndex = 73;
            BtnPerfilGraba.Text = "Grabar";
            BtnPerfilGraba.UseVisualStyleBackColor = true;
            BtnPerfilGraba.Click += BtnMarcaGraba_Click;
            // 
            // FlDefault
            // 
            FlDefault.AutoSize = true;
            FlDefault.Location = new Point(10, 60);
            FlDefault.Name = "FlDefault";
            FlDefault.Size = new Size(79, 22);
            FlDefault.TabIndex = 74;
            FlDefault.Text = "Default";
            FlDefault.UseVisualStyleBackColor = true;
            // 
            // FrmPerfilGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(544, 118);
            Controls.Add(FlDefault);
            Controls.Add(groupBox4);
            Controls.Add(label7);
            Controls.Add(NoPerfil);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPerfilGetById";
            Text = "Menú";
            Load += FrmArticuloGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label16;
        private ComboBox comboBox1;
        private Button BtnArticuloSale;
        private Label label7;
        private TextBox NuOrden;
        private TextBox NoPerfil;
        private Label label5;
        private GroupBox groupBox4;
        private Button BtnPerfilSale;
        private Button BtnPerfilGraba;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
        private CheckBox FlDefault;
    }
}
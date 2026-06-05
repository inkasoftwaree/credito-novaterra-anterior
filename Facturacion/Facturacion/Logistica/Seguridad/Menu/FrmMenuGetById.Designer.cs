namespace Logistica.Seguridad.Menu
{
    partial class FrmMenuGetById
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
            NuOrden = new TextBox();
            NoMenu = new TextBox();
            label5 = new Label();
            groupBox4 = new GroupBox();
            BtnMenuSale = new Button();
            BtnMenuGraba = new Button();
            CoEstReg = new CheckBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(139, 10);
            label7.Name = "label7";
            label7.Size = new Size(65, 18);
            label7.TabIndex = 63;
            label7.Text = "Nombre:";
            // 
            // NuOrden
            // 
            NuOrden.Location = new Point(80, 10);
            NuOrden.MaxLength = 5;
            NuOrden.Name = "NuOrden";
            NuOrden.Size = new Size(50, 26);
            NuOrden.TabIndex = 0;
            // 
            // NoMenu
            // 
            NoMenu.Location = new Point(210, 10);
            NoMenu.MaxLength = 150;
            NoMenu.Name = "NoMenu";
            NoMenu.Size = new Size(200, 26);
            NoMenu.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(7, 10);
            label5.Name = "label5";
            label5.Size = new Size(53, 18);
            label5.TabIndex = 58;
            label5.Text = "Orden:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnMenuSale);
            groupBox4.Controls.Add(BtnMenuGraba);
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
            // BtnMenuSale
            // 
            BtnMenuSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnMenuSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnMenuSale.Location = new Point(10, 78);
            BtnMenuSale.Margin = new Padding(5);
            BtnMenuSale.Name = "BtnMenuSale";
            BtnMenuSale.Size = new Size(100, 30);
            BtnMenuSale.TabIndex = 8;
            BtnMenuSale.Text = "Salir";
            BtnMenuSale.UseVisualStyleBackColor = true;
            BtnMenuSale.Click += BtnMarcaSale_Click;
            // 
            // BtnMenuGraba
            // 
            BtnMenuGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnMenuGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnMenuGraba.Location = new Point(10, 24);
            BtnMenuGraba.Margin = new Padding(0);
            BtnMenuGraba.Name = "BtnMenuGraba";
            BtnMenuGraba.Size = new Size(100, 30);
            BtnMenuGraba.TabIndex = 73;
            BtnMenuGraba.Text = "Grabar";
            BtnMenuGraba.UseVisualStyleBackColor = true;
            BtnMenuGraba.Click += BtnMarcaGraba_Click;
            // 
            // CoEstReg
            // 
            CoEstReg.AutoSize = true;
            CoEstReg.Location = new Point(10, 60);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(73, 22);
            CoEstReg.TabIndex = 74;
            CoEstReg.Text = "Activo";
            CoEstReg.UseVisualStyleBackColor = true;
            // 
            // FrmMenuGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(544, 118);
            Controls.Add(CoEstReg);
            Controls.Add(groupBox4);
            Controls.Add(label7);
            Controls.Add(NuOrden);
            Controls.Add(NoMenu);
            Controls.Add(label5);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmMenuGetById";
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
        private TextBox NoMenu;
        private Label label5;
        private GroupBox groupBox4;
        private Button BtnMenuSale;
        private Button BtnMenuGraba;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
        private CheckBox CoEstReg;
    }
}
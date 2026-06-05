namespace Logistica.Seguridad.ConfigModulo
{
    partial class FrmCreditoConfig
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
            groupBox4 = new GroupBox();
            BtnModuloUsuarioSale = new Button();
            BtnModuloUsuarioGraba = new Button();
            CoProyecto = new ComboBox();
            label1 = new Label();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnModuloUsuarioSale);
            groupBox4.Controls.Add(BtnModuloUsuarioGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(450, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 120);
            groupBox4.TabIndex = 74;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnModuloUsuarioSale
            // 
            BtnModuloUsuarioSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnModuloUsuarioSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnModuloUsuarioSale.Location = new Point(10, 83);
            BtnModuloUsuarioSale.Margin = new Padding(5);
            BtnModuloUsuarioSale.Name = "BtnModuloUsuarioSale";
            BtnModuloUsuarioSale.Size = new Size(100, 30);
            BtnModuloUsuarioSale.TabIndex = 8;
            BtnModuloUsuarioSale.Text = "Salir";
            BtnModuloUsuarioSale.UseVisualStyleBackColor = true;
            BtnModuloUsuarioSale.Click += BtnModuloUsuarioSale_Click;
            // 
            // BtnModuloUsuarioGraba
            // 
            BtnModuloUsuarioGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnModuloUsuarioGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnModuloUsuarioGraba.Location = new Point(10, 30);
            BtnModuloUsuarioGraba.Margin = new Padding(0);
            BtnModuloUsuarioGraba.Name = "BtnModuloUsuarioGraba";
            BtnModuloUsuarioGraba.Size = new Size(100, 30);
            BtnModuloUsuarioGraba.TabIndex = 73;
            BtnModuloUsuarioGraba.Text = "Grabar";
            BtnModuloUsuarioGraba.UseVisualStyleBackColor = true;
            BtnModuloUsuarioGraba.Click += BtnModuloUsuarioGraba_Click;
            // 
            // CoProyecto
            // 
            CoProyecto.DropDownStyle = ComboBoxStyle.DropDownList;
            CoProyecto.FormattingEnabled = true;
            CoProyecto.Location = new Point(98, 10);
            CoProyecto.Name = "CoProyecto";
            CoProyecto.Size = new Size(336, 26);
            CoProyecto.TabIndex = 75;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(82, 18);
            label1.TabIndex = 76;
            label1.Text = "Proyecto:";
            // 
            // FrmCreditoConfig
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(565, 120);
            Controls.Add(label1);
            Controls.Add(CoProyecto);
            Controls.Add(groupBox4);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmCreditoConfig";
            Text = "Configuración Facturación";
            Load += FrmFacturacionConfig_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox4;
        private Button BtnModuloUsuarioSale;
        private Button BtnModuloUsuarioGraba;
        private ComboBox CoProyecto;
        private Label label1;
    }
}
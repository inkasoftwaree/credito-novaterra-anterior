namespace Logistica.Seguridad.Pagina
{
    partial class FrmPaginaGetById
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
            NoOpcion = new TextBox();
            label5 = new Label();
            groupBox4 = new GroupBox();
            BtnPaginaSale = new Button();
            BtnPaginaGraba = new Button();
            label1 = new Label();
            CoArea = new ComboBox();
            label2 = new Label();
            NoControlador = new TextBox();
            label3 = new Label();
            NoAccion = new TextBox();
            CoEstReg = new CheckBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(160, 10);
            label7.Name = "label7";
            label7.Size = new Size(57, 18);
            label7.TabIndex = 63;
            label7.Text = "Opción:";
            // 
            // NuOrden
            // 
            NuOrden.Location = new Point(100, 10);
            NuOrden.MaxLength = 5;
            NuOrden.Name = "NuOrden";
            NuOrden.Size = new Size(50, 26);
            NuOrden.TabIndex = 0;
            // 
            // NoOpcion
            // 
            NoOpcion.Location = new Point(230, 10);
            NoOpcion.MaxLength = 50;
            NoOpcion.Name = "NoOpcion";
            NoOpcion.Size = new Size(180, 26);
            NoOpcion.TabIndex = 1;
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
            groupBox4.Controls.Add(BtnPaginaSale);
            groupBox4.Controls.Add(BtnPaginaGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(429, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 214);
            groupBox4.TabIndex = 73;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnPaginaSale
            // 
            BtnPaginaSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnPaginaSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnPaginaSale.Location = new Point(10, 174);
            BtnPaginaSale.Margin = new Padding(5);
            BtnPaginaSale.Name = "BtnPaginaSale";
            BtnPaginaSale.Size = new Size(100, 30);
            BtnPaginaSale.TabIndex = 8;
            BtnPaginaSale.Text = "Salir";
            BtnPaginaSale.UseVisualStyleBackColor = true;
            BtnPaginaSale.Click += BtnMarcaSale_Click;
            // 
            // BtnPaginaGraba
            // 
            BtnPaginaGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnPaginaGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnPaginaGraba.Location = new Point(10, 24);
            BtnPaginaGraba.Margin = new Padding(0);
            BtnPaginaGraba.Name = "BtnPaginaGraba";
            BtnPaginaGraba.Size = new Size(100, 30);
            BtnPaginaGraba.TabIndex = 73;
            BtnPaginaGraba.Text = "Grabar";
            BtnPaginaGraba.UseVisualStyleBackColor = true;
            BtnPaginaGraba.Click += BtnMarcaGraba_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(9, 50);
            label1.Name = "label1";
            label1.Size = new Size(43, 18);
            label1.TabIndex = 75;
            label1.Text = "Area:";
            // 
            // CoArea
            // 
            CoArea.DropDownStyle = ComboBoxStyle.DropDownList;
            CoArea.FormattingEnabled = true;
            CoArea.Location = new Point(100, 50);
            CoArea.Name = "CoArea";
            CoArea.Size = new Size(310, 26);
            CoArea.TabIndex = 76;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(9, 90);
            label2.Name = "label2";
            label2.Size = new Size(87, 18);
            label2.TabIndex = 78;
            label2.Text = "Controlador:";
            // 
            // NoControlador
            // 
            NoControlador.Location = new Point(100, 90);
            NoControlador.MaxLength = 50;
            NoControlador.Name = "NoControlador";
            NoControlador.Size = new Size(200, 26);
            NoControlador.TabIndex = 77;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(9, 130);
            label3.Name = "label3";
            label3.Size = new Size(54, 18);
            label3.TabIndex = 80;
            label3.Text = "Acción:";
            // 
            // NoAccion
            // 
            NoAccion.Location = new Point(100, 130);
            NoAccion.MaxLength = 50;
            NoAccion.Name = "NoAccion";
            NoAccion.Size = new Size(200, 26);
            NoAccion.TabIndex = 79;
            // 
            // CoEstReg
            // 
            CoEstReg.AutoSize = true;
            CoEstReg.Location = new Point(10, 170);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(73, 22);
            CoEstReg.TabIndex = 81;
            CoEstReg.Text = "Activo";
            CoEstReg.UseVisualStyleBackColor = true;
            // 
            // FrmPaginaGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(544, 214);
            Controls.Add(CoEstReg);
            Controls.Add(label3);
            Controls.Add(NoAccion);
            Controls.Add(label2);
            Controls.Add(NoControlador);
            Controls.Add(CoArea);
            Controls.Add(label1);
            Controls.Add(groupBox4);
            Controls.Add(label7);
            Controls.Add(NuOrden);
            Controls.Add(NoOpcion);
            Controls.Add(label5);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPaginaGetById";
            Text = "Página";
            Load += FrmArticuloGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label16;
        private ComboBox CoArea;
        private Button BtnArticuloSale;
        private Label label7;
        private TextBox NuOrden;
        private TextBox NoOpcion;
        private Label label5;
        private GroupBox groupBox4;
        private Button BtnPaginaSale;
        private Button BtnPaginaGraba;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox NoControlador;
        private TextBox NoAccion;
        private CheckBox CoEstReg;
    }
}
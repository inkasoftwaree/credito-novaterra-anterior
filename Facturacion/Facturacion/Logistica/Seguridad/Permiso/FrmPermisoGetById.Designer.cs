namespace Logistica.Seguridad.Permiso
{
    partial class FrmPermisoGetById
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
            label1 = new Label();
            label2 = new Label();
            NoPersona = new Label();
            NoUsuario = new TextBox();
            NoClave = new TextBox();
            label3 = new Label();
            groupBox4 = new GroupBox();
            BtnPermisoGraba = new Button();
            BtnPermisoSale = new Button();
            GrdModuloUsuario = new Mozo.Control.MzGrid();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(153, 18);
            label1.TabIndex = 0;
            label1.Text = "Nombre Completo:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 57);
            label2.Name = "label2";
            label2.Size = new Size(71, 18);
            label2.TabIndex = 1;
            label2.Text = "Usuario:";
            // 
            // NoPersona
            // 
            NoPersona.BorderStyle = BorderStyle.Fixed3D;
            NoPersona.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            NoPersona.ForeColor = Color.Blue;
            NoPersona.Location = new Point(172, 9);
            NoPersona.Margin = new Padding(4, 0, 4, 0);
            NoPersona.Name = "NoPersona";
            NoPersona.Size = new Size(373, 26);
            NoPersona.TabIndex = 126;
            NoPersona.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // NoUsuario
            // 
            NoUsuario.Location = new Point(172, 49);
            NoUsuario.Name = "NoUsuario";
            NoUsuario.Size = new Size(120, 26);
            NoUsuario.TabIndex = 127;
            // 
            // NoClave
            // 
            NoClave.Location = new Point(426, 49);
            NoClave.Name = "NoClave";
            NoClave.Size = new Size(120, 26);
            NoClave.TabIndex = 129;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(364, 49);
            label3.Name = "label3";
            label3.Size = new Size(56, 18);
            label3.TabIndex = 128;
            label3.Text = "Clave:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnPermisoGraba);
            groupBox4.Controls.Add(BtnPermisoSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(554, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 465);
            groupBox4.TabIndex = 130;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnPermisoGraba
            // 
            BtnPermisoGraba.ImageAlign = ContentAlignment.MiddleLeft;
            BtnPermisoGraba.Location = new Point(8, 24);
            BtnPermisoGraba.Margin = new Padding(0);
            BtnPermisoGraba.Name = "BtnPermisoGraba";
            BtnPermisoGraba.Size = new Size(100, 30);
            BtnPermisoGraba.TabIndex = 12;
            BtnPermisoGraba.Text = "Grabar";
            BtnPermisoGraba.UseVisualStyleBackColor = true;
            BtnPermisoGraba.Click += BtnPermisoGraba_Click;
            // 
            // BtnPermisoSale
            // 
            BtnPermisoSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            BtnPermisoSale.ImageAlign = ContentAlignment.MiddleLeft;
            BtnPermisoSale.Location = new Point(8, 426);
            BtnPermisoSale.Margin = new Padding(0);
            BtnPermisoSale.Name = "BtnPermisoSale";
            BtnPermisoSale.Size = new Size(100, 30);
            BtnPermisoSale.TabIndex = 13;
            BtnPermisoSale.Text = "Salir";
            BtnPermisoSale.UseVisualStyleBackColor = true;
            BtnPermisoSale.Click += BtnPermisoSale_Click;
            // 
            // GrdModuloUsuario
            // 
            GrdModuloUsuario.Location = new Point(1, 90);
            GrdModuloUsuario.Margin = new Padding(0);
            GrdModuloUsuario.Name = "GrdModuloUsuario";
            GrdModuloUsuario.Size = new Size(544, 373);
            GrdModuloUsuario.TabIndex = 131;
            // 
            // FrmPermisoGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(669, 465);
            Controls.Add(GrdModuloUsuario);
            Controls.Add(groupBox4);
            Controls.Add(NoClave);
            Controls.Add(label3);
            Controls.Add(NoUsuario);
            Controls.Add(NoPersona);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPermisoGetById";
            Text = "Permiso";
            Load += FrmPermisoGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label NoPersona;
        private TextBox NoUsuario;
        private TextBox NoClave;
        private Label label3;
        private GroupBox groupBox4;
        private Button BtnPermisoGraba;
        private Button BtnPermisoSale;
        private Mozo.Control.MzGrid GrdModuloUsuario;
    }
}
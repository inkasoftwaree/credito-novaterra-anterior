namespace Logistica.Inventario.ArticuloPrecio
{
    partial class FrmArticuloPrecioGetById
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
            PqMargen = new TextBox();
            groupBox4 = new GroupBox();
            BtnMarcaSale = new Button();
            BtnMarcaGraba = new Button();
            label1 = new Label();
            SsPrecio = new TextBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(10, 10);
            label7.Name = "label7";
            label7.Size = new Size(82, 18);
            label7.TabIndex = 63;
            label7.Text = "% Margen:";
            // 
            // PqMargen
            // 
            PqMargen.Location = new Point(100, 10);
            PqMargen.MaxLength = 20;
            PqMargen.Name = "PqMargen";
            PqMargen.Size = new Size(120, 26);
            PqMargen.TabIndex = 0;
            PqMargen.TextAlign = HorizontalAlignment.Right;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnMarcaSale);
            groupBox4.Controls.Add(BtnMarcaGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(259, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 108);
            groupBox4.TabIndex = 73;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnMarcaSale
            // 
            BtnMarcaSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnMarcaSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnMarcaSale.Location = new Point(10, 68);
            BtnMarcaSale.Margin = new Padding(5);
            BtnMarcaSale.Name = "BtnMarcaSale";
            BtnMarcaSale.Size = new Size(100, 30);
            BtnMarcaSale.TabIndex = 8;
            BtnMarcaSale.Text = "Salir";
            BtnMarcaSale.UseVisualStyleBackColor = true;
            BtnMarcaSale.Click += BtnMarcaSale_Click;
            // 
            // BtnMarcaGraba
            // 
            BtnMarcaGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnMarcaGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnMarcaGraba.Location = new Point(10, 24);
            BtnMarcaGraba.Margin = new Padding(0);
            BtnMarcaGraba.Name = "BtnMarcaGraba";
            BtnMarcaGraba.Size = new Size(100, 30);
            BtnMarcaGraba.TabIndex = 73;
            BtnMarcaGraba.Text = "Grabar";
            BtnMarcaGraba.UseVisualStyleBackColor = true;
            BtnMarcaGraba.Click += BtnMarcaGraba_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 50);
            label1.Name = "label1";
            label1.Size = new Size(51, 18);
            label1.TabIndex = 78;
            label1.Text = "Precio:";
            // 
            // SsPrecio
            // 
            SsPrecio.Location = new Point(100, 50);
            SsPrecio.MaxLength = 20;
            SsPrecio.Name = "SsPrecio";
            SsPrecio.ReadOnly = true;
            SsPrecio.Size = new Size(120, 26);
            SsPrecio.TabIndex = 77;
            SsPrecio.TextAlign = HorizontalAlignment.Right;
            // 
            // FrmArticuloPrecioGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(374, 108);
            Controls.Add(label1);
            Controls.Add(SsPrecio);
            Controls.Add(groupBox4);
            Controls.Add(label7);
            Controls.Add(PqMargen);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmArticuloPrecioGetById";
            Text = "Tipo Precio";
            Load += FrmArticuloGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label16;
        private ComboBox CoLocal;
        private Button BtnArticuloSale;
        private Label label7;
        private TextBox PqMargen;
        private GroupBox groupBox4;
        private Button BtnMarcaSale;
        private Button BtnMarcaGraba;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox SsPrecio;
    }
}
namespace Logistica.Inventario.Clase
{
    partial class FrmClaseGetById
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
            NoClase = new TextBox();
            groupBox4 = new GroupBox();
            BtnClaseSale = new Button();
            BtnClaseGraba = new Button();
            NoClaseSimple = new TextBox();
            label1 = new Label();
            label2 = new Label();
            CoSunat = new TextBox();
            GrdArticuloNorma = new Mozo.Control.MzGrid();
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
            // NoClase
            // 
            NoClase.Location = new Point(120, 10);
            NoClase.MaxLength = 200;
            NoClase.Name = "NoClase";
            NoClase.Size = new Size(440, 26);
            NoClase.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnClaseSale);
            groupBox4.Controls.Add(BtnClaseGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(569, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 461);
            groupBox4.TabIndex = 73;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnClaseSale
            // 
            BtnClaseSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnClaseSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnClaseSale.Location = new Point(10, 421);
            BtnClaseSale.Margin = new Padding(5);
            BtnClaseSale.Name = "BtnClaseSale";
            BtnClaseSale.Size = new Size(100, 30);
            BtnClaseSale.TabIndex = 8;
            BtnClaseSale.Text = "Salir";
            BtnClaseSale.UseVisualStyleBackColor = true;
            BtnClaseSale.Click += BtnMarcaSale_Click;
            // 
            // BtnClaseGraba
            // 
            BtnClaseGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnClaseGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnClaseGraba.Location = new Point(10, 24);
            BtnClaseGraba.Margin = new Padding(0);
            BtnClaseGraba.Name = "BtnClaseGraba";
            BtnClaseGraba.Size = new Size(100, 30);
            BtnClaseGraba.TabIndex = 73;
            BtnClaseGraba.Text = "Grabar";
            BtnClaseGraba.UseVisualStyleBackColor = true;
            BtnClaseGraba.Click += BtnMarcaGraba_Click;
            // 
            // NoClaseSimple
            // 
            NoClaseSimple.Location = new Point(120, 50);
            NoClaseSimple.MaxLength = 200;
            NoClaseSimple.Name = "NoClaseSimple";
            NoClaseSimple.Size = new Size(220, 26);
            NoClaseSimple.TabIndex = 74;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 50);
            label1.Name = "label1";
            label1.Size = new Size(103, 18);
            label1.TabIndex = 75;
            label1.Text = "Nombre corto:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(350, 50);
            label2.Name = "label2";
            label2.Size = new Size(102, 18);
            label2.TabIndex = 77;
            label2.Text = "Codigo tributo:";
            // 
            // CoSunat
            // 
            CoSunat.Location = new Point(460, 50);
            CoSunat.MaxLength = 8;
            CoSunat.Name = "CoSunat";
            CoSunat.Size = new Size(100, 26);
            CoSunat.TabIndex = 76;
            // 
            // GrdArticuloNorma
            // 
            GrdArticuloNorma.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdArticuloNorma.Location = new Point(0, 80);
            GrdArticuloNorma.Margin = new Padding(0);
            GrdArticuloNorma.Name = "GrdArticuloNorma";
            GrdArticuloNorma.Size = new Size(560, 380);
            GrdArticuloNorma.TabIndex = 78;
            // 
            // FrmClaseGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.Silver;
            ClientSize = new Size(684, 461);
            Controls.Add(GrdArticuloNorma);
            Controls.Add(label2);
            Controls.Add(CoSunat);
            Controls.Add(label1);
            Controls.Add(NoClaseSimple);
            Controls.Add(groupBox4);
            Controls.Add(label7);
            Controls.Add(NoClase);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmClaseGetById";
            Text = "Clase";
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
        private TextBox NoClase;
        private GroupBox groupBox4;
        private Button BtnClaseSale;
        private Button BtnClaseGraba;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox NoClaseSimple;
        private TextBox CoSunat;
        private Mozo.Control.MzGrid GrdArticuloNorma;
    }
}
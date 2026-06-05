namespace Logistica.Inventario.ArticuloNorma
{
    partial class FrmArticuloNormaGetById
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
            NoArticuloNorma = new TextBox();
            groupBox4 = new GroupBox();
            BtnArticuloNormaSale = new Button();
            BtnArticuloNormaGraba = new Button();
            NoArticuloNormaSimple = new TextBox();
            label1 = new Label();
            label2 = new Label();
            CoSunat = new TextBox();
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
            // NoArticuloNorma
            // 
            NoArticuloNorma.Location = new Point(120, 10);
            NoArticuloNorma.MaxLength = 200;
            NoArticuloNorma.Name = "NoArticuloNorma";
            NoArticuloNorma.Size = new Size(400, 26);
            NoArticuloNorma.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnArticuloNormaSale);
            groupBox4.Controls.Add(BtnArticuloNormaGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(530, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 107);
            groupBox4.TabIndex = 73;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnArticuloNormaSale
            // 
            BtnArticuloNormaSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnArticuloNormaSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnArticuloNormaSale.Location = new Point(10, 67);
            BtnArticuloNormaSale.Margin = new Padding(5);
            BtnArticuloNormaSale.Name = "BtnArticuloNormaSale";
            BtnArticuloNormaSale.Size = new Size(100, 30);
            BtnArticuloNormaSale.TabIndex = 8;
            BtnArticuloNormaSale.Text = "Salir";
            BtnArticuloNormaSale.UseVisualStyleBackColor = true;
            BtnArticuloNormaSale.Click += BtnMarcaSale_Click;
            // 
            // BtnArticuloNormaGraba
            // 
            BtnArticuloNormaGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnArticuloNormaGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnArticuloNormaGraba.Location = new Point(10, 24);
            BtnArticuloNormaGraba.Margin = new Padding(0);
            BtnArticuloNormaGraba.Name = "BtnArticuloNormaGraba";
            BtnArticuloNormaGraba.Size = new Size(100, 30);
            BtnArticuloNormaGraba.TabIndex = 73;
            BtnArticuloNormaGraba.Text = "Grabar";
            BtnArticuloNormaGraba.UseVisualStyleBackColor = true;
            BtnArticuloNormaGraba.Click += BtnMarcaGraba_Click;
            // 
            // NoArticuloNormaSimple
            // 
            NoArticuloNormaSimple.Location = new Point(120, 50);
            NoArticuloNormaSimple.MaxLength = 200;
            NoArticuloNormaSimple.Name = "NoArticuloNormaSimple";
            NoArticuloNormaSimple.Size = new Size(185, 26);
            NoArticuloNormaSimple.TabIndex = 74;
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
            label2.Location = new Point(310, 50);
            label2.Name = "label2";
            label2.Size = new Size(102, 18);
            label2.TabIndex = 77;
            label2.Text = "Codigo tributo:";
            // 
            // CoSunat
            // 
            CoSunat.Location = new Point(420, 50);
            CoSunat.MaxLength = 8;
            CoSunat.Name = "CoSunat";
            CoSunat.Size = new Size(100, 26);
            CoSunat.TabIndex = 76;
            // 
            // FrmArticuloNormaGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(645, 107);
            Controls.Add(label2);
            Controls.Add(CoSunat);
            Controls.Add(label1);
            Controls.Add(NoArticuloNormaSimple);
            Controls.Add(groupBox4);
            Controls.Add(label7);
            Controls.Add(NoArticuloNorma);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmArticuloNormaGetById";
            Text = "Productos";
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
        private TextBox NoArticuloNorma;
        private GroupBox groupBox4;
        private Button BtnArticuloNormaSale;
        private Button BtnArticuloNormaGraba;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox NoArticuloNormaSimple;
        private TextBox CoSunat;
    }
}
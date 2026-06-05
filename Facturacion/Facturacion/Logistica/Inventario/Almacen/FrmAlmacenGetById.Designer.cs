namespace Logistica.Inventario.Almacen
{
    partial class FrmAlmacenGetById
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
            NoAlmacen = new TextBox();
            groupBox4 = new GroupBox();
            BtnAlmacenSale = new Button();
            BtnAlmacenGraba = new Button();
            CoLocal = new ComboBox();
            label1 = new Label();
            FlPrincipal = new CheckBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(10, 50);
            label7.Name = "label7";
            label7.Size = new Size(65, 18);
            label7.TabIndex = 63;
            label7.Text = "Nombre:";
            // 
            // NoAlmacen
            // 
            NoAlmacen.Location = new Point(90, 50);
            NoAlmacen.MaxLength = 50;
            NoAlmacen.Name = "NoAlmacen";
            NoAlmacen.Size = new Size(300, 26);
            NoAlmacen.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnAlmacenSale);
            groupBox4.Controls.Add(BtnAlmacenGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(410, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 129);
            groupBox4.TabIndex = 73;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnAlmacenSale
            // 
            BtnAlmacenSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnAlmacenSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnAlmacenSale.Location = new Point(10, 89);
            BtnAlmacenSale.Margin = new Padding(5);
            BtnAlmacenSale.Name = "BtnAlmacenSale";
            BtnAlmacenSale.Size = new Size(100, 30);
            BtnAlmacenSale.TabIndex = 8;
            BtnAlmacenSale.Text = "Salir";
            BtnAlmacenSale.UseVisualStyleBackColor = true;
            BtnAlmacenSale.Click += BtnMarcaSale_Click;
            // 
            // BtnAlmacenGraba
            // 
            BtnAlmacenGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnAlmacenGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnAlmacenGraba.Location = new Point(10, 24);
            BtnAlmacenGraba.Margin = new Padding(0);
            BtnAlmacenGraba.Name = "BtnAlmacenGraba";
            BtnAlmacenGraba.Size = new Size(100, 30);
            BtnAlmacenGraba.TabIndex = 73;
            BtnAlmacenGraba.Text = "Grabar";
            BtnAlmacenGraba.UseVisualStyleBackColor = true;
            BtnAlmacenGraba.Click += BtnMarcaGraba_Click;
            // 
            // CoLocal
            // 
            CoLocal.DropDownStyle = ComboBoxStyle.DropDownList;
            CoLocal.FormattingEnabled = true;
            CoLocal.Location = new Point(90, 10);
            CoLocal.Name = "CoLocal";
            CoLocal.Size = new Size(300, 26);
            CoLocal.TabIndex = 74;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(45, 18);
            label1.TabIndex = 75;
            label1.Text = "Local:";
            // 
            // FlPrincipal
            // 
            FlPrincipal.AutoSize = true;
            FlPrincipal.Location = new Point(10, 100);
            FlPrincipal.Name = "FlPrincipal";
            FlPrincipal.Size = new Size(86, 22);
            FlPrincipal.TabIndex = 76;
            FlPrincipal.Text = "Principal";
            FlPrincipal.UseVisualStyleBackColor = true;
            // 
            // FrmAlmacenGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(525, 129);
            Controls.Add(FlPrincipal);
            Controls.Add(label1);
            Controls.Add(CoLocal);
            Controls.Add(groupBox4);
            Controls.Add(label7);
            Controls.Add(NoAlmacen);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmAlmacenGetById";
            Text = "Almacen";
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
        private TextBox NoAlmacen;
        private GroupBox groupBox4;
        private Button BtnAlmacenSale;
        private Button BtnAlmacenGraba;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
        private CheckBox FlPrincipal;
    }
}
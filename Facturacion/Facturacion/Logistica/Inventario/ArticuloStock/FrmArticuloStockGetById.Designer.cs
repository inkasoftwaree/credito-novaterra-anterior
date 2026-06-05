namespace Logistica.Inventario.ArticuloStock
{
    partial class FrmArticuloStockGetById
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
            QtMinima = new TextBox();
            groupBox4 = new GroupBox();
            BtnArticuloStockSale = new Button();
            BtnArticuloStockGraba = new Button();
            CoAlmacen = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            QtMaxima = new TextBox();
            FlDefault = new CheckBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(10, 50);
            label7.Name = "label7";
            label7.Size = new Size(120, 18);
            label7.TabIndex = 63;
            label7.Text = "Cantidad minima:";
            // 
            // QtMinima
            // 
            QtMinima.Location = new Point(130, 50);
            QtMinima.MaxLength = 22;
            QtMinima.Name = "QtMinima";
            QtMinima.Size = new Size(120, 26);
            QtMinima.TabIndex = 0;
            QtMinima.TextAlign = HorizontalAlignment.Right;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnArticuloStockSale);
            groupBox4.Controls.Add(BtnArticuloStockGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(538, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 119);
            groupBox4.TabIndex = 73;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnArticuloStockSale
            // 
            BtnArticuloStockSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnArticuloStockSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnArticuloStockSale.Location = new Point(10, 79);
            BtnArticuloStockSale.Margin = new Padding(5);
            BtnArticuloStockSale.Name = "BtnArticuloStockSale";
            BtnArticuloStockSale.Size = new Size(100, 30);
            BtnArticuloStockSale.TabIndex = 8;
            BtnArticuloStockSale.Text = "Salir";
            BtnArticuloStockSale.UseVisualStyleBackColor = true;
            BtnArticuloStockSale.Click += BtnMarcaSale_Click;
            // 
            // BtnArticuloStockGraba
            // 
            BtnArticuloStockGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnArticuloStockGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnArticuloStockGraba.Location = new Point(10, 24);
            BtnArticuloStockGraba.Margin = new Padding(0);
            BtnArticuloStockGraba.Name = "BtnArticuloStockGraba";
            BtnArticuloStockGraba.Size = new Size(100, 30);
            BtnArticuloStockGraba.TabIndex = 73;
            BtnArticuloStockGraba.Text = "Grabar";
            BtnArticuloStockGraba.UseVisualStyleBackColor = true;
            BtnArticuloStockGraba.Click += BtnMarcaGraba_Click;
            // 
            // CoAlmacen
            // 
            CoAlmacen.DropDownStyle = ComboBoxStyle.DropDownList;
            CoAlmacen.FormattingEnabled = true;
            CoAlmacen.Location = new Point(90, 10);
            CoAlmacen.Name = "CoAlmacen";
            CoAlmacen.Size = new Size(430, 26);
            CoAlmacen.TabIndex = 74;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(68, 18);
            label1.TabIndex = 75;
            label1.Text = "Almácen:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(260, 50);
            label2.Name = "label2";
            label2.Size = new Size(126, 18);
            label2.TabIndex = 78;
            label2.Text = "Cantidad máxima:";
            // 
            // QtMaxima
            // 
            QtMaxima.Location = new Point(400, 50);
            QtMaxima.MaxLength = 22;
            QtMaxima.Name = "QtMaxima";
            QtMaxima.Size = new Size(120, 26);
            QtMaxima.TabIndex = 77;
            QtMaxima.TextAlign = HorizontalAlignment.Right;
            // 
            // FlDefault
            // 
            FlDefault.AutoSize = true;
            FlDefault.Location = new Point(10, 90);
            FlDefault.Name = "FlDefault";
            FlDefault.Size = new Size(113, 22);
            FlDefault.TabIndex = 79;
            FlDefault.Text = "Por defecto";
            FlDefault.UseVisualStyleBackColor = true;
            // 
            // FrmArticuloStockGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 119);
            Controls.Add(FlDefault);
            Controls.Add(label2);
            Controls.Add(QtMaxima);
            Controls.Add(label1);
            Controls.Add(CoAlmacen);
            Controls.Add(groupBox4);
            Controls.Add(label7);
            Controls.Add(QtMinima);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmArticuloStockGetById";
            Text = "Stock Almacen";
            Load += FrmArticuloGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label16;
        private ComboBox CoAlmacen;
        private Button BtnArticuloSale;
        private Label label7;
        private TextBox QtMinima;
        private GroupBox groupBox4;
        private Button BtnArticuloStockSale;
        private Button BtnArticuloStockGraba;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox QtMaxima;
        private CheckBox FlDefault;
    }
}
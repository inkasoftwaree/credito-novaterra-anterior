namespace Logistica.Credito.Comision
{
    partial class FrmComisionGetById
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
            label2 = new Label();
            label3 = new Label();
            SsMonto = new TextBox();
            TxDescripcion = new TextBox();
            groupBox1 = new GroupBox();
            BtnComisionSale = new Button();
            BtnComisionGraba = new Button();
            FePago = new DateTimePicker();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(9, 10);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(54, 18);
            label2.TabIndex = 2;
            label2.Text = "Monto:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(10, 90);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(85, 18);
            label3.TabIndex = 3;
            label3.Text = "Descripción:";
            // 
            // SsMonto
            // 
            SsMonto.Location = new Point(130, 10);
            SsMonto.Margin = new Padding(4);
            SsMonto.Name = "SsMonto";
            SsMonto.Size = new Size(120, 26);
            SsMonto.TabIndex = 3;
            SsMonto.Tag = "";
            SsMonto.TextAlign = HorizontalAlignment.Right;
            // 
            // TxDescripcion
            // 
            TxDescripcion.Location = new Point(130, 90);
            TxDescripcion.Margin = new Padding(4);
            TxDescripcion.MaxLength = 400;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(400, 52);
            TxDescripcion.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnComisionSale);
            groupBox1.Controls.Add(BtnComisionGraba);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(542, 0);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(115, 152);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnComisionSale
            // 
            BtnComisionSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnComisionSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnComisionSale.Location = new Point(9, 116);
            BtnComisionSale.Margin = new Padding(4);
            BtnComisionSale.Name = "BtnComisionSale";
            BtnComisionSale.Size = new Size(100, 30);
            BtnComisionSale.TabIndex = 9;
            BtnComisionSale.Text = "Salir";
            BtnComisionSale.UseVisualStyleBackColor = true;
            BtnComisionSale.Click += BtnLoteSale_Click;
            // 
            // BtnComisionGraba
            // 
            BtnComisionGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnComisionGraba.Location = new Point(8, 24);
            BtnComisionGraba.Margin = new Padding(4);
            BtnComisionGraba.Name = "BtnComisionGraba";
            BtnComisionGraba.Size = new Size(100, 30);
            BtnComisionGraba.TabIndex = 8;
            BtnComisionGraba.Text = "Grabar";
            BtnComisionGraba.UseVisualStyleBackColor = true;
            BtnComisionGraba.Click += BtnLoteGraba_Click;
            // 
            // FePago
            // 
            FePago.Location = new Point(130, 50);
            FePago.Name = "FePago";
            FePago.ShowCheckBox = true;
            FePago.Size = new Size(120, 26);
            FePago.TabIndex = 32;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 50);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(110, 18);
            label1.TabIndex = 33;
            label1.Text = "Fecha de Pago:";
            // 
            // FrmComisionGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(657, 152);
            Controls.Add(label1);
            Controls.Add(FePago);
            Controls.Add(groupBox1);
            Controls.Add(TxDescripcion);
            Controls.Add(SsMonto);
            Controls.Add(label3);
            Controls.Add(label2);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmComisionGetById";
            Text = "Comisión";
            Load += FrmLoteGetById_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox CoManzana;
        private Label label2;
        private Label label3;
        private TextBox SsMonto;
        private TextBox TxDescripcion;
        private GroupBox groupBox1;
        private Button BtnComisionSale;
        private Button BtnComisionGraba;
        private Label label4;
        private DateTimePicker FePago;
    }
}
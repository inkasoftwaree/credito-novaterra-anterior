namespace Logistica.Contabilidad.TipoCambio
{
    partial class FrmTipoCambioGetById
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
            groupBox4 = new GroupBox();
            BtnTipoCambioGraba = new Button();
            BtnTipoCambioSale = new Button();
            FeTipoCambio = new DateTimePicker();
            label13 = new Label();
            SsTipoCambioCompra = new TextBox();
            label6 = new Label();
            SsTipoCambioVenta = new TextBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(52, 18);
            label1.TabIndex = 0;
            label1.Text = "Fecha:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnTipoCambioGraba);
            groupBox4.Controls.Add(BtnTipoCambioSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Location = new Point(239, 0);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(115, 129);
            groupBox4.TabIndex = 29;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnTipoCambioGraba
            // 
            BtnTipoCambioGraba.Location = new Point(9, 25);
            BtnTipoCambioGraba.Name = "BtnTipoCambioGraba";
            BtnTipoCambioGraba.Size = new Size(100, 30);
            BtnTipoCambioGraba.TabIndex = 7;
            BtnTipoCambioGraba.Text = "Grabar";
            BtnTipoCambioGraba.UseVisualStyleBackColor = true;
            BtnTipoCambioGraba.Click += BtnTipoGraba_Click;
            // 
            // BtnTipoCambioSale
            // 
            BtnTipoCambioSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnTipoCambioSale.Location = new Point(9, 93);
            BtnTipoCambioSale.Name = "BtnTipoCambioSale";
            BtnTipoCambioSale.Size = new Size(100, 30);
            BtnTipoCambioSale.TabIndex = 6;
            BtnTipoCambioSale.Text = "Salir";
            BtnTipoCambioSale.UseVisualStyleBackColor = true;
            BtnTipoCambioSale.Click += BtnSale_Click;
            // 
            // FeTipoCambio
            // 
            FeTipoCambio.Location = new Point(90, 10);
            FeTipoCambio.Name = "FeTipoCambio";
            FeTipoCambio.Size = new Size(120, 26);
            FeTipoCambio.TabIndex = 30;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label13.Location = new Point(10, 50);
            label13.Name = "label13";
            label13.Size = new Size(64, 18);
            label13.TabIndex = 34;
            label13.Text = "Compra:";
            // 
            // SsTipoCambioCompra
            // 
            SsTipoCambioCompra.Location = new Point(90, 50);
            SsTipoCambioCompra.Name = "SsTipoCambioCompra";
            SsTipoCambioCompra.Size = new Size(120, 26);
            SsTipoCambioCompra.TabIndex = 33;
            SsTipoCambioCompra.TextAlign = HorizontalAlignment.Right;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(10, 90);
            label6.Name = "label6";
            label6.Size = new Size(51, 18);
            label6.TabIndex = 36;
            label6.Text = "Venta:";
            // 
            // SsTipoCambioVenta
            // 
            SsTipoCambioVenta.Location = new Point(90, 90);
            SsTipoCambioVenta.Name = "SsTipoCambioVenta";
            SsTipoCambioVenta.Size = new Size(120, 26);
            SsTipoCambioVenta.TabIndex = 35;
            SsTipoCambioVenta.TextAlign = HorizontalAlignment.Right;
            // 
            // FrmTipoCambioGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(354, 129);
            Controls.Add(label6);
            Controls.Add(SsTipoCambioVenta);
            Controls.Add(label13);
            Controls.Add(SsTipoCambioCompra);
            Controls.Add(FeTipoCambio);
            Controls.Add(groupBox4);
            Controls.Add(label1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmTipoCambioGetById";
            Text = "Tipo Cambio";
            Load += FrmTipoGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private GroupBox groupBox4;
        private Button BtnTipoCambioGraba;
        private Button BtnTipoCambioSale;
        private DateTimePicker FeTipoCambio;
        private Label label13;
        private TextBox SsTipoCambioCompra;
        private Label label6;
        private TextBox SsTipoCambioVenta;
    }
}
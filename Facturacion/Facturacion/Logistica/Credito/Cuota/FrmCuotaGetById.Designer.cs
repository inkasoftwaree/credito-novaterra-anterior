namespace Logistica.Credito.Cuota
{
    partial class FrmCuotaGetById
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
            LblNoTipoCuota = new Label();
            LblSsCuota = new Label();
            label3 = new Label();
            TxDescripcion = new TextBox();
            LblSsMora = new Label();
            SsMora = new TextBox();
            groupBox4 = new GroupBox();
            BtnDocPagoGraba = new Button();
            BtnSale = new Button();
            FeVencimiento = new DateTimePicker();
            LblFeVencimiento = new Label();
            LblSsAmortizacion = new Label();
            LblSsInteres = new Label();
            SsInteres = new TextBox();
            SsAmortizacion = new TextBox();
            SsCuota = new Label();
            NoTipoCuota = new Label();
            NuPeriodo = new TextBox();
            label1 = new Label();
            label2 = new Label();
            label4 = new Label();
            label5 = new Label();
            SsCuotaDebe = new Label();
            label7 = new Label();
            FlPagado = new Label();
            label6 = new Label();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // LblNoTipoCuota
            // 
            LblNoTipoCuota.AutoSize = true;
            LblNoTipoCuota.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblNoTipoCuota.Location = new Point(5, 8);
            LblNoTipoCuota.Margin = new Padding(4, 0, 4, 0);
            LblNoTipoCuota.Name = "LblNoTipoCuota";
            LblNoTipoCuota.Size = new Size(88, 18);
            LblNoTipoCuota.TabIndex = 0;
            LblNoTipoCuota.Text = "Tipo Pago:";
            // 
            // LblSsCuota
            // 
            LblSsCuota.AutoSize = true;
            LblSsCuota.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblSsCuota.Location = new Point(293, 111);
            LblSsCuota.Margin = new Padding(4, 0, 4, 0);
            LblSsCuota.Name = "LblSsCuota";
            LblSsCuota.Size = new Size(50, 18);
            LblSsCuota.TabIndex = 3;
            LblSsCuota.Text = "Total:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(5, 151);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(107, 18);
            label3.TabIndex = 4;
            label3.Text = "Observación:";
            // 
            // TxDescripcion
            // 
            TxDescripcion.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            TxDescripcion.Location = new Point(120, 148);
            TxDescripcion.Margin = new Padding(4);
            TxDescripcion.MaxLength = 400;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(392, 52);
            TxDescripcion.TabIndex = 6;
            // 
            // LblSsMora
            // 
            LblSsMora.AutoSize = true;
            LblSsMora.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblSsMora.Location = new Point(293, 76);
            LblSsMora.Margin = new Padding(4, 0, 4, 0);
            LblSsMora.Name = "LblSsMora";
            LblSsMora.Size = new Size(53, 18);
            LblSsMora.TabIndex = 11;
            LblSsMora.Text = "Mora:";
            // 
            // SsMora
            // 
            SsMora.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsMora.Location = new Point(364, 76);
            SsMora.Margin = new Padding(4);
            SsMora.Name = "SsMora";
            SsMora.Size = new Size(120, 26);
            SsMora.TabIndex = 5;
            SsMora.TextAlign = HorizontalAlignment.Right;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnDocPagoGraba);
            groupBox4.Controls.Add(BtnSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(729, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 209);
            groupBox4.TabIndex = 100;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnDocPagoGraba
            // 
            BtnDocPagoGraba.ImageAlign = ContentAlignment.MiddleLeft;
            BtnDocPagoGraba.Location = new Point(7, 22);
            BtnDocPagoGraba.Margin = new Padding(0);
            BtnDocPagoGraba.Name = "BtnDocPagoGraba";
            BtnDocPagoGraba.Size = new Size(100, 30);
            BtnDocPagoGraba.TabIndex = 12;
            BtnDocPagoGraba.Text = "Grabar";
            BtnDocPagoGraba.UseVisualStyleBackColor = true;
            BtnDocPagoGraba.Click += BtnCuotaGraba_Click;
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.ImageAlign = ContentAlignment.MiddleLeft;
            BtnSale.Location = new Point(5, 170);
            BtnSale.Margin = new Padding(0);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 13;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // FeVencimiento
            // 
            FeVencimiento.CalendarFont = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FeVencimiento.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FeVencimiento.Location = new Point(125, 43);
            FeVencimiento.Margin = new Padding(4);
            FeVencimiento.Name = "FeVencimiento";
            FeVencimiento.Size = new Size(120, 26);
            FeVencimiento.TabIndex = 1;
            // 
            // LblFeVencimiento
            // 
            LblFeVencimiento.AutoSize = true;
            LblFeVencimiento.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblFeVencimiento.Location = new Point(5, 43);
            LblFeVencimiento.Margin = new Padding(4, 0, 4, 0);
            LblFeVencimiento.Name = "LblFeVencimiento";
            LblFeVencimiento.Size = new Size(105, 18);
            LblFeVencimiento.TabIndex = 117;
            LblFeVencimiento.Text = "Vencimiento:";
            // 
            // LblSsAmortizacion
            // 
            LblSsAmortizacion.AutoSize = true;
            LblSsAmortizacion.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblSsAmortizacion.Location = new Point(293, 7);
            LblSsAmortizacion.Margin = new Padding(4, 0, 4, 0);
            LblSsAmortizacion.Name = "LblSsAmortizacion";
            LblSsAmortizacion.Size = new Size(65, 18);
            LblSsAmortizacion.TabIndex = 120;
            LblSsAmortizacion.Text = "Capital:";
            // 
            // LblSsInteres
            // 
            LblSsInteres.AutoSize = true;
            LblSsInteres.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblSsInteres.Location = new Point(293, 42);
            LblSsInteres.Margin = new Padding(4, 0, 4, 0);
            LblSsInteres.Name = "LblSsInteres";
            LblSsInteres.Size = new Size(67, 18);
            LblSsInteres.TabIndex = 123;
            LblSsInteres.Text = "Interes:";
            // 
            // SsInteres
            // 
            SsInteres.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsInteres.Location = new Point(364, 42);
            SsInteres.Margin = new Padding(4);
            SsInteres.Name = "SsInteres";
            SsInteres.Size = new Size(120, 26);
            SsInteres.TabIndex = 4;
            SsInteres.TextAlign = HorizontalAlignment.Right;
            // 
            // SsAmortizacion
            // 
            SsAmortizacion.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsAmortizacion.Location = new Point(364, 7);
            SsAmortizacion.Margin = new Padding(4);
            SsAmortizacion.Name = "SsAmortizacion";
            SsAmortizacion.Size = new Size(120, 26);
            SsAmortizacion.TabIndex = 3;
            SsAmortizacion.TextAlign = HorizontalAlignment.Right;
            // 
            // SsCuota
            // 
            SsCuota.BorderStyle = BorderStyle.Fixed3D;
            SsCuota.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            SsCuota.ForeColor = Color.Blue;
            SsCuota.Location = new Point(364, 111);
            SsCuota.Margin = new Padding(4, 0, 4, 0);
            SsCuota.Name = "SsCuota";
            SsCuota.Size = new Size(120, 26);
            SsCuota.TabIndex = 125;
            SsCuota.TextAlign = ContentAlignment.MiddleRight;
            // 
            // NoTipoCuota
            // 
            NoTipoCuota.BorderStyle = BorderStyle.Fixed3D;
            NoTipoCuota.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            NoTipoCuota.ForeColor = Color.Black;
            NoTipoCuota.Location = new Point(156, 9);
            NoTipoCuota.Margin = new Padding(4, 0, 4, 0);
            NoTipoCuota.Name = "NoTipoCuota";
            NoTipoCuota.Size = new Size(120, 26);
            NoTipoCuota.TabIndex = 128;
            NoTipoCuota.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // NuPeriodo
            // 
            NuPeriodo.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            NuPeriodo.Location = new Point(125, 9);
            NuPeriodo.Margin = new Padding(4);
            NuPeriodo.Name = "NuPeriodo";
            NuPeriodo.Size = new Size(28, 26);
            NuPeriodo.TabIndex = 0;
            NuPeriodo.TextAlign = HorizontalAlignment.Right;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label1.Location = new Point(492, 42);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(20, 18);
            label1.TabIndex = 142;
            label1.Text = "+";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label2.Location = new Point(492, 7);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(20, 18);
            label2.TabIndex = 143;
            label2.Text = "+";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label4.Location = new Point(492, 76);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(20, 18);
            label4.TabIndex = 144;
            label4.Text = "=";
            // 
            // label5
            // 
            label5.BackColor = Color.Black;
            label5.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(284, 7);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(1, 120);
            label5.TabIndex = 145;
            label5.Text = "Monto:";
            // 
            // SsCuotaDebe
            // 
            SsCuotaDebe.BorderStyle = BorderStyle.Fixed3D;
            SsCuotaDebe.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            SsCuotaDebe.ForeColor = Color.Red;
            SsCuotaDebe.Location = new Point(600, 109);
            SsCuotaDebe.Margin = new Padding(4, 0, 4, 0);
            SsCuotaDebe.Name = "SsCuotaDebe";
            SsCuotaDebe.Size = new Size(120, 26);
            SsCuotaDebe.TabIndex = 147;
            SsCuotaDebe.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(530, 109);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(62, 18);
            label7.TabIndex = 146;
            label7.Text = "Deuda:";
            // 
            // FlPagado
            // 
            FlPagado.BorderStyle = BorderStyle.Fixed3D;
            FlPagado.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FlPagado.ForeColor = Color.Black;
            FlPagado.Location = new Point(600, 76);
            FlPagado.Margin = new Padding(4, 0, 4, 0);
            FlPagado.Name = "FlPagado";
            FlPagado.Size = new Size(120, 26);
            FlPagado.TabIndex = 148;
            FlPagado.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label6
            // 
            label6.BackColor = Color.Black;
            label6.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(520, 7);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(1, 120);
            label6.TabIndex = 149;
            label6.Text = "Monto:";
            // 
            // FrmCuotaGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(844, 209);
            Controls.Add(label6);
            Controls.Add(FlPagado);
            Controls.Add(SsCuotaDebe);
            Controls.Add(label7);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(NuPeriodo);
            Controls.Add(NoTipoCuota);
            Controls.Add(SsCuota);
            Controls.Add(SsAmortizacion);
            Controls.Add(LblSsInteres);
            Controls.Add(SsInteres);
            Controls.Add(LblSsAmortizacion);
            Controls.Add(FeVencimiento);
            Controls.Add(LblFeVencimiento);
            Controls.Add(TxDescripcion);
            Controls.Add(groupBox4);
            Controls.Add(LblSsMora);
            Controls.Add(SsMora);
            Controls.Add(label3);
            Controls.Add(LblSsCuota);
            Controls.Add(LblNoTipoCuota);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            HelpButton = true;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmCuotaGetById";
            ShowInTaskbar = false;
            Text = "Cuota";
            Load += FrmCuotaGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblNoTipoCuota;
        private Label LblSsCuota;
        private Label label3;
        private TextBox TxDescripcion;
        private Label LblSsInteres;
        private TextBox SsInteres;
        private Label LblSsMora;
        private TextBox SsMora;
        private GroupBox groupBox4;
        private Button BtnDocPagoGraba;
        private Button BtnSale;
        private Label LblSsAmortizacion;
        private DateTimePicker FeVencimiento;
        private Label LblFeVencimiento;
        private TextBox SsAmortizacion;
        private Label SsCuota;

        private Label NoTipoCuota;
        private TextBox NuPeriodo;
        private GroupBox groupBox1;
        private Label label1;
        private Label label2;
        private Label label4;
        private Label label5;
        private Label SsCuotaDebe;
        private Label label7;
        private Label FlPagado;
        private Label label6;
    }
}
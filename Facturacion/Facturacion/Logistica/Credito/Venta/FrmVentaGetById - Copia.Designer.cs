namespace Logistica.Credito.Venta
{
    partial class FrmVentaGetById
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
            TabVenta = new TabControl();
            TabVentaVenta = new TabPage();
            BtnVentaRepetido = new Button();
            groupBox4 = new GroupBox();
            BtnVentaGraba = new Button();
            BtnVentaSale = new Button();
            SsMonto = new Label();
            label25 = new Label();
            GrdDocPago = new Mozo.Control.MzGrid();
            label1 = new Label();
            CoTipoDocumentoTributario = new ComboBox();
            label6 = new Label();
            NuDocumento = new TextBox();
            FeDocumento = new DateTimePicker();
            TxDescripcion = new TextBox();
            label3 = new Label();
            TabVentaDocPago = new TabPage();
            BtnDocPagoRepetido = new Button();
            NuOperacion2 = new TextBox();
            label11 = new Label();
            groupBox1 = new GroupBox();
            BtnDocPagoGraba = new Button();
            BtnSale = new Button();
            label4 = new Label();
            CoBanco = new ComboBox();
            TxDescripcionDocPago = new TextBox();
            NuOperacion = new TextBox();
            label8 = new Label();
            label5 = new Label();
            label9 = new Label();
            FeOperacion = new DateTimePicker();
            CoMedioPago = new ComboBox();
            label2 = new Label();
            label7 = new Label();
            SsMontoDocPago = new TextBox();
            TabVenta.SuspendLayout();
            TabVentaVenta.SuspendLayout();
            groupBox4.SuspendLayout();
            TabVentaDocPago.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // TabVenta
            // 
            TabVenta.Controls.Add(TabVentaVenta);
            TabVenta.Controls.Add(TabVentaDocPago);
            TabVenta.Location = new Point(0, 0);
            TabVenta.Name = "TabVenta";
            TabVenta.SelectedIndex = 0;
            TabVenta.Size = new Size(941, 425);
            TabVenta.TabIndex = 155;
            // 
            // TabVentaVenta
            // 
            TabVentaVenta.Controls.Add(BtnVentaRepetido);
            TabVentaVenta.Controls.Add(groupBox4);
            TabVentaVenta.Controls.Add(SsMonto);
            TabVentaVenta.Controls.Add(label25);
            TabVentaVenta.Controls.Add(GrdDocPago);
            TabVentaVenta.Controls.Add(label1);
            TabVentaVenta.Controls.Add(CoTipoDocumentoTributario);
            TabVentaVenta.Controls.Add(label6);
            TabVentaVenta.Controls.Add(NuDocumento);
            TabVentaVenta.Controls.Add(FeDocumento);
            TabVentaVenta.Controls.Add(TxDescripcion);
            TabVentaVenta.Controls.Add(label3);
            TabVentaVenta.Location = new Point(4, 27);
            TabVentaVenta.Name = "TabVentaVenta";
            TabVentaVenta.Padding = new Padding(3);
            TabVentaVenta.Size = new Size(933, 394);
            TabVentaVenta.TabIndex = 0;
            TabVentaVenta.Text = "Venta";
            TabVentaVenta.UseVisualStyleBackColor = true;
            // 
            // BtnVentaRepetido
            // 
            BtnVentaRepetido.Image = Properties.Resources.QuestionSmall;
            BtnVentaRepetido.Location = new Point(250, 0);
            BtnVentaRepetido.Margin = new Padding(4);
            BtnVentaRepetido.Name = "BtnVentaRepetido";
            BtnVentaRepetido.Size = new Size(26, 26);
            BtnVentaRepetido.TabIndex = 167;
            BtnVentaRepetido.UseVisualStyleBackColor = true;
            BtnVentaRepetido.Click += BtnVentaRepetido_Click;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnVentaGraba);
            groupBox4.Controls.Add(BtnVentaSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(815, 3);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 388);
            groupBox4.TabIndex = 164;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnVentaGraba
            // 
            BtnVentaGraba.ImageAlign = ContentAlignment.MiddleLeft;
            BtnVentaGraba.Location = new Point(10, 24);
            BtnVentaGraba.Margin = new Padding(5);
            BtnVentaGraba.Name = "BtnVentaGraba";
            BtnVentaGraba.Size = new Size(100, 30);
            BtnVentaGraba.TabIndex = 100;
            BtnVentaGraba.Text = "Grabar";
            BtnVentaGraba.UseVisualStyleBackColor = true;
            BtnVentaGraba.Click += BtnVentaGraba_Click;
            // 
            // BtnVentaSale
            // 
            BtnVentaSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnVentaSale.Location = new Point(10, 353);
            BtnVentaSale.Margin = new Padding(5);
            BtnVentaSale.Name = "BtnVentaSale";
            BtnVentaSale.Size = new Size(100, 30);
            BtnVentaSale.TabIndex = 13;
            BtnVentaSale.Text = "Salir";
            BtnVentaSale.UseVisualStyleBackColor = true;
            BtnVentaSale.Click += BtnVentaSale_Click;
            // 
            // SsMonto
            // 
            SsMonto.BorderStyle = BorderStyle.Fixed3D;
            SsMonto.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            SsMonto.ForeColor = Color.Black;
            SsMonto.Location = new Point(405, 26);
            SsMonto.Margin = new Padding(4, 0, 4, 0);
            SsMonto.Name = "SsMonto";
            SsMonto.Size = new Size(120, 26);
            SsMonto.TabIndex = 163;
            SsMonto.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label25.Location = new Point(403, 5);
            label25.Margin = new Padding(4, 0, 4, 0);
            label25.Name = "label25";
            label25.Size = new Size(54, 18);
            label25.TabIndex = 162;
            label25.Text = "Monto:";
            // 
            // GrdDocPago
            // 
            GrdDocPago.Location = new Point(0, 135);
            GrdDocPago.Margin = new Padding(2, 1, 2, 1);
            GrdDocPago.Name = "GrdDocPago";
            GrdDocPago.Size = new Size(800, 258);
            GrdDocPago.TabIndex = 161;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(5, 5);
            label1.Name = "label1";
            label1.Size = new Size(88, 18);
            label1.TabIndex = 160;
            label1.Text = "Documento:";
            // 
            // CoTipoDocumentoTributario
            // 
            CoTipoDocumentoTributario.DropDownStyle = ComboBoxStyle.DropDownList;
            CoTipoDocumentoTributario.FormattingEnabled = true;
            CoTipoDocumentoTributario.Location = new Point(5, 26);
            CoTipoDocumentoTributario.Name = "CoTipoDocumentoTributario";
            CoTipoDocumentoTributario.Size = new Size(150, 26);
            CoTipoDocumentoTributario.TabIndex = 100;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(278, 5);
            label6.Name = "label6";
            label6.Size = new Size(52, 18);
            label6.TabIndex = 158;
            label6.Text = "Fecha:";
            // 
            // NuDocumento
            // 
            NuDocumento.Location = new Point(152, 26);
            NuDocumento.MaxLength = 100;
            NuDocumento.Name = "NuDocumento";
            NuDocumento.Size = new Size(120, 26);
            NuDocumento.TabIndex = 101;
            // 
            // FeDocumento
            // 
            FeDocumento.Location = new Point(278, 26);
            FeDocumento.Name = "FeDocumento";
            FeDocumento.Size = new Size(120, 26);
            FeDocumento.TabIndex = 102;
            // 
            // TxDescripcion
            // 
            TxDescripcion.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            TxDescripcion.Location = new Point(5, 78);
            TxDescripcion.Margin = new Padding(4);
            TxDescripcion.MaxLength = 400;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(400, 52);
            TxDescripcion.TabIndex = 103;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(4, 56);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(93, 18);
            label3.TabIndex = 157;
            label3.Text = "Observación:";
            // 
            // TabVentaDocPago
            // 
            TabVentaDocPago.Controls.Add(BtnDocPagoRepetido);
            TabVentaDocPago.Controls.Add(NuOperacion2);
            TabVentaDocPago.Controls.Add(label11);
            TabVentaDocPago.Controls.Add(groupBox1);
            TabVentaDocPago.Controls.Add(label4);
            TabVentaDocPago.Controls.Add(CoBanco);
            TabVentaDocPago.Controls.Add(TxDescripcionDocPago);
            TabVentaDocPago.Controls.Add(NuOperacion);
            TabVentaDocPago.Controls.Add(label8);
            TabVentaDocPago.Controls.Add(label5);
            TabVentaDocPago.Controls.Add(label9);
            TabVentaDocPago.Controls.Add(FeOperacion);
            TabVentaDocPago.Controls.Add(CoMedioPago);
            TabVentaDocPago.Controls.Add(label2);
            TabVentaDocPago.Controls.Add(label7);
            TabVentaDocPago.Controls.Add(SsMontoDocPago);
            TabVentaDocPago.Location = new Point(4, 27);
            TabVentaDocPago.Name = "TabVentaDocPago";
            TabVentaDocPago.Padding = new Padding(3);
            TabVentaDocPago.Size = new Size(933, 394);
            TabVentaDocPago.TabIndex = 1;
            TabVentaDocPago.Text = "Comprobante";
            TabVentaDocPago.UseVisualStyleBackColor = true;
            // 
            // BtnDocPagoRepetido
            // 
            BtnDocPagoRepetido.Image = Properties.Resources.QuestionSmall;
            BtnDocPagoRepetido.Location = new Point(510, 0);
            BtnDocPagoRepetido.Margin = new Padding(4);
            BtnDocPagoRepetido.Name = "BtnDocPagoRepetido";
            BtnDocPagoRepetido.Size = new Size(26, 26);
            BtnDocPagoRepetido.TabIndex = 133;
            BtnDocPagoRepetido.UseVisualStyleBackColor = true;
            BtnDocPagoRepetido.Click += BtnDocPagoRepetido_Click;
            // 
            // NuOperacion2
            // 
            NuOperacion2.Location = new Point(567, 24);
            NuOperacion2.MaxLength = 100;
            NuOperacion2.Name = "NuOperacion2";
            NuOperacion2.Size = new Size(120, 26);
            NuOperacion2.TabIndex = 4;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(567, 3);
            label11.Name = "label11";
            label11.Size = new Size(122, 18);
            label11.TabIndex = 132;
            label11.Text = "POS-Autorización:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnDocPagoGraba);
            groupBox1.Controls.Add(BtnSale);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(814, 3);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(116, 388);
            groupBox1.TabIndex = 130;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnDocPagoGraba
            // 
            BtnDocPagoGraba.Location = new Point(8, 27);
            BtnDocPagoGraba.Margin = new Padding(4);
            BtnDocPagoGraba.Name = "BtnDocPagoGraba";
            BtnDocPagoGraba.Size = new Size(100, 30);
            BtnDocPagoGraba.TabIndex = 12;
            BtnDocPagoGraba.Text = "Grabar";
            BtnDocPagoGraba.UseVisualStyleBackColor = true;
            BtnDocPagoGraba.Click += BtnDocPagoGraba_Click;
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.Location = new Point(8, 350);
            BtnSale.Margin = new Padding(4);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 13;
            BtnSale.Text = "Volver";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(255, 3);
            label4.Name = "label4";
            label4.Size = new Size(53, 18);
            label4.TabIndex = 124;
            label4.Text = "Banco:";
            // 
            // CoBanco
            // 
            CoBanco.DropDownStyle = ComboBoxStyle.DropDownList;
            CoBanco.FormattingEnabled = true;
            CoBanco.Location = new Point(255, 24);
            CoBanco.Name = "CoBanco";
            CoBanco.Size = new Size(180, 26);
            CoBanco.TabIndex = 2;
            // 
            // TxDescripcionDocPago
            // 
            TxDescripcionDocPago.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            TxDescripcionDocPago.Location = new Point(5, 83);
            TxDescripcionDocPago.Margin = new Padding(4);
            TxDescripcionDocPago.MaxLength = 400;
            TxDescripcionDocPago.Multiline = true;
            TxDescripcionDocPago.Name = "TxDescripcionDocPago";
            TxDescripcionDocPago.Size = new Size(400, 52);
            TxDescripcionDocPago.TabIndex = 6;
            // 
            // NuOperacion
            // 
            NuOperacion.Location = new Point(441, 24);
            NuOperacion.MaxLength = 100;
            NuOperacion.Name = "NuOperacion";
            NuOperacion.Size = new Size(120, 26);
            NuOperacion.TabIndex = 3;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(5, 61);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(93, 18);
            label8.TabIndex = 129;
            label8.Text = "Observación:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(441, 3);
            label5.Name = "label5";
            label5.Size = new Size(65, 18);
            label5.TabIndex = 125;
            label5.Text = "Número:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(3, 3);
            label9.Name = "label9";
            label9.Size = new Size(88, 18);
            label9.TabIndex = 128;
            label9.Text = "Medio Pago:";
            // 
            // FeOperacion
            // 
            FeOperacion.Location = new Point(129, 25);
            FeOperacion.Name = "FeOperacion";
            FeOperacion.Size = new Size(120, 26);
            FeOperacion.TabIndex = 1;
            // 
            // CoMedioPago
            // 
            CoMedioPago.DropDownStyle = ComboBoxStyle.DropDownList;
            CoMedioPago.FormattingEnabled = true;
            CoMedioPago.Location = new Point(3, 25);
            CoMedioPago.Name = "CoMedioPago";
            CoMedioPago.Size = new Size(120, 26);
            CoMedioPago.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(129, 3);
            label2.Name = "label2";
            label2.Size = new Size(52, 18);
            label2.TabIndex = 126;
            label2.Text = "Fecha:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(696, 3);
            label7.Name = "label7";
            label7.Size = new Size(54, 18);
            label7.TabIndex = 127;
            label7.Text = "Monto:";
            // 
            // SsMontoDocPago
            // 
            SsMontoDocPago.Location = new Point(696, 24);
            SsMontoDocPago.MaxLength = 22;
            SsMontoDocPago.Name = "SsMontoDocPago";
            SsMontoDocPago.Size = new Size(110, 26);
            SsMontoDocPago.TabIndex = 5;
            SsMontoDocPago.TextAlign = HorizontalAlignment.Right;
            // 
            // FrmVentaGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(944, 421);
            Controls.Add(TabVenta);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmVentaGetById";
            Text = "Venta";
            Load += FrmVentaById_Load;
            TabVenta.ResumeLayout(false);
            TabVentaVenta.ResumeLayout(false);
            TabVentaVenta.PerformLayout();
            groupBox4.ResumeLayout(false);
            TabVentaDocPago.ResumeLayout(false);
            TabVentaDocPago.PerformLayout();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Label label7;
        private Label label2;
        private Label label4;
        private TabControl TabVenta;
        private TabPage TabVentaDocPago;
        private TabPage TabVentaVenta;

        private Label SsMonto;
        private Label label25;
        private Mozo.Control.MzGrid GrdDocPago;
        private Label label1;
        private ComboBox CoTipoDocumentoTributario;
        private Label label6;
        private TextBox NuDocumento;
        private DateTimePicker FeDocumento;
        private TextBox TxDescripcion;
        private Label label3;
        private ComboBox CoBanco;
        private TextBox TxDescripcionDocPago;
        private TextBox NuOperacion;
        private Label label8;
        private Label label5;
        private Label label9;
        private DateTimePicker FeOperacion;
        private ComboBox CoMedioPago;
        private TextBox SsMontoDocPago;
        private GroupBox groupBox1;
        private Button BtnDocPagoGraba;
        private Button BtnSale;
        private GroupBox groupBox4;
        private Button BtnVentaGraba;
        private Button BtnVentaSale;
        private ComboBox comboBox1;
        private TextBox NuOperacion2;
        private Label label11;
        private Button BtnVentaRepetido;
        private Button BtnDocPagoRepetido;
    }
}
namespace Recaudacion
{
    partial class FrmPagoNuevo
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
            this.BtnGraba = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.TxtNuOperacion = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.CboBanco = new System.Windows.Forms.ComboBox();
            this.DtpFeOperacion = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.TxtSsMonto = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.BtbSale = new System.Windows.Forms.Button();
            this.DtpFeDocumento = new System.Windows.Forms.DateTimePicker();
            this.label7 = new System.Windows.Forms.Label();
            this.label6 = new System.Windows.Forms.Label();
            this.TxtNuDocumento = new System.Windows.Forms.TextBox();
            this.TxtDescripcion = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.TxtNuPagoFinal = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.TxtNuPagoInicial = new System.Windows.Forms.TextBox();
            this.CboTipoPago = new System.Windows.Forms.ComboBox();
            this.label11 = new System.Windows.Forms.Label();
            this.CboCoEstReg = new System.Windows.Forms.ComboBox();
            this.label12 = new System.Windows.Forms.Label();
            this.label13 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label14 = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.GrbBoleta = new System.Windows.Forms.GroupBox();
            this.DtpFeDocumentoCredito = new System.Windows.Forms.DateTimePicker();
            this.label17 = new System.Windows.Forms.Label();
            this.TxtNuDocumentoCredito = new System.Windows.Forms.TextBox();
            this.label16 = new System.Windows.Forms.Label();
            this.ChkBoletaCredito = new System.Windows.Forms.CheckBox();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label10 = new System.Windows.Forms.Label();
            this.GrbBoleta.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // BtnGraba
            // 
            this.BtnGraba.Location = new System.Drawing.Point(6, 22);
            this.BtnGraba.Name = "BtnGraba";
            this.BtnGraba.Size = new System.Drawing.Size(75, 23);
            this.BtnGraba.TabIndex = 38;
            this.BtnGraba.Text = "Grabar";
            this.BtnGraba.UseVisualStyleBackColor = true;
            this.BtnGraba.Click += new System.EventHandler(this.BtnGraba_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(322, 119);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(112, 15);
            this.label5.TabIndex = 30;
            this.label5.Text = "Número Operación:";
            // 
            // TxtNuOperacion
            // 
            this.TxtNuOperacion.Location = new System.Drawing.Point(322, 137);
            this.TxtNuOperacion.Name = "TxtNuOperacion";
            this.TxtNuOperacion.Size = new System.Drawing.Size(167, 23);
            this.TxtNuOperacion.TabIndex = 29;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(116, 82);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(43, 15);
            this.label4.TabIndex = 28;
            this.label4.Text = "Banco:";
            // 
            // CboBanco
            // 
            this.CboBanco.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboBanco.FormattingEnabled = true;
            this.CboBanco.Location = new System.Drawing.Point(190, 82);
            this.CboBanco.Name = "CboBanco";
            this.CboBanco.Size = new System.Drawing.Size(299, 23);
            this.CboBanco.TabIndex = 26;
            // 
            // DtpFeOperacion
            // 
            this.DtpFeOperacion.Location = new System.Drawing.Point(190, 137);
            this.DtpFeOperacion.Name = "DtpFeOperacion";
            this.DtpFeOperacion.Size = new System.Drawing.Size(125, 23);
            this.DtpFeOperacion.TabIndex = 43;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(116, 137);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(41, 15);
            this.label1.TabIndex = 44;
            this.label1.Text = "Fecha:";
            // 
            // TxtSsMonto
            // 
            this.TxtSsMonto.Location = new System.Drawing.Point(190, 172);
            this.TxtSsMonto.Name = "TxtSsMonto";
            this.TxtSsMonto.Size = new System.Drawing.Size(125, 23);
            this.TxtSsMonto.TabIndex = 48;
            this.TxtSsMonto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.TxtSsMonto.TextChanged += new System.EventHandler(this.TxtSsMonto_TextChanged);
            this.TxtSsMonto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtSsMonto_KeyPress);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(117, 175);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(46, 15);
            this.label3.TabIndex = 47;
            this.label3.Text = "Monto:";
            // 
            // BtbSale
            // 
            this.BtbSale.Location = new System.Drawing.Point(6, 51);
            this.BtbSale.Name = "BtbSale";
            this.BtbSale.Size = new System.Drawing.Size(75, 23);
            this.BtbSale.TabIndex = 49;
            this.BtbSale.Text = "Salir";
            this.BtbSale.UseVisualStyleBackColor = true;
            this.BtbSale.Click += new System.EventHandler(this.BtbSale_Click);
            // 
            // DtpFeDocumento
            // 
            this.DtpFeDocumento.Location = new System.Drawing.Point(190, 233);
            this.DtpFeDocumento.Name = "DtpFeDocumento";
            this.DtpFeDocumento.Size = new System.Drawing.Size(125, 23);
            this.DtpFeDocumento.TabIndex = 48;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Location = new System.Drawing.Point(321, 215);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(90, 15);
            this.label7.TabIndex = 47;
            this.label7.Text = "Serie - Número:";
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(185, 215);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(41, 15);
            this.label6.TabIndex = 46;
            this.label6.Text = "Fecha:";
            // 
            // TxtNuDocumento
            // 
            this.TxtNuDocumento.Location = new System.Drawing.Point(321, 233);
            this.TxtNuDocumento.Name = "TxtNuDocumento";
            this.TxtNuDocumento.Size = new System.Drawing.Size(167, 23);
            this.TxtNuDocumento.TabIndex = 44;
            // 
            // TxtDescripcion
            // 
            this.TxtDescripcion.Location = new System.Drawing.Point(116, 329);
            this.TxtDescripcion.Multiline = true;
            this.TxtDescripcion.Name = "TxtDescripcion";
            this.TxtDescripcion.Size = new System.Drawing.Size(381, 73);
            this.TxtDescripcion.TabIndex = 51;
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label8.Location = new System.Drawing.Point(11, 332);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(75, 15);
            this.label8.TabIndex = 52;
            this.label8.Text = "Descripción:";
            // 
            // TxtNuPagoFinal
            // 
            this.TxtNuPagoFinal.Location = new System.Drawing.Point(363, 29);
            this.TxtNuPagoFinal.Name = "TxtNuPagoFinal";
            this.TxtNuPagoFinal.Size = new System.Drawing.Size(55, 23);
            this.TxtNuPagoFinal.TabIndex = 59;
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label9.Location = new System.Drawing.Point(12, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(63, 15);
            this.label9.TabIndex = 58;
            this.label9.Text = "Concepto:";
            // 
            // TxtNuPagoInicial
            // 
            this.TxtNuPagoInicial.Location = new System.Drawing.Point(250, 29);
            this.TxtNuPagoInicial.Name = "TxtNuPagoInicial";
            this.TxtNuPagoInicial.Size = new System.Drawing.Size(61, 23);
            this.TxtNuPagoInicial.TabIndex = 57;
            // 
            // CboTipoPago
            // 
            this.CboTipoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboTipoPago.FormattingEnabled = true;
            this.CboTipoPago.Location = new System.Drawing.Point(119, 29);
            this.CboTipoPago.Name = "CboTipoPago";
            this.CboTipoPago.Size = new System.Drawing.Size(125, 23);
            this.CboTipoPago.TabIndex = 56;
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label11.Location = new System.Drawing.Point(9, 411);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(46, 15);
            this.label11.TabIndex = 61;
            this.label11.Text = "Estado:";
            // 
            // CboCoEstReg
            // 
            this.CboCoEstReg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboCoEstReg.FormattingEnabled = true;
            this.CboCoEstReg.Location = new System.Drawing.Point(116, 408);
            this.CboCoEstReg.Name = "CboCoEstReg";
            this.CboCoEstReg.Size = new System.Drawing.Size(125, 23);
            this.CboCoEstReg.TabIndex = 60;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Location = new System.Drawing.Point(250, 9);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(54, 15);
            this.label12.TabIndex = 62;
            this.label12.Text = "Número:";
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Location = new System.Drawing.Point(317, 32);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(40, 15);
            this.label13.TabIndex = 63;
            this.label13.Text = "Hasta:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(12, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(67, 15);
            this.label2.TabIndex = 64;
            this.label2.Text = "Operación:";
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label14.Location = new System.Drawing.Point(12, 216);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(46, 15);
            this.label14.TabIndex = 65;
            this.label14.Text = "Boleta:";
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Location = new System.Drawing.Point(116, 233);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(39, 15);
            this.label15.TabIndex = 66;
            this.label15.Text = "Venta:";
            // 
            // GrbBoleta
            // 
            this.GrbBoleta.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.GrbBoleta.Controls.Add(this.DtpFeDocumentoCredito);
            this.GrbBoleta.Controls.Add(this.label17);
            this.GrbBoleta.Controls.Add(this.TxtNuDocumentoCredito);
            this.GrbBoleta.Controls.Add(this.label16);
            this.GrbBoleta.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.GrbBoleta.Location = new System.Drawing.Point(185, 259);
            this.GrbBoleta.Margin = new System.Windows.Forms.Padding(0);
            this.GrbBoleta.Name = "GrbBoleta";
            this.GrbBoleta.Padding = new System.Windows.Forms.Padding(0);
            this.GrbBoleta.Size = new System.Drawing.Size(313, 67);
            this.GrbBoleta.TabIndex = 67;
            this.GrbBoleta.TabStop = false;
            // 
            // DtpFeDocumentoCredito
            // 
            this.DtpFeDocumentoCredito.Location = new System.Drawing.Point(5, 36);
            this.DtpFeDocumentoCredito.Name = "DtpFeDocumentoCredito";
            this.DtpFeDocumentoCredito.Size = new System.Drawing.Size(125, 23);
            this.DtpFeDocumentoCredito.TabIndex = 57;
            // 
            // label17
            // 
            this.label17.AutoSize = true;
            this.label17.Location = new System.Drawing.Point(138, 15);
            this.label17.Name = "label17";
            this.label17.Size = new System.Drawing.Size(90, 15);
            this.label17.TabIndex = 56;
            this.label17.Text = "Serie - Número:";
            // 
            // TxtNuDocumentoCredito
            // 
            this.TxtNuDocumentoCredito.Location = new System.Drawing.Point(141, 36);
            this.TxtNuDocumentoCredito.Name = "TxtNuDocumentoCredito";
            this.TxtNuDocumentoCredito.Size = new System.Drawing.Size(167, 23);
            this.TxtNuDocumentoCredito.TabIndex = 55;
            // 
            // label16
            // 
            this.label16.AutoSize = true;
            this.label16.Location = new System.Drawing.Point(3, 15);
            this.label16.Name = "label16";
            this.label16.Size = new System.Drawing.Size(41, 15);
            this.label16.TabIndex = 54;
            this.label16.Text = "Fecha:";
            // 
            // ChkBoletaCredito
            // 
            this.ChkBoletaCredito.AutoSize = true;
            this.ChkBoletaCredito.Location = new System.Drawing.Point(119, 270);
            this.ChkBoletaCredito.Name = "ChkBoletaCredito";
            this.ChkBoletaCredito.Size = new System.Drawing.Size(68, 19);
            this.ChkBoletaCredito.TabIndex = 68;
            this.ChkBoletaCredito.Text = "Credito:";
            this.ChkBoletaCredito.UseVisualStyleBackColor = true;
            this.ChkBoletaCredito.CheckedChanged += new System.EventHandler(this.ChkBoletaCredito_CheckedChanged);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BtbSale);
            this.groupBox1.Controls.Add(this.BtnGraba);
            this.groupBox1.Location = new System.Drawing.Point(517, 5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(89, 81);
            this.groupBox1.TabIndex = 69;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Botones";
            // 
            // label10
            // 
            this.label10.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label10.Location = new System.Drawing.Point(510, 9);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(1, 400);
            this.label10.TabIndex = 70;
            this.label10.Text = "Estado:";
            // 
            // FrmPagoNuevo
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(616, 440);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.ChkBoletaCredito);
            this.Controls.Add(this.GrbBoleta);
            this.Controls.Add(this.label15);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.DtpFeDocumento);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.TxtNuDocumento);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.CboCoEstReg);
            this.Controls.Add(this.TxtNuPagoFinal);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.TxtNuPagoInicial);
            this.Controls.Add(this.CboTipoPago);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.TxtDescripcion);
            this.Controls.Add(this.TxtSsMonto);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.DtpFeOperacion);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.TxtNuOperacion);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.CboBanco);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.HelpButton = true;
            this.Name = "FrmPagoNuevo";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pago";
            this.Load += new System.EventHandler(this.FrmPagoNuevo_Load);
            this.GrbBoleta.ResumeLayout(false);
            this.GrbBoleta.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private Button BtnGraba;
        private Label label5;
        private TextBox TxtNuOperacion;
        private Label label4;
        private ComboBox CboBanco;
        private DateTimePicker DtpFeOperacion;
        private Label label1;
        private TextBox TxtSsMonto;
        private Label label3;
        private Button BtbSale;
        private Label label7;
        private Label label6;
        private TextBox TxtNuDocumento;
        private TextBox TxtDescripcion;
        private Label label8;
        private DateTimePicker DtpFeDocumento;
        private GroupBox groupBox2;
        private TextBox TxtNuPagoFinal;
        private Label label9;
        private TextBox TxtNuPagoInicial;
        private ComboBox CboTipoPago;
        private Label label11;
        private ComboBox CboCoEstReg;
        private Label label12;
        private Label label13;
        private Label label2;
        private Label label14;
        private Label label15;
        private GroupBox GrbBoleta;
        private Label label17;
        private TextBox TxtNuDocumentoCredito;
        private Label label16;
        private CheckBox ChkBoletaCredito;
        private DateTimePicker DtpFeDocumentoCredito;
        private GroupBox groupBox1;
        private Label label10;
    }
}
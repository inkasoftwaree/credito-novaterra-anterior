namespace Logistica.Credito.CreditoAbogado
{
    partial class FrmCreditoGetById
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
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.BtnSale = new System.Windows.Forms.Button();
            this.BtnCreditoGraba = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.LblDNI = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.CoCliente = new Logistica.Maestro.Persona.Control.PersonaBusca();
            this.CoModoPago = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.SsCostoTotal = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.CoLote = new System.Windows.Forms.ComboBox();
            this.LblArea = new System.Windows.Forms.Label();
            this.label15 = new System.Windows.Forms.Label();
            this.CoManzana = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.LblLote = new System.Windows.Forms.Label();
            this.GrdDocPago = new Mozo.Control.MzGridMasterDetail();
            this.groupBox4.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.BtnSale);
            this.groupBox4.Controls.Add(this.BtnCreditoGraba);
            this.groupBox4.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox4.Location = new System.Drawing.Point(1118, 0);
            this.groupBox4.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox4.Size = new System.Drawing.Size(115, 584);
            this.groupBox4.TabIndex = 86;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "Opciones";
            // 
            // BtnSale
            // 
            this.BtnSale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnSale.Location = new System.Drawing.Point(8, 546);
            this.BtnSale.Margin = new System.Windows.Forms.Padding(4);
            this.BtnSale.Name = "BtnSale";
            this.BtnSale.Size = new System.Drawing.Size(100, 30);
            this.BtnSale.TabIndex = 86;
            this.BtnSale.Text = "Salir";
            this.BtnSale.UseVisualStyleBackColor = true;
            this.BtnSale.Click += new System.EventHandler(this.BtnSale_Click);
            // 
            // BtnCreditoGraba
            // 
            this.BtnCreditoGraba.Location = new System.Drawing.Point(8, 24);
            this.BtnCreditoGraba.Margin = new System.Windows.Forms.Padding(4);
            this.BtnCreditoGraba.Name = "BtnCreditoGraba";
            this.BtnCreditoGraba.Size = new System.Drawing.Size(100, 30);
            this.BtnCreditoGraba.TabIndex = 7;
            this.BtnCreditoGraba.Text = "Grabar";
            this.BtnCreditoGraba.UseVisualStyleBackColor = true;
            this.BtnCreditoGraba.Click += new System.EventHandler(this.BtnCreditoGraba_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.LblDNI);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.CoCliente);
            this.groupBox2.Controls.Add(this.CoModoPago);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Location = new System.Drawing.Point(13, 98);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox2.Size = new System.Drawing.Size(1090, 81);
            this.groupBox2.TabIndex = 89;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Venta:";
            // 
            // LblDNI
            // 
            this.LblDNI.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LblDNI.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.LblDNI.ForeColor = System.Drawing.Color.Black;
            this.LblDNI.ImageAlign = System.Drawing.ContentAlignment.MiddleLeft;
            this.LblDNI.Location = new System.Drawing.Point(133, 42);
            this.LblDNI.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblDNI.Name = "LblDNI";
            this.LblDNI.Size = new System.Drawing.Size(170, 26);
            this.LblDNI.TabIndex = 90;
            this.LblDNI.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label4.Location = new System.Drawing.Point(134, 18);
            this.label4.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(88, 18);
            this.label4.TabIndex = 89;
            this.label4.Text = "Documento:";
            // 
            // CoCliente
            // 
            this.CoCliente.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.CoCliente.Location = new System.Drawing.Point(317, 42);
            this.CoCliente.Name = "CoCliente";
            this.CoCliente.Size = new System.Drawing.Size(350, 26);
            this.CoCliente.TabIndex = 82;
            this.CoCliente.TipoPersona = null;
            // 
            // CoModoPago
            // 
            this.CoModoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CoModoPago.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.CoModoPago.FormattingEnabled = true;
            this.CoModoPago.Location = new System.Drawing.Point(5, 42);
            this.CoModoPago.Margin = new System.Windows.Forms.Padding(4);
            this.CoModoPago.Name = "CoModoPago";
            this.CoModoPago.Size = new System.Drawing.Size(120, 26);
            this.CoModoPago.TabIndex = 3;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label7.Location = new System.Drawing.Point(6, 18);
            this.label7.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(86, 18);
            this.label7.TabIndex = 69;
            this.label7.Text = "Modo Pago:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(317, 23);
            this.label2.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(65, 18);
            this.label2.TabIndex = 5;
            this.label2.Text = "Cliente:";
            // 
            // SsCostoTotal
            // 
            this.SsCostoTotal.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.SsCostoTotal.Location = new System.Drawing.Point(394, 45);
            this.SsCostoTotal.Margin = new System.Windows.Forms.Padding(4);
            this.SsCostoTotal.Name = "SsCostoTotal";
            this.SsCostoTotal.Size = new System.Drawing.Size(120, 26);
            this.SsCostoTotal.TabIndex = 5;
            this.SsCostoTotal.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label12.Location = new System.Drawing.Point(395, 24);
            this.label12.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(102, 18);
            this.label12.TabIndex = 79;
            this.label12.Text = "Valor vivienda:";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.CoLote);
            this.groupBox1.Controls.Add(this.LblArea);
            this.groupBox1.Controls.Add(this.SsCostoTotal);
            this.groupBox1.Controls.Add(this.label15);
            this.groupBox1.Controls.Add(this.label12);
            this.groupBox1.Controls.Add(this.CoManzana);
            this.groupBox1.Controls.Add(this.label5);
            this.groupBox1.Controls.Add(this.LblLote);
            this.groupBox1.Location = new System.Drawing.Point(13, 13);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(4);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(4);
            this.groupBox1.Size = new System.Drawing.Size(1090, 82);
            this.groupBox1.TabIndex = 88;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Inmueble:";
            // 
            // CoLote
            // 
            this.CoLote.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CoLote.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.CoLote.FormattingEnabled = true;
            this.CoLote.Location = new System.Drawing.Point(136, 45);
            this.CoLote.Margin = new System.Windows.Forms.Padding(4);
            this.CoLote.Name = "CoLote";
            this.CoLote.Size = new System.Drawing.Size(120, 26);
            this.CoLote.TabIndex = 2;
            this.CoLote.SelectedIndexChanged += new System.EventHandler(this.CoLote_SelectedIndexChanged);
            // 
            // LblArea
            // 
            this.LblArea.BorderStyle = System.Windows.Forms.BorderStyle.Fixed3D;
            this.LblArea.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.LblArea.ForeColor = System.Drawing.Color.Black;
            this.LblArea.Location = new System.Drawing.Point(267, 45);
            this.LblArea.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblArea.Name = "LblArea";
            this.LblArea.Size = new System.Drawing.Size(120, 26);
            this.LblArea.TabIndex = 84;
            this.LblArea.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // label15
            // 
            this.label15.AutoSize = true;
            this.label15.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label15.Location = new System.Drawing.Point(268, 21);
            this.label15.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label15.Name = "label15";
            this.label15.Size = new System.Drawing.Size(73, 18);
            this.label15.TabIndex = 81;
            this.label15.Text = "Área Mt2:";
            // 
            // CoManzana
            // 
            this.CoManzana.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CoManzana.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.CoManzana.FormattingEnabled = true;
            this.CoManzana.Location = new System.Drawing.Point(7, 45);
            this.CoManzana.Margin = new System.Windows.Forms.Padding(5);
            this.CoManzana.Name = "CoManzana";
            this.CoManzana.Size = new System.Drawing.Size(120, 26);
            this.CoManzana.TabIndex = 0;
            this.CoManzana.Tag = "Seleccione la Manzana";
            this.CoManzana.SelectedIndexChanged += new System.EventHandler(this.CoManzana_SelectedIndexChanged);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(8, 23);
            this.label5.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(72, 18);
            this.label5.TabIndex = 65;
            this.label5.Text = "Manzana:";
            // 
            // LblLote
            // 
            this.LblLote.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.LblLote.ImageAlign = System.Drawing.ContentAlignment.MiddleRight;
            this.LblLote.Location = new System.Drawing.Point(136, 21);
            this.LblLote.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.LblLote.Name = "LblLote";
            this.LblLote.Size = new System.Drawing.Size(67, 25);
            this.LblLote.TabIndex = 86;
            this.LblLote.Text = "Lote:";
            this.LblLote.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // GrdDocPago
            // 
            this.GrdDocPago.Location = new System.Drawing.Point(9, 183);
            this.GrdDocPago.Margin = new System.Windows.Forms.Padding(0);
            this.GrdDocPago.Name = "GrdDocPago";
            this.GrdDocPago.SettingMaster = null;
            this.GrdDocPago.Size = new System.Drawing.Size(1094, 393);
            this.GrdDocPago.TabIndex = 90;
            // 
            // FrmCreditoGetById
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1233, 584);
            this.Controls.Add(this.GrdDocPago);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.groupBox4);
            this.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmCreditoGetById";
            this.Text = "Credito";
            this.Load += new System.EventHandler(this.FrmCreditoGetById_Load);
            this.groupBox4.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion
        private TabPage TabCreditoCambioTitularidad;
        private TabPage TabCuota;
        private Button BtnCuotaNuevo;
        private GroupBox groupBox4;
        private Button BtnSale;
        private Button BtnCreditoGraba;
        private GroupBox groupBox2;
        private Maestro.Persona.Control.PersonaBusca CoCliente;
        private ComboBox CoModoPago;
        private Label label7;
        private Label label2;
        private TextBox SsCostoTotal;
        private Label label12;
        private GroupBox groupBox1;
        private ComboBox CoLote;
        private Label label15;
        private ComboBox CoManzana;
        private Label label5;
        private Label LblLote;       
        private Label label3;
        private Label LblArea;
        private Label LblDNI;
        private Label label4;
        private Mozo.Control.MzGridMasterDetail GrdDocPago;
    }
}
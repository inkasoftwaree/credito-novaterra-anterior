namespace Recaudacion
{
    partial class FrmNuevoCredito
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
            this.components = new System.ComponentModel.Container();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.TxtSsMonto = new System.Windows.Forms.TextBox();
            this.BtnGraba = new System.Windows.Forms.Button();
            this.BtnBuscaCliente = new System.Windows.Forms.Button();
            this.TxtCliente = new System.Windows.Forms.TextBox();
            this.CboVendedor = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.BtnNuevoPago = new System.Windows.Forms.Button();
            this.DgvPagos = new System.Windows.Forms.DataGridView();
            this.contextMenuStrip1 = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.BtnDocPagoEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.BtnDocPagoDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.BtnSale = new System.Windows.Forms.Button();
            this.BtnExporta = new System.Windows.Forms.Button();
            this.GpbCambioTitularidad = new System.Windows.Forms.GroupBox();
            this.BtnCambioTituloNuevo = new System.Windows.Forms.Button();
            this.DgvCambioTitularidad = new System.Windows.Forms.DataGridView();
            this.CboCoEstReg = new System.Windows.Forms.ComboBox();
            this.label5 = new System.Windows.Forms.Label();
            this.TxtTotalPago = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.CboManzana = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.CboLote = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.CboEtapa = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.label9 = new System.Windows.Forms.Label();
            this.label11 = new System.Windows.Forms.Label();
            this.LblNuRegistro = new System.Windows.Forms.Label();
            this.LblTituloGrillaPago = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.label12 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DgvPagos)).BeginInit();
            this.contextMenuStrip1.SuspendLayout();
            this.GpbCambioTitularidad.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.DgvCambioTitularidad)).BeginInit();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(11, 66);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(49, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Cliente:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(476, 25);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(92, 15);
            this.label4.TabIndex = 5;
            this.label4.Text = "Suma acordada:";
            // 
            // TxtSsMonto
            // 
            this.TxtSsMonto.Location = new System.Drawing.Point(574, 22);
            this.TxtSsMonto.Name = "TxtSsMonto";
            this.TxtSsMonto.Size = new System.Drawing.Size(109, 23);
            this.TxtSsMonto.TabIndex = 6;
            this.TxtSsMonto.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            this.TxtSsMonto.TextChanged += new System.EventHandler(this.TxtSsPrecio_TextChanged);
            this.TxtSsMonto.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtSsPrecio_KeyPress);
            // 
            // BtnGraba
            // 
            this.BtnGraba.Location = new System.Drawing.Point(6, 22);
            this.BtnGraba.Name = "BtnGraba";
            this.BtnGraba.Size = new System.Drawing.Size(77, 23);
            this.BtnGraba.TabIndex = 17;
            this.BtnGraba.Text = "Grabar";
            this.BtnGraba.UseVisualStyleBackColor = true;
            this.BtnGraba.Click += new System.EventHandler(this.BtnGraba_Click);
            // 
            // BtnBuscaCliente
            // 
            this.BtnBuscaCliente.Location = new System.Drawing.Point(356, 58);
            this.BtnBuscaCliente.Name = "BtnBuscaCliente";
            this.BtnBuscaCliente.Size = new System.Drawing.Size(32, 23);
            this.BtnBuscaCliente.TabIndex = 19;
            this.BtnBuscaCliente.Text = "...";
            this.BtnBuscaCliente.UseVisualStyleBackColor = true;
            this.BtnBuscaCliente.Click += new System.EventHandler(this.BtnBuscaCliente_Click);
            // 
            // TxtCliente
            // 
            this.TxtCliente.Location = new System.Drawing.Point(76, 63);
            this.TxtCliente.Name = "TxtCliente";
            this.TxtCliente.ReadOnly = true;
            this.TxtCliente.Size = new System.Drawing.Size(274, 23);
            this.TxtCliente.TabIndex = 20;
            // 
            // CboVendedor
            // 
            this.CboVendedor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboVendedor.FormattingEnabled = true;
            this.CboVendedor.Location = new System.Drawing.Point(76, 101);
            this.CboVendedor.Name = "CboVendedor";
            this.CboVendedor.Size = new System.Drawing.Size(312, 23);
            this.CboVendedor.TabIndex = 25;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label7.Location = new System.Drawing.Point(9, 101);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(64, 15);
            this.label7.TabIndex = 24;
            this.label7.Text = "Vendedor:";
            // 
            // BtnNuevoPago
            // 
            this.BtnNuevoPago.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnNuevoPago.Location = new System.Drawing.Point(745, 296);
            this.BtnNuevoPago.Name = "BtnNuevoPago";
            this.BtnNuevoPago.Size = new System.Drawing.Size(118, 23);
            this.BtnNuevoPago.TabIndex = 20;
            this.BtnNuevoPago.Text = "Nuevo Pago";
            this.BtnNuevoPago.UseVisualStyleBackColor = true;
            this.BtnNuevoPago.Click += new System.EventHandler(this.BtnNuevoPago_Click);
            // 
            // DgvPagos
            // 
            this.DgvPagos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DgvPagos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvPagos.ContextMenuStrip = this.contextMenuStrip1;
            this.DgvPagos.Location = new System.Drawing.Point(-2, 325);
            this.DgvPagos.Name = "DgvPagos";
            this.DgvPagos.RowTemplate.Height = 25;
            this.DgvPagos.Size = new System.Drawing.Size(877, 320);
            this.DgvPagos.TabIndex = 0;
            // 
            // contextMenuStrip1
            // 
            this.contextMenuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.BtnDocPagoEdit,
            this.BtnDocPagoDelete});
            this.contextMenuStrip1.Name = "contextMenuStrip1";
            this.contextMenuStrip1.Size = new System.Drawing.Size(118, 48);
            // 
            // BtnDocPagoEdit
            // 
            this.BtnDocPagoEdit.Name = "BtnDocPagoEdit";
            this.BtnDocPagoEdit.Size = new System.Drawing.Size(117, 22);
            this.BtnDocPagoEdit.Text = "Editar";
            this.BtnDocPagoEdit.Click += new System.EventHandler(this.BtnDocPagoEdit_Click);
            // 
            // BtnDocPagoDelete
            // 
            this.BtnDocPagoDelete.Name = "BtnDocPagoDelete";
            this.BtnDocPagoDelete.Size = new System.Drawing.Size(117, 22);
            this.BtnDocPagoDelete.Text = "Eliminar";
            this.BtnDocPagoDelete.Click += new System.EventHandler(this.borarToolStripMenuItem_Click);
            // 
            // BtnSale
            // 
            this.BtnSale.Location = new System.Drawing.Point(6, 83);
            this.BtnSale.Name = "BtnSale";
            this.BtnSale.Size = new System.Drawing.Size(77, 23);
            this.BtnSale.TabIndex = 27;
            this.BtnSale.Text = "Salir";
            this.BtnSale.UseVisualStyleBackColor = true;
            this.BtnSale.Click += new System.EventHandler(this.BtnSale_Click);
            // 
            // BtnExporta
            // 
            this.BtnExporta.Location = new System.Drawing.Point(6, 54);
            this.BtnExporta.Name = "BtnExporta";
            this.BtnExporta.Size = new System.Drawing.Size(77, 23);
            this.BtnExporta.TabIndex = 50;
            this.BtnExporta.Text = "Exportar";
            this.BtnExporta.UseVisualStyleBackColor = true;
            this.BtnExporta.Click += new System.EventHandler(this.BtnExporta_Click);
            // 
            // GpbCambioTitularidad
            // 
            this.GpbCambioTitularidad.Controls.Add(this.BtnCambioTituloNuevo);
            this.GpbCambioTitularidad.Controls.Add(this.DgvCambioTitularidad);
            this.GpbCambioTitularidad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.GpbCambioTitularidad.Location = new System.Drawing.Point(12, 137);
            this.GpbCambioTitularidad.Name = "GpbCambioTitularidad";
            this.GpbCambioTitularidad.Size = new System.Drawing.Size(376, 158);
            this.GpbCambioTitularidad.TabIndex = 54;
            this.GpbCambioTitularidad.TabStop = false;
            this.GpbCambioTitularidad.Text = "Cambio de Titularidad";
            // 
            // BtnCambioTituloNuevo
            // 
            this.BtnCambioTituloNuevo.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.BtnCambioTituloNuevo.Location = new System.Drawing.Point(287, 16);
            this.BtnCambioTituloNuevo.Name = "BtnCambioTituloNuevo";
            this.BtnCambioTituloNuevo.Size = new System.Drawing.Size(83, 23);
            this.BtnCambioTituloNuevo.TabIndex = 55;
            this.BtnCambioTituloNuevo.Text = "Cambiar";
            this.BtnCambioTituloNuevo.UseVisualStyleBackColor = true;
            this.BtnCambioTituloNuevo.Click += new System.EventHandler(this.BtnCambioTituloNuevo_Click);
            // 
            // DgvCambioTitularidad
            // 
            this.DgvCambioTitularidad.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgvCambioTitularidad.Location = new System.Drawing.Point(6, 45);
            this.DgvCambioTitularidad.Name = "DgvCambioTitularidad";
            this.DgvCambioTitularidad.RowTemplate.Height = 25;
            this.DgvCambioTitularidad.Size = new System.Drawing.Size(364, 107);
            this.DgvCambioTitularidad.TabIndex = 54;
            this.DgvCambioTitularidad.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgvCambioTitularidad_CellContentClick);
            // 
            // CboCoEstReg
            // 
            this.CboCoEstReg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboCoEstReg.FormattingEnabled = true;
            this.CboCoEstReg.Location = new System.Drawing.Point(476, 114);
            this.CboCoEstReg.Name = "CboCoEstReg";
            this.CboCoEstReg.Size = new System.Drawing.Size(109, 23);
            this.CboCoEstReg.TabIndex = 55;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label5.Location = new System.Drawing.Point(409, 118);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(46, 15);
            this.label5.TabIndex = 56;
            this.label5.Text = "Estado:";
            // 
            // TxtTotalPago
            // 
            this.TxtTotalPago.Location = new System.Drawing.Point(574, 58);
            this.TxtTotalPago.Name = "TxtTotalPago";
            this.TxtTotalPago.ReadOnly = true;
            this.TxtTotalPago.Size = new System.Drawing.Size(110, 23);
            this.TxtTotalPago.TabIndex = 58;
            this.TxtTotalPago.TextAlign = System.Windows.Forms.HorizontalAlignment.Right;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Location = new System.Drawing.Point(476, 58);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(92, 15);
            this.label6.TabIndex = 57;
            this.label6.Text = "Total cancelado:";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label8.Location = new System.Drawing.Point(11, 9);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(35, 15);
            this.label8.TabIndex = 59;
            this.label8.Text = "Lote:";
            // 
            // CboManzana
            // 
            this.CboManzana.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboManzana.FormattingEnabled = true;
            this.CboManzana.Location = new System.Drawing.Point(182, 25);
            this.CboManzana.Name = "CboManzana";
            this.CboManzana.Size = new System.Drawing.Size(100, 23);
            this.CboManzana.TabIndex = 65;
            this.CboManzana.SelectedIndexChanged += new System.EventHandler(this.CboManzana_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(182, 7);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(58, 15);
            this.label10.TabIndex = 64;
            this.label10.Text = "Manzana:";
            // 
            // CboLote
            // 
            this.CboLote.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboLote.FormattingEnabled = true;
            this.CboLote.Location = new System.Drawing.Point(288, 25);
            this.CboLote.Name = "CboLote";
            this.CboLote.Size = new System.Drawing.Size(100, 23);
            this.CboLote.TabIndex = 63;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(287, 7);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(54, 15);
            this.label3.TabIndex = 62;
            this.label3.Text = "Número:";
            // 
            // CboEtapa
            // 
            this.CboEtapa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboEtapa.FormattingEnabled = true;
            this.CboEtapa.Location = new System.Drawing.Point(76, 25);
            this.CboEtapa.Name = "CboEtapa";
            this.CboEtapa.Size = new System.Drawing.Size(100, 23);
            this.CboEtapa.TabIndex = 61;
            this.CboEtapa.SelectedIndexChanged += new System.EventHandler(this.CboEtapa_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(76, 7);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 15);
            this.label2.TabIndex = 60;
            this.label2.Text = "Etapa:";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label9.Location = new System.Drawing.Point(407, 7);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(52, 15);
            this.label9.TabIndex = 66;
            this.label9.Text = "Montos:";
            // 
            // label11
            // 
            this.label11.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label11.Location = new System.Drawing.Point(400, 9);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(1, 286);
            this.label11.TabIndex = 67;
            this.label11.Text = "Estado:";
            // 
            // LblNuRegistro
            // 
            this.LblNuRegistro.AutoSize = true;
            this.LblNuRegistro.Location = new System.Drawing.Point(9, 307);
            this.LblNuRegistro.Name = "LblNuRegistro";
            this.LblNuRegistro.Size = new System.Drawing.Size(64, 15);
            this.LblNuRegistro.TabIndex = 68;
            this.LblNuRegistro.Text = "0 Registros";
            // 
            // LblTituloGrillaPago
            // 
            this.LblTituloGrillaPago.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.LblTituloGrillaPago.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.LblTituloGrillaPago.Location = new System.Drawing.Point(368, 298);
            this.LblTituloGrillaPago.Name = "LblTituloGrillaPago";
            this.LblTituloGrillaPago.Size = new System.Drawing.Size(158, 25);
            this.LblTituloGrillaPago.TabIndex = 69;
            this.LblTituloGrillaPago.Text = "Lista de Pagos";
            this.LblTituloGrillaPago.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BtnGraba);
            this.groupBox1.Controls.Add(this.BtnSale);
            this.groupBox1.Controls.Add(this.BtnExporta);
            this.groupBox1.Location = new System.Drawing.Point(747, 12);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(91, 112);
            this.groupBox1.TabIndex = 70;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Botones";
            // 
            // label12
            // 
            this.label12.BackColor = System.Drawing.SystemColors.ActiveCaptionText;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.label12.Location = new System.Drawing.Point(738, 12);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(1, 286);
            this.label12.TabIndex = 71;
            this.label12.Text = "Estado:";
            // 
            // FrmNuevoCredito
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.ClientSize = new System.Drawing.Size(877, 646);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.LblNuRegistro);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.CboManzana);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.CboLote);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.CboEtapa);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.DgvPagos);
            this.Controls.Add(this.BtnNuevoPago);
            this.Controls.Add(this.TxtTotalPago);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.CboCoEstReg);
            this.Controls.Add(this.GpbCambioTitularidad);
            this.Controls.Add(this.CboVendedor);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.TxtCliente);
            this.Controls.Add(this.BtnBuscaCliente);
            this.Controls.Add(this.TxtSsMonto);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.LblTituloGrillaPago);
            this.Name = "FrmNuevoCredito";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Nuevo Credito";
            this.Load += new System.EventHandler(this.FrmNuevoCredito_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DgvPagos)).EndInit();
            this.contextMenuStrip1.ResumeLayout(false);
            this.GpbCambioTitularidad.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.DgvCambioTitularidad)).EndInit();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label1;
        private Label label4;
        private TextBox TxtSsMonto;
        private Button BtnGraba;
        private Button BtnBuscaCliente;
        private TextBox TxtCliente;
        private ComboBox CboVendedor;
        private Label label7;
        private Button BtnNuevoPago;
        private DataGridView DgvPagos;
        private Button BtnSale;
        private ContextMenuStrip contextMenuStrip1;
        private ToolStripMenuItem BtnDocPagoEdit;
        private ToolStripMenuItem BtnDocPagoDelete;
        private Button BtnExporta;
        private GroupBox GpbCambioTitularidad;
        private Button BtnCambioTituloNuevo;
        private DataGridView DgvCambioTitularidad;
        private ComboBox CboCoEstReg;
        private Label label5;
        private TextBox TxtTotalPago;
        private Label label6;
        private Label label8;
        private ComboBox CboManzana;
        private Label label10;
        private ComboBox CboLote;
        private Label label3;
        private ComboBox CboEtapa;
        private Label label2;
        private Label label9;
        private Label label11;
        private Label LblNuRegistro;
        private Label LblTituloGrillaPago;
        private GroupBox groupBox1;
        private Label label12;
    }
}
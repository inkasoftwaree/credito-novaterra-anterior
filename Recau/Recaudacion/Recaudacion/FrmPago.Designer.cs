namespace Recaudacion
{
    partial class FrmPago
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
            this.OptCreditoAndPago = new System.Windows.Forms.RadioButton();
            this.DgwPagos = new System.Windows.Forms.DataGridView();
            this.MenuDgvPago = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.BtnCreditoEdit = new System.Windows.Forms.ToolStripMenuItem();
            this.BtnCreditoDelete = new System.Windows.Forms.ToolStripMenuItem();
            this.BtnNuevoCreditoPago = new System.Windows.Forms.Button();
            this.BtnBuscaCredito = new System.Windows.Forms.Button();
            this.CboManzana = new System.Windows.Forms.ComboBox();
            this.label10 = new System.Windows.Forms.Label();
            this.CboLote = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.CboEtapa = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.TxtNoInputSearch = new System.Windows.Forms.TextBox();
            this.label8 = new System.Windows.Forms.Label();
            this.LblFecha1 = new System.Windows.Forms.Label();
            this.DtpFeInicial = new System.Windows.Forms.DateTimePicker();
            this.LblFecha2 = new System.Windows.Forms.Label();
            this.DtpFeFinal = new System.Windows.Forms.DateTimePicker();
            this.BtnExporta = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.CboCoEstReg = new System.Windows.Forms.ComboBox();
            this.OptCredito = new System.Windows.Forms.RadioButton();
            this.LblRowCount = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.DgwPagos)).BeginInit();
            this.MenuDgvPago.SuspendLayout();
            this.SuspendLayout();
            // 
            // OptCreditoAndPago
            // 
            this.OptCreditoAndPago.AutoSize = true;
            this.OptCreditoAndPago.Location = new System.Drawing.Point(1301, 23);
            this.OptCreditoAndPago.Name = "OptCreditoAndPago";
            this.OptCreditoAndPago.Size = new System.Drawing.Size(61, 19);
            this.OptCreditoAndPago.TabIndex = 59;
            this.OptCreditoAndPago.Text = "Detalle";
            this.OptCreditoAndPago.UseVisualStyleBackColor = true;
            this.OptCreditoAndPago.CheckedChanged += new System.EventHandler(this.OptCreditoAndPago_CheckedChanged);
            // 
            // DgwPagos
            // 
            this.DgwPagos.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.DgwPagos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.DgwPagos.ContextMenuStrip = this.MenuDgvPago;
            this.DgwPagos.Location = new System.Drawing.Point(2, 68);
            this.DgwPagos.Name = "DgwPagos";
            this.DgwPagos.RowTemplate.Height = 25;
            this.DgwPagos.Size = new System.Drawing.Size(1481, 550);
            this.DgwPagos.TabIndex = 0;
            this.DgwPagos.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.DgwPagos_CellContentClick);
            // 
            // MenuDgvPago
            // 
            this.MenuDgvPago.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.BtnCreditoEdit,
            this.BtnCreditoDelete});
            this.MenuDgvPago.Name = "MenuDgvPago";
            this.MenuDgvPago.Size = new System.Drawing.Size(108, 48);
            // 
            // BtnCreditoEdit
            // 
            this.BtnCreditoEdit.Name = "BtnCreditoEdit";
            this.BtnCreditoEdit.Size = new System.Drawing.Size(107, 22);
            this.BtnCreditoEdit.Text = "Editar";
            this.BtnCreditoEdit.Click += new System.EventHandler(this.BtnCreditoEdit_Click);
            // 
            // BtnCreditoDelete
            // 
            this.BtnCreditoDelete.Name = "BtnCreditoDelete";
            this.BtnCreditoDelete.Size = new System.Drawing.Size(107, 22);
            this.BtnCreditoDelete.Text = "Delete";
            this.BtnCreditoDelete.Click += new System.EventHandler(this.deleteToolStripMenuItem_Click);
            // 
            // BtnNuevoCreditoPago
            // 
            this.BtnNuevoCreditoPago.Location = new System.Drawing.Point(974, 23);
            this.BtnNuevoCreditoPago.Name = "BtnNuevoCreditoPago";
            this.BtnNuevoCreditoPago.Size = new System.Drawing.Size(115, 23);
            this.BtnNuevoCreditoPago.TabIndex = 1;
            this.BtnNuevoCreditoPago.Text = "Nuevo Credito";
            this.BtnNuevoCreditoPago.UseVisualStyleBackColor = true;
            this.BtnNuevoCreditoPago.Click += new System.EventHandler(this.BtnNuevoPago_Click);
            // 
            // BtnBuscaCredito
            // 
            this.BtnBuscaCredito.Location = new System.Drawing.Point(852, 23);
            this.BtnBuscaCredito.Name = "BtnBuscaCredito";
            this.BtnBuscaCredito.Size = new System.Drawing.Size(115, 23);
            this.BtnBuscaCredito.TabIndex = 2;
            this.BtnBuscaCredito.Text = "Buscar Creditos";
            this.BtnBuscaCredito.UseVisualStyleBackColor = true;
            this.BtnBuscaCredito.Click += new System.EventHandler(this.BtnBuscaCredito_Click);
            // 
            // CboManzana
            // 
            this.CboManzana.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboManzana.FormattingEnabled = true;
            this.CboManzana.Location = new System.Drawing.Point(101, 24);
            this.CboManzana.Name = "CboManzana";
            this.CboManzana.Size = new System.Drawing.Size(87, 23);
            this.CboManzana.TabIndex = 29;
            this.CboManzana.SelectedIndexChanged += new System.EventHandler(this.CboManzana_SelectedIndexChanged);
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Location = new System.Drawing.Point(101, 6);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(58, 15);
            this.label10.TabIndex = 28;
            this.label10.Text = "Manzana:";
            // 
            // CboLote
            // 
            this.CboLote.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboLote.FormattingEnabled = true;
            this.CboLote.Location = new System.Drawing.Point(210, 24);
            this.CboLote.Name = "CboLote";
            this.CboLote.Size = new System.Drawing.Size(76, 23);
            this.CboLote.TabIndex = 27;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(210, 8);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(33, 15);
            this.label3.TabIndex = 26;
            this.label3.Text = "Lote:";
            // 
            // CboEtapa
            // 
            this.CboEtapa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboEtapa.FormattingEnabled = true;
            this.CboEtapa.Location = new System.Drawing.Point(12, 24);
            this.CboEtapa.Name = "CboEtapa";
            this.CboEtapa.Size = new System.Drawing.Size(72, 23);
            this.CboEtapa.TabIndex = 25;
            this.CboEtapa.SelectedIndexChanged += new System.EventHandler(this.CboEtapa_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(12, 6);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(39, 15);
            this.label2.TabIndex = 24;
            this.label2.Text = "Etapa:";
            // 
            // TxtNoInputSearch
            // 
            this.TxtNoInputSearch.Location = new System.Drawing.Point(396, 24);
            this.TxtNoInputSearch.Name = "TxtNoInputSearch";
            this.TxtNoInputSearch.Size = new System.Drawing.Size(136, 23);
            this.TxtNoInputSearch.TabIndex = 31;
            this.TxtNoInputSearch.TextChanged += new System.EventHandler(this.TxtNoInputSearch_TextChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Location = new System.Drawing.Point(396, 6);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(45, 15);
            this.label8.TabIndex = 30;
            this.label8.Text = "Buscar:";
            // 
            // LblFecha1
            // 
            this.LblFecha1.AutoSize = true;
            this.LblFecha1.Location = new System.Drawing.Point(563, 6);
            this.LblFecha1.Name = "LblFecha1";
            this.LblFecha1.Size = new System.Drawing.Size(60, 15);
            this.LblFecha1.TabIndex = 46;
            this.LblFecha1.Text = "Fecha del:";
            // 
            // DtpFeInicial
            // 
            this.DtpFeInicial.Checked = false;
            this.DtpFeInicial.Location = new System.Drawing.Point(563, 24);
            this.DtpFeInicial.Name = "DtpFeInicial";
            this.DtpFeInicial.ShowCheckBox = true;
            this.DtpFeInicial.Size = new System.Drawing.Size(125, 23);
            this.DtpFeInicial.TabIndex = 45;
            // 
            // LblFecha2
            // 
            this.LblFecha2.AutoSize = true;
            this.LblFecha2.Location = new System.Drawing.Point(703, 6);
            this.LblFecha2.Name = "LblFecha2";
            this.LblFecha2.Size = new System.Drawing.Size(19, 15);
            this.LblFecha2.TabIndex = 47;
            this.LblFecha2.Text = "al:";
            // 
            // DtpFeFinal
            // 
            this.DtpFeFinal.Checked = false;
            this.DtpFeFinal.Location = new System.Drawing.Point(703, 24);
            this.DtpFeFinal.Name = "DtpFeFinal";
            this.DtpFeFinal.ShowCheckBox = true;
            this.DtpFeFinal.Size = new System.Drawing.Size(125, 23);
            this.DtpFeFinal.TabIndex = 48;
            // 
            // BtnExporta
            // 
            this.BtnExporta.Location = new System.Drawing.Point(1095, 23);
            this.BtnExporta.Name = "BtnExporta";
            this.BtnExporta.Size = new System.Drawing.Size(100, 23);
            this.BtnExporta.TabIndex = 49;
            this.BtnExporta.Text = "Exportar";
            this.BtnExporta.UseVisualStyleBackColor = true;
            this.BtnExporta.Click += new System.EventHandler(this.BtnExporta_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(304, 6);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(45, 15);
            this.label5.TabIndex = 58;
            this.label5.Text = "Estado:";
            // 
            // CboCoEstReg
            // 
            this.CboCoEstReg.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboCoEstReg.FormattingEnabled = true;
            this.CboCoEstReg.Location = new System.Drawing.Point(304, 24);
            this.CboCoEstReg.Name = "CboCoEstReg";
            this.CboCoEstReg.Size = new System.Drawing.Size(77, 23);
            this.CboCoEstReg.TabIndex = 57;
            // 
            // OptCredito
            // 
            this.OptCredito.AutoSize = true;
            this.OptCredito.Checked = true;
            this.OptCredito.Location = new System.Drawing.Point(1226, 23);
            this.OptCredito.Name = "OptCredito";
            this.OptCredito.Size = new System.Drawing.Size(69, 19);
            this.OptCredito.TabIndex = 60;
            this.OptCredito.TabStop = true;
            this.OptCredito.Text = "Creditos";
            this.OptCredito.UseVisualStyleBackColor = true;
            this.OptCredito.CheckedChanged += new System.EventHandler(this.OptCredito_CheckedChanged);
            // 
            // LblRowCount
            // 
            this.LblRowCount.AutoSize = true;
            this.LblRowCount.Location = new System.Drawing.Point(2, 50);
            this.LblRowCount.Name = "LblRowCount";
            this.LblRowCount.Size = new System.Drawing.Size(19, 15);
            this.LblRowCount.TabIndex = 61;
            this.LblRowCount.Text = "00";
            // 
            // FrmPago
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1486, 623);
            this.Controls.Add(this.LblRowCount);
            this.Controls.Add(this.OptCredito);
            this.Controls.Add(this.OptCreditoAndPago);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.CboCoEstReg);
            this.Controls.Add(this.BtnExporta);
            this.Controls.Add(this.DtpFeFinal);
            this.Controls.Add(this.LblFecha2);
            this.Controls.Add(this.LblFecha1);
            this.Controls.Add(this.DtpFeInicial);
            this.Controls.Add(this.TxtNoInputSearch);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.CboManzana);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.CboLote);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.CboEtapa);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.BtnBuscaCredito);
            this.Controls.Add(this.BtnNuevoCreditoPago);
            this.Controls.Add(this.DgwPagos);
            this.Name = "FrmPago";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Pagos";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.Principal_Load);
            ((System.ComponentModel.ISupportInitialize)(this.DgwPagos)).EndInit();
            this.MenuDgvPago.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private DataGridView DgwPagos;
        private Button BtnNuevoCreditoPago;
        private Button BtnBuscaCredito;
        private ComboBox CboManzana;
        private Label label10;
        private ComboBox CboLote;
        private Label label3;
        private ComboBox CboEtapa;
        private Label label2;
        private TextBox TxtNoInputSearch;
        private Label label8;
        private Label label1;
        private DateTimePicker DtpFeInicial;
        private Label label4;
        private DateTimePicker DtpFeFinal;
        private Button BtnExporta;
        private ContextMenuStrip MenuDgvPago;
        private ToolStripMenuItem BtnCreditoEdit;
        private ToolStripMenuItem BtnCreditoDelete;
        private Label label5;
        private ComboBox CboCoEstReg;
        private RadioButton OptCreditoAndPago;
        private RadioButton OptCredito;
        private Label LblFecha1;
        private Label LblFecha2;
        private Label LblRowCount;
    }
}
namespace Logistica.Credito.Credito
{
    partial class FrmCreditoIndex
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
            components = new System.ComponentModel.Container();
            groupBox2 = new GroupBox();
            ChkComisión = new CheckBox();
            label4 = new Label();
            CoMotivoAnulacion = new ComboBox();
            ChkVencido = new CheckBox();
            CoModoPago = new ComboBox();
            label7 = new Label();
            label5 = new Label();
            CoEstReg = new ComboBox();
            CoLote = new ComboBox();
            label3 = new Label();
            label2 = new Label();
            CoManzana = new ComboBox();
            label1 = new Label();
            cc = new Label();
            CoEtapa = new ComboBox();
            CoProyecto = new ComboBox();
            BtnCreditoBusca = new Button();
            groupBox1 = new GroupBox();
            BtnCreditoPlano = new Button();
            BtnSale = new Button();
            GrdCredito = new Mozo.Control.MzGrid();
            MnuExporta = new ContextMenuStrip(components);
            MnuCreditoResumen = new ToolStripMenuItem();
            MnuCreditoDetalle = new ToolStripMenuItem();
            MnuCreditoDetalleComprobante = new ToolStripMenuItem();
            MnuCreditoDetalleRecibo = new ToolStripMenuItem();
            MnuCreditoComision = new ToolStripMenuItem();
            MnuCreditoContrato = new ToolStripMenuItem();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            MnuExporta.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(ChkComisión);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(CoMotivoAnulacion);
            groupBox2.Controls.Add(ChkVencido);
            groupBox2.Controls.Add(CoModoPago);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(CoEstReg);
            groupBox2.Controls.Add(CoLote);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(CoManzana);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(cc);
            groupBox2.Controls.Add(CoEtapa);
            groupBox2.Controls.Add(CoProyecto);
            groupBox2.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox2.Location = new Point(0, 0);
            groupBox2.Margin = new Padding(5);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(5);
            groupBox2.Size = new Size(1241, 95);
            groupBox2.TabIndex = 6;
            groupBox2.TabStop = false;
            groupBox2.Text = "Criterios de Busqueda";
            // 
            // ChkComisión
            // 
            ChkComisión.AutoSize = true;
            ChkComisión.Location = new Point(410, 60);
            ChkComisión.Margin = new Padding(4);
            ChkComisión.Name = "ChkComisión";
            ChkComisión.Size = new Size(161, 22);
            ChkComisión.TabIndex = 81;
            ChkComisión.Text = "Pago de Comisión";
            ChkComisión.UseVisualStyleBackColor = true;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(630, 60);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(140, 18);
            label4.TabIndex = 80;
            label4.Text = "Motivo anulación:";
            // 
            // CoMotivoAnulacion
            // 
            CoMotivoAnulacion.DropDownStyle = ComboBoxStyle.DropDownList;
            CoMotivoAnulacion.FormattingEnabled = true;
            CoMotivoAnulacion.Location = new Point(810, 60);
            CoMotivoAnulacion.Margin = new Padding(4);
            CoMotivoAnulacion.Name = "CoMotivoAnulacion";
            CoMotivoAnulacion.Size = new Size(300, 26);
            CoMotivoAnulacion.TabIndex = 79;
            // 
            // ChkVencido
            // 
            ChkVencido.AutoSize = true;
            ChkVencido.Location = new Point(290, 60);
            ChkVencido.Margin = new Padding(4);
            ChkVencido.Name = "ChkVencido";
            ChkVencido.Size = new Size(92, 22);
            ChkVencido.TabIndex = 78;
            ChkVencido.Text = "Vencidos";
            ChkVencido.UseVisualStyleBackColor = true;
            // 
            // CoModoPago
            // 
            CoModoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            CoModoPago.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoModoPago.FormattingEnabled = true;
            CoModoPago.Location = new Point(80, 60);
            CoModoPago.Margin = new Padding(5);
            CoModoPago.Name = "CoModoPago";
            CoModoPago.Size = new Size(150, 26);
            CoModoPago.TabIndex = 76;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(5, 62);
            label7.Margin = new Padding(5, 0, 5, 0);
            label7.Name = "label7";
            label7.Size = new Size(49, 18);
            label7.TabIndex = 77;
            label7.Text = "Modo:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(740, 30);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(66, 18);
            label5.TabIndex = 72;
            label5.Text = "Estado:";
            // 
            // CoEstReg
            // 
            CoEstReg.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstReg.FormattingEnabled = true;
            CoEstReg.Location = new Point(810, 30);
            CoEstReg.Margin = new Padding(4);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(100, 26);
            CoEstReg.TabIndex = 71;
            // 
            // CoLote
            // 
            CoLote.DropDownStyle = ComboBoxStyle.DropDownList;
            CoLote.FormattingEnabled = true;
            CoLote.Location = new Point(635, 30);
            CoLote.Margin = new Padding(4);
            CoLote.Name = "CoLote";
            CoLote.Size = new Size(100, 26);
            CoLote.TabIndex = 62;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(585, 30);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(48, 18);
            label3.TabIndex = 61;
            label3.Text = "Lote:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(400, 30);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(72, 18);
            label2.TabIndex = 12;
            label2.Text = "Manzana:";
            // 
            // CoManzana
            // 
            CoManzana.DropDownStyle = ComboBoxStyle.DropDownList;
            CoManzana.FormattingEnabled = true;
            CoManzana.Location = new Point(475, 30);
            CoManzana.Margin = new Padding(5);
            CoManzana.Name = "CoManzana";
            CoManzana.Size = new Size(100, 26);
            CoManzana.TabIndex = 11;
            CoManzana.Tag = "Seleccione la Manzana";
            CoManzana.SelectedIndexChanged += CoManzana_SelectedIndexChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(240, 30);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 18);
            label1.TabIndex = 3;
            label1.Text = "Etapa:";
            // 
            // cc
            // 
            cc.AutoSize = true;
            cc.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cc.Location = new Point(7, 30);
            cc.Margin = new Padding(5, 0, 5, 0);
            cc.Name = "cc";
            cc.Size = new Size(70, 18);
            cc.TabIndex = 2;
            cc.Text = "Proyecto:";
            // 
            // CoEtapa
            // 
            CoEtapa.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEtapa.FormattingEnabled = true;
            CoEtapa.Location = new Point(294, 30);
            CoEtapa.Margin = new Padding(5);
            CoEtapa.Name = "CoEtapa";
            CoEtapa.Size = new Size(100, 26);
            CoEtapa.TabIndex = 1;
            CoEtapa.Tag = "Seleccione la Etapa";
            CoEtapa.SelectedIndexChanged += CoEtapa_SelectedIndexChanged;
            // 
            // CoProyecto
            // 
            CoProyecto.DropDownStyle = ComboBoxStyle.DropDownList;
            CoProyecto.FormattingEnabled = true;
            CoProyecto.Location = new Point(80, 30);
            CoProyecto.Margin = new Padding(5);
            CoProyecto.Name = "CoProyecto";
            CoProyecto.Size = new Size(150, 26);
            CoProyecto.TabIndex = 0;
            CoProyecto.Tag = "Seleccione el Proyecto";
            // 
            // BtnCreditoBusca
            // 
            BtnCreditoBusca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnCreditoBusca.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnCreditoBusca.Location = new Point(6, 23);
            BtnCreditoBusca.Margin = new Padding(0);
            BtnCreditoBusca.Name = "BtnCreditoBusca";
            BtnCreditoBusca.Size = new Size(100, 30);
            BtnCreditoBusca.TabIndex = 73;
            BtnCreditoBusca.Text = "Busca";
            BtnCreditoBusca.UseVisualStyleBackColor = true;
            BtnCreditoBusca.Click += BtnCreditoBusca_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnCreditoPlano);
            groupBox1.Controls.Add(BtnSale);
            groupBox1.Controls.Add(BtnCreditoBusca);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(1251, 0);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(115, 607);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnCreditoPlano
            // 
            BtnCreditoPlano.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnCreditoPlano.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnCreditoPlano.Location = new Point(6, 65);
            BtnCreditoPlano.Margin = new Padding(0);
            BtnCreditoPlano.Name = "BtnCreditoPlano";
            BtnCreditoPlano.Size = new Size(100, 30);
            BtnCreditoPlano.TabIndex = 82;
            BtnCreditoPlano.Text = "Plano";
            BtnCreditoPlano.UseVisualStyleBackColor = true;
            BtnCreditoPlano.Click += BtnCreditoPlano_Click;
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnSale.Location = new Point(10, 567);
            BtnSale.Margin = new Padding(5);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 8;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // GrdCredito
            // 
            GrdCredito.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdCredito.Location = new Point(0, 100);
            GrdCredito.Margin = new Padding(0);
            GrdCredito.Name = "GrdCredito";
            GrdCredito.Size = new Size(1241, 505);
            GrdCredito.TabIndex = 7;
            // 
            // MnuExporta
            // 
            MnuExporta.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            MnuExporta.Items.AddRange(new ToolStripItem[] { MnuCreditoResumen, MnuCreditoDetalle, MnuCreditoDetalleComprobante, MnuCreditoDetalleRecibo, MnuCreditoComision, MnuCreditoContrato });
            MnuExporta.Name = "MnuExporta";
            MnuExporta.Size = new Size(235, 158);
            // 
            // MnuCreditoResumen
            // 
            MnuCreditoResumen.Name = "MnuCreditoResumen";
            MnuCreditoResumen.Size = new Size(234, 22);
            MnuCreditoResumen.Text = "Resumen Crédito";
            // 
            // MnuCreditoDetalle
            // 
            MnuCreditoDetalle.Name = "MnuCreditoDetalle";
            MnuCreditoDetalle.Size = new Size(234, 22);
            MnuCreditoDetalle.Text = "Detalle Cuota";
            // 
            // MnuCreditoDetalleComprobante
            // 
            MnuCreditoDetalleComprobante.Name = "MnuCreditoDetalleComprobante";
            MnuCreditoDetalleComprobante.Size = new Size(234, 22);
            MnuCreditoDetalleComprobante.Text = "Detalle Comprobante";
            // 
            // MnuCreditoDetalleRecibo
            // 
            MnuCreditoDetalleRecibo.Name = "MnuCreditoDetalleRecibo";
            MnuCreditoDetalleRecibo.Size = new Size(234, 22);
            MnuCreditoDetalleRecibo.Text = "Detalle Recibo";
            // 
            // MnuCreditoComision
            // 
            MnuCreditoComision.Name = "MnuCreditoComision";
            MnuCreditoComision.Size = new Size(234, 22);
            MnuCreditoComision.Text = "Comisión";
            // 
            // MnuCreditoContrato
            // 
            MnuCreditoContrato.Name = "MnuCreditoContrato";
            MnuCreditoContrato.Size = new Size(234, 22);
            MnuCreditoContrato.Text = "Contratos";
            // 
            // FrmCreditoIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1366, 607);
            Controls.Add(GrdCredito);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmCreditoIndex";
            Text = "Creditos";
            Load += FrmCreditoIndex_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            MnuExporta.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox2;
        private Label label2;
        private ComboBox CoManzana;
        private Label label1;
        private Label cc;
        private ComboBox CoEtapa;
        private ComboBox CoProyecto;
        private GroupBox groupBox1;
        private Button BtnSale;
        private Label label5;
        private ComboBox CoEstReg;
        private ComboBox CoLote;
        private Label label3;
        private Button BtnCreditoBusca;
        private ComboBox CoModoPago;
        private Label label7;
        private CheckBox ChkVencido;
        private Mozo.Control.MzGrid GrdCredito;
        private Label label4;
        private ComboBox CoMotivoAnulacion;
        private CheckBox ChkComisión;
        private ContextMenuStrip MnuExporta;
        private ToolStripMenuItem MnuCreditoResumen;
        private ToolStripMenuItem MnuCreditoDetalle;
        private ToolStripMenuItem MnuCreditoDetalleComprobante;
        private ToolStripMenuItem MnuCreditoDetalleRecibo;
        private ToolStripMenuItem MnuCreditoComision;
        private Button BtnCreditoPlano;
        private ToolStripMenuItem MnuCreditoContrato;
    }
}
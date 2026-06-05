namespace Logistica.Facturacion.Compra
{
    partial class FrmCompraGetById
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
            groupBox4 = new GroupBox();
            BtnCompraSale = new Button();
            BtnCompraGraba = new Button();
            TabCompra = new TabControl();
            TabCompraCompra = new TabPage();
            GrdCompraDetalle = new Mozo.Control.MzGrid();
            label9 = new Label();
            label8 = new Label();
            CoTipoCambio = new Label();
            label7 = new Label();
            label6 = new Label();
            TxDescripcion = new TextBox();
            label5 = new Label();
            CoMedioPago = new ComboBox();
            label4 = new Label();
            CoProveedor = new Maestro.Persona.Control.PersonaBusca();
            CoMoneda = new ComboBox();
            NuSerie = new TextBox();
            FlImpuestoIncluyePrecio = new CheckBox();
            label2 = new Label();
            NuDocumento = new TextBox();
            CoTipoDocumento = new ComboBox();
            CoModoPago = new ComboBox();
            FeCompra = new DateTimePicker();
            label1 = new Label();
            label3 = new Label();
            TabCompraCredito = new TabPage();
            groupBox4.SuspendLayout();
            TabCompra.SuspendLayout();
            TabCompraCompra.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnCompraSale);
            groupBox4.Controls.Add(BtnCompraGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(772, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 581);
            groupBox4.TabIndex = 75;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnCompraSale
            // 
            BtnCompraSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnCompraSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnCompraSale.Location = new Point(10, 548);
            BtnCompraSale.Margin = new Padding(5);
            BtnCompraSale.Name = "BtnCompraSale";
            BtnCompraSale.Size = new Size(100, 30);
            BtnCompraSale.TabIndex = 8;
            BtnCompraSale.Text = "Salir";
            BtnCompraSale.UseVisualStyleBackColor = true;
            BtnCompraSale.Click += BtnCompraSale_Click;
            // 
            // BtnCompraGraba
            // 
            BtnCompraGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnCompraGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnCompraGraba.Location = new Point(10, 30);
            BtnCompraGraba.Margin = new Padding(0);
            BtnCompraGraba.Name = "BtnCompraGraba";
            BtnCompraGraba.Size = new Size(100, 30);
            BtnCompraGraba.TabIndex = 73;
            BtnCompraGraba.Text = "Grabar";
            BtnCompraGraba.UseVisualStyleBackColor = true;
            BtnCompraGraba.Click += BtnCompraGraba_Click;
            // 
            // TabCompra
            // 
            TabCompra.Controls.Add(TabCompraCompra);
            TabCompra.Controls.Add(TabCompraCredito);
            TabCompra.Location = new Point(0, 0);
            TabCompra.Name = "TabCompra";
            TabCompra.SelectedIndex = 0;
            TabCompra.Size = new Size(760, 580);
            TabCompra.TabIndex = 76;
            // 
            // TabCompraCompra
            // 
            TabCompraCompra.Controls.Add(GrdCompraDetalle);
            TabCompraCompra.Controls.Add(label9);
            TabCompraCompra.Controls.Add(label8);
            TabCompraCompra.Controls.Add(CoTipoCambio);
            TabCompraCompra.Controls.Add(label7);
            TabCompraCompra.Controls.Add(label6);
            TabCompraCompra.Controls.Add(TxDescripcion);
            TabCompraCompra.Controls.Add(label5);
            TabCompraCompra.Controls.Add(CoMedioPago);
            TabCompraCompra.Controls.Add(label4);
            TabCompraCompra.Controls.Add(CoProveedor);
            TabCompraCompra.Controls.Add(CoMoneda);
            TabCompraCompra.Controls.Add(NuSerie);
            TabCompraCompra.Controls.Add(FlImpuestoIncluyePrecio);
            TabCompraCompra.Controls.Add(label2);
            TabCompraCompra.Controls.Add(NuDocumento);
            TabCompraCompra.Controls.Add(CoTipoDocumento);
            TabCompraCompra.Controls.Add(CoModoPago);
            TabCompraCompra.Controls.Add(FeCompra);
            TabCompraCompra.Controls.Add(label1);
            TabCompraCompra.Controls.Add(label3);
            TabCompraCompra.Location = new Point(4, 27);
            TabCompraCompra.Name = "TabCompraCompra";
            TabCompraCompra.Padding = new Padding(3);
            TabCompraCompra.Size = new Size(752, 549);
            TabCompraCompra.TabIndex = 0;
            TabCompraCompra.Text = "Principal";
            TabCompraCompra.UseVisualStyleBackColor = true;
            // 
            // GrdCompraDetalle
            // 
            GrdCompraDetalle.Location = new Point(0, 180);
            GrdCompraDetalle.Margin = new Padding(0);
            GrdCompraDetalle.Name = "GrdCompraDetalle";
            GrdCompraDetalle.Size = new Size(740, 370);
            GrdCompraDetalle.TabIndex = 27;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(10, 130);
            label9.Name = "label9";
            label9.Size = new Size(107, 18);
            label9.TabIndex = 26;
            label9.Text = "Observación:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(620, 10);
            label8.Name = "label8";
            label8.Size = new Size(105, 18);
            label8.TabIndex = 25;
            label8.Text = "Tipo cambio:";
            // 
            // CoTipoCambio
            // 
            CoTipoCambio.BorderStyle = BorderStyle.Fixed3D;
            CoTipoCambio.Location = new Point(620, 30);
            CoTipoCambio.Name = "CoTipoCambio";
            CoTipoCambio.Size = new Size(120, 26);
            CoTipoCambio.TabIndex = 24;
            CoTipoCambio.Text = "label8";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(420, 70);
            label7.Name = "label7";
            label7.Size = new Size(59, 18);
            label7.TabIndex = 23;
            label7.Text = "Medio:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(280, 70);
            label6.Name = "label6";
            label6.Size = new Size(57, 18);
            label6.TabIndex = 22;
            label6.Text = "Modo:";
            // 
            // TxDescripcion
            // 
            TxDescripcion.Location = new Point(130, 130);
            TxDescripcion.MaxLength = 300;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(610, 40);
            TxDescripcion.TabIndex = 21;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(430, 10);
            label5.Name = "label5";
            label5.Size = new Size(74, 18);
            label5.TabIndex = 20;
            label5.Text = "Moneda:";
            // 
            // CoMedioPago
            // 
            CoMedioPago.DropDownStyle = ComboBoxStyle.DropDownList;
            CoMedioPago.FormattingEnabled = true;
            CoMedioPago.Location = new Point(420, 90);
            CoMedioPago.Name = "CoMedioPago";
            CoMedioPago.Size = new Size(130, 26);
            CoMedioPago.TabIndex = 19;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 70);
            label4.Name = "label4";
            label4.Size = new Size(92, 18);
            label4.TabIndex = 18;
            label4.Text = "Proveedor:";
            // 
            // CoProveedor
            // 
            CoProveedor.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoProveedor.Location = new Point(10, 90);
            CoProveedor.Name = "CoProveedor";
            CoProveedor.Size = new Size(260, 26);
            CoProveedor.TabIndex = 17;
            CoProveedor.TipoPersona = null;
            // 
            // CoMoneda
            // 
            CoMoneda.DropDownStyle = ComboBoxStyle.DropDownList;
            CoMoneda.FormattingEnabled = true;
            CoMoneda.Location = new Point(430, 30);
            CoMoneda.Name = "CoMoneda";
            CoMoneda.Size = new Size(130, 26);
            CoMoneda.TabIndex = 16;
            // 
            // NuSerie
            // 
            NuSerie.Location = new Point(270, 30);
            NuSerie.Name = "NuSerie";
            NuSerie.Size = new Size(59, 26);
            NuSerie.TabIndex = 14;
            // 
            // FlImpuestoIncluyePrecio
            // 
            FlImpuestoIncluyePrecio.Location = new Point(590, 70);
            FlImpuestoIncluyePrecio.Name = "FlImpuestoIncluyePrecio";
            FlImpuestoIncluyePrecio.Size = new Size(150, 50);
            FlImpuestoIncluyePrecio.TabIndex = 13;
            FlImpuestoIncluyePrecio.Text = "El precio incluye impuestos";
            FlImpuestoIncluyePrecio.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(140, 10);
            label2.Name = "label2";
            label2.Size = new Size(102, 18);
            label2.TabIndex = 12;
            label2.Text = "Documento:";
            // 
            // NuDocumento
            // 
            NuDocumento.Location = new Point(338, 30);
            NuDocumento.Name = "NuDocumento";
            NuDocumento.Size = new Size(90, 26);
            NuDocumento.TabIndex = 11;
            // 
            // CoTipoDocumento
            // 
            CoTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            CoTipoDocumento.FormattingEnabled = true;
            CoTipoDocumento.Location = new Point(140, 30);
            CoTipoDocumento.Name = "CoTipoDocumento";
            CoTipoDocumento.Size = new Size(130, 26);
            CoTipoDocumento.TabIndex = 9;
            // 
            // CoModoPago
            // 
            CoModoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            CoModoPago.FormattingEnabled = true;
            CoModoPago.Location = new Point(280, 90);
            CoModoPago.Name = "CoModoPago";
            CoModoPago.Size = new Size(130, 26);
            CoModoPago.TabIndex = 10;
            // 
            // FeCompra
            // 
            FeCompra.Location = new Point(10, 30);
            FeCompra.Name = "FeCompra";
            FeCompra.Size = new Size(120, 26);
            FeCompra.TabIndex = 1;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(59, 18);
            label1.TabIndex = 0;
            label1.Text = "Fecha:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(328, 30);
            label3.Name = "label3";
            label3.Size = new Size(15, 18);
            label3.TabIndex = 15;
            label3.Text = "-";
            // 
            // TabCompraCredito
            // 
            TabCompraCredito.Location = new Point(4, 24);
            TabCompraCredito.Name = "TabCompraCredito";
            TabCompraCredito.Padding = new Padding(3);
            TabCompraCredito.Size = new Size(752, 552);
            TabCompraCredito.TabIndex = 1;
            TabCompraCredito.Text = "Credito";
            TabCompraCredito.UseVisualStyleBackColor = true;
            // 
            // FrmCompraGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(887, 581);
            Controls.Add(TabCompra);
            Controls.Add(groupBox4);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmCompraGetById";
            Text = "Compra";
            Load += FrmCompraGetById_Load;
            groupBox4.ResumeLayout(false);
            TabCompra.ResumeLayout(false);
            TabCompraCompra.ResumeLayout(false);
            TabCompraCompra.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox4;
        private Button BtnCompraSale;
        private Button BtnCompraGraba;
        private TabControl TabCompra;
        private TabPage TabCompraCompra;
        private TabPage TabCompraCredito;
        private DateTimePicker FeCompra;
        private Label label1;
        private Label label2;
        private TextBox NuDocumento;
        private ComboBox CoTipoDocumento;
        private ComboBox CoModoPago;
        private TextBox NuSerie;
        private CheckBox FlImpuestoIncluyePrecio;
        private Label label3;
        private TextBox TxDescripcion;
        private Label label5;
        private ComboBox CoMedioPago;
        private Label label4;
        private Maestro.Persona.Control.PersonaBusca CoProveedor;
        private ComboBox CoMoneda;
        private Label label9;
        private Label label8;
        private Label CoTipoCambio;
        private Label label7;
        private Label label6;
        private Mozo.Control.MzGrid GrdCompraDetalle;
    }
}
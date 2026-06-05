namespace Logistica.Facturacion.CompraDetalle
{
    partial class FrmCompraDetalleGetById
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
            BtnCompraDetalleSale = new Button();
            BtnCompraDetalleGraba = new Button();
            SsPrecioIngresado = new TextBox();
            label1 = new Label();
            NoUnidadEntrada = new Label();
            label11 = new Label();
            label10 = new Label();
            label12 = new Label();
            PqDescuento = new TextBox();
            label13 = new Label();
            CoImpuesto = new ComboBox();
            label14 = new Label();
            SsDescuento = new Label();
            SsImpuesto = new Label();
            label15 = new Label();
            QtArticulo = new TextBox();
            LblCoAlmacen = new Label();
            CoAlmacen = new ComboBox();
            CoArticulo = new Inventario.Articulo.Control.MzArticuloBusca();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnCompraDetalleSale);
            groupBox4.Controls.Add(BtnCompraDetalleGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(836, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 130);
            groupBox4.TabIndex = 75;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnCompraDetalleSale
            // 
            BtnCompraDetalleSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnCompraDetalleSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnCompraDetalleSale.Location = new Point(10, 97);
            BtnCompraDetalleSale.Margin = new Padding(5);
            BtnCompraDetalleSale.Name = "BtnCompraDetalleSale";
            BtnCompraDetalleSale.Size = new Size(100, 30);
            BtnCompraDetalleSale.TabIndex = 8;
            BtnCompraDetalleSale.Text = "Salir";
            BtnCompraDetalleSale.UseVisualStyleBackColor = true;
            BtnCompraDetalleSale.Click += BtnCompraSale_Click;
            // 
            // BtnCompraDetalleGraba
            // 
            BtnCompraDetalleGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnCompraDetalleGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnCompraDetalleGraba.Location = new Point(10, 30);
            BtnCompraDetalleGraba.Margin = new Padding(0);
            BtnCompraDetalleGraba.Name = "BtnCompraDetalleGraba";
            BtnCompraDetalleGraba.Size = new Size(100, 30);
            BtnCompraDetalleGraba.TabIndex = 73;
            BtnCompraDetalleGraba.Text = "Grabar";
            BtnCompraDetalleGraba.UseVisualStyleBackColor = true;
            BtnCompraDetalleGraba.Click += BtnCompraGraba_Click;
            // 
            // SsPrecioIngresado
            // 
            SsPrecioIngresado.Location = new Point(480, 30);
            SsPrecioIngresado.Name = "SsPrecioIngresado";
            SsPrecioIngresado.Size = new Size(120, 26);
            SsPrecioIngresado.TabIndex = 80;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(70, 18);
            label1.TabIndex = 76;
            label1.Text = "Artículo:";
            // 
            // NoUnidadEntrada
            // 
            NoUnidadEntrada.BorderStyle = BorderStyle.Fixed3D;
            NoUnidadEntrada.Location = new Point(320, 30);
            NoUnidadEntrada.Name = "NoUnidadEntrada";
            NoUnidadEntrada.Size = new Size(150, 26);
            NoUnidadEntrada.TabIndex = 96;
            NoUnidadEntrada.Text = "label8";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(320, 10);
            label11.Name = "label11";
            label11.Size = new Size(127, 18);
            label11.TabIndex = 95;
            label11.Text = "Unidad Entrada:";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(480, 10);
            label10.Name = "label10";
            label10.Size = new Size(120, 18);
            label10.TabIndex = 97;
            label10.Text = "Precio unitario:";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(610, 10);
            label12.Name = "label12";
            label12.Size = new Size(94, 18);
            label12.TabIndex = 99;
            label12.Text = "Descuento:";
            // 
            // PqDescuento
            // 
            PqDescuento.Location = new Point(640, 30);
            PqDescuento.Name = "PqDescuento";
            PqDescuento.Size = new Size(70, 26);
            PqDescuento.TabIndex = 98;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(10, 70);
            label13.Name = "label13";
            label13.Size = new Size(86, 18);
            label13.TabIndex = 101;
            label13.Text = "Impuesto:";
            // 
            // CoImpuesto
            // 
            CoImpuesto.DropDownStyle = ComboBoxStyle.DropDownList;
            CoImpuesto.FormattingEnabled = true;
            CoImpuesto.Location = new Point(10, 90);
            CoImpuesto.Name = "CoImpuesto";
            CoImpuesto.Size = new Size(130, 26);
            CoImpuesto.TabIndex = 100;
            // 
            // label14
            // 
            label14.BorderStyle = BorderStyle.Fixed3D;
            label14.Location = new Point(610, 30);
            label14.Name = "label14";
            label14.Size = new Size(30, 26);
            label14.TabIndex = 102;
            label14.Text = "%";
            // 
            // SsDescuento
            // 
            SsDescuento.BorderStyle = BorderStyle.Fixed3D;
            SsDescuento.Location = new Point(710, 30);
            SsDescuento.Name = "SsDescuento";
            SsDescuento.Size = new Size(120, 26);
            SsDescuento.TabIndex = 103;
            SsDescuento.Text = "%";
            SsDescuento.TextAlign = ContentAlignment.MiddleRight;
            // 
            // SsImpuesto
            // 
            SsImpuesto.BorderStyle = BorderStyle.Fixed3D;
            SsImpuesto.Location = new Point(140, 90);
            SsImpuesto.Name = "SsImpuesto";
            SsImpuesto.Size = new Size(120, 26);
            SsImpuesto.TabIndex = 104;
            SsImpuesto.Text = "%";
            SsImpuesto.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Location = new Point(270, 70);
            label15.Name = "label15";
            label15.Size = new Size(80, 18);
            label15.TabIndex = 106;
            label15.Text = "Cantidad:";
            // 
            // QtArticulo
            // 
            QtArticulo.Location = new Point(270, 90);
            QtArticulo.Name = "QtArticulo";
            QtArticulo.Size = new Size(120, 26);
            QtArticulo.TabIndex = 105;
            // 
            // LblCoAlmacen
            // 
            LblCoAlmacen.AutoSize = true;
            LblCoAlmacen.Location = new Point(400, 70);
            LblCoAlmacen.Name = "LblCoAlmacen";
            LblCoAlmacen.Size = new Size(78, 18);
            LblCoAlmacen.TabIndex = 108;
            LblCoAlmacen.Text = "Almacen:";
            // 
            // CoAlmacen
            // 
            CoAlmacen.DropDownStyle = ComboBoxStyle.DropDownList;
            CoAlmacen.FormattingEnabled = true;
            CoAlmacen.Location = new Point(400, 90);
            CoAlmacen.Name = "CoAlmacen";
            CoAlmacen.Size = new Size(130, 26);
            CoAlmacen.TabIndex = 107;
            // 
            // CoArticulo
            // 
            CoArticulo.CoProceso = 0;
            CoArticulo.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoArticulo.Location = new Point(10, 30);
            CoArticulo.Name = "CoArticulo";
            CoArticulo.Size = new Size(300, 30);
            CoArticulo.TabIndex = 109;
            // 
            // FrmCompraDetalleGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(951, 130);
            Controls.Add(CoArticulo);
            Controls.Add(LblCoAlmacen);
            Controls.Add(CoAlmacen);
            Controls.Add(label15);
            Controls.Add(QtArticulo);
            Controls.Add(SsImpuesto);
            Controls.Add(SsDescuento);
            Controls.Add(label14);
            Controls.Add(label13);
            Controls.Add(CoImpuesto);
            Controls.Add(label12);
            Controls.Add(PqDescuento);
            Controls.Add(label10);
            Controls.Add(NoUnidadEntrada);
            Controls.Add(label11);
            Controls.Add(SsPrecioIngresado);
            Controls.Add(label1);
            Controls.Add(groupBox4);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmCompraDetalleGetById";
            Text = "Detalle";
            Load += FrmCompraGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox4;
        private Button BtnCompraDetalleSale;
        private Button BtnCompraDetalleGraba;
        private Maestro.Persona.Control.PersonaBusca CoProveedor;
        private TextBox SsPrecioIngresado;
        private Label label1;
        private Label NoUnidadEntrada;
        private Label label11;
        private Label label10;
        private Label label12;
        private TextBox PqDescuento;
        private Label label13;
        private ComboBox CoImpuesto;
        private Label label14;
        private Label SsDescuento;
        private Label SsImpuesto;
        private Label label15;
        private TextBox QtArticulo;
        private Label LblCoAlmacen;
        private ComboBox CoAlmacen;
        private Inventario.Articulo.Control.MzArticuloBusca CoArticulo;
    }
}
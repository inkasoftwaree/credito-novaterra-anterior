namespace Logistica.Credito.Credito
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
            components = new System.ComponentModel.Container();
            label2 = new Label();
            CoVendedor = new ComboBox();
            label4 = new Label();
            CoLote = new ComboBox();
            CoManzana = new ComboBox();
            label5 = new Label();
            FeCredito = new DateTimePicker();
            label6 = new Label();
            CoModoPago = new ComboBox();
            label7 = new Label();
            label11 = new Label();
            CoBono = new ComboBox();
            LblCostoTotal = new Label();
            SsCostoTotal = new TextBox();
            label13 = new Label();
            SsDescuento = new TextBox();
            TabCredito = new TabControl();
            TabCreditoCredito = new TabPage();
            GrpComision = new GroupBox();
            FlEntregado = new CheckBox();
            GpbContrato = new GroupBox();
            FlDniCargaFamiliar = new CheckBox();
            FlDniPropietario = new CheckBox();
            FlVoucherPago = new CheckBox();
            FlCronograma = new CheckBox();
            FlContratoNovaterra = new CheckBox();
            FlFormularioSTP = new CheckBox();
            FlContratoSeparacion = new CheckBox();
            label28 = new Label();
            SsComision = new Label();
            GrdComision = new Mozo.Control.MzGrid();
            CoCredito = new Label();
            CoCreditoRef = new TextBox();
            label26 = new Label();
            label24 = new Label();
            groupBox4 = new GroupBox();
            BtnCreditoGraba = new Button();
            groupBox2 = new GroupBox();
            CoCliente = new Maestro.Persona.Control.PersonaBusca();
            groupBox1 = new GroupBox();
            label27 = new Label();
            label16 = new Label();
            CoEstadoBono = new ComboBox();
            Lote_SsCosto = new Label();
            label15 = new Label();
            LblLote = new Label();
            TabCreditoCuota = new TabPage();
            GrdCuota = new Mozo.Control.MzGridMasterDetail();
            GrdCuotaProceso = new Mozo.Control.MzGrid();
            TabCreditoVenta = new TabPage();
            GrdDocumento = new Mozo.Control.MzGridMasterDetail();
            TabCreditoRecibo = new TabPage();
            GrdDocPago = new Mozo.Control.MzGridMasterDetail();
            MnuCuotaNuevo = new ContextMenuStrip(components);
            MnuCuotaNuevoSeparacion = new ToolStripMenuItem();
            MnuCuotaNuevoInicial = new ToolStripMenuItem();
            MnuCuotaNuevoAbono = new ToolStripMenuItem();
            MnuCuotaNuevoPenalidad = new ToolStripMenuItem();
            GrpResumen = new GroupBox();
            label22 = new Label();
            label17 = new Label();
            SsFinanciamiento = new Label();
            label18 = new Label();
            LblResumen_QtCuotaVencio = new Label();
            LblResumen_QtCuotaPago = new Label();
            label14 = new Label();
            label20 = new Label();
            label21 = new Label();
            Deuda = new Label();
            LblResumen_TotalDeuda = new Label();
            LblResumen_SsAmortizacionPagoCredito = new Label();
            label25 = new Label();
            label9 = new Label();
            label19 = new Label();
            label23 = new Label();
            label8 = new Label();
            LblResumen_SsInteresPagoCredito = new Label();
            LblResumen_TotalPagado = new Label();
            label3 = new Label();
            LblResumen_SsMoraPagoCredito = new Label();
            label1 = new Label();
            BtnCreditoSale = new Button();
            TabCredito.SuspendLayout();
            TabCreditoCredito.SuspendLayout();
            GrpComision.SuspendLayout();
            GpbContrato.SuspendLayout();
            groupBox4.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            TabCreditoCuota.SuspendLayout();
            TabCreditoVenta.SuspendLayout();
            TabCreditoRecibo.SuspendLayout();
            MnuCuotaNuevo.SuspendLayout();
            GrpResumen.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(265, 26);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(65, 18);
            label2.TabIndex = 5;
            label2.Text = "Cliente:";
            // 
            // CoVendedor
            // 
            CoVendedor.DropDownStyle = ComboBoxStyle.DropDownList;
            CoVendedor.FormattingEnabled = true;
            CoVendedor.Location = new Point(10, 42);
            CoVendedor.Margin = new Padding(4);
            CoVendedor.Name = "CoVendedor";
            CoVendedor.Size = new Size(330, 26);
            CoVendedor.TabIndex = 8;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(10, 20);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(85, 18);
            label4.TabIndex = 7;
            label4.Text = "Vendedor:";
            // 
            // CoLote
            // 
            CoLote.DropDownStyle = ComboBoxStyle.DropDownList;
            CoLote.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoLote.FormattingEnabled = true;
            CoLote.Location = new Point(134, 47);
            CoLote.Margin = new Padding(4);
            CoLote.Name = "CoLote";
            CoLote.Size = new Size(120, 26);
            CoLote.TabIndex = 2;
            // 
            // CoManzana
            // 
            CoManzana.DropDownStyle = ComboBoxStyle.DropDownList;
            CoManzana.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoManzana.FormattingEnabled = true;
            CoManzana.Location = new Point(5, 47);
            CoManzana.Margin = new Padding(5);
            CoManzana.Name = "CoManzana";
            CoManzana.Size = new Size(120, 26);
            CoManzana.TabIndex = 0;
            CoManzana.Tag = "Seleccione la Manzana";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(5, 24);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(72, 18);
            label5.TabIndex = 65;
            label5.Text = "Manzana:";
            // 
            // FeCredito
            // 
            FeCredito.CalendarFont = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FeCredito.Checked = false;
            FeCredito.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FeCredito.Format = DateTimePickerFormat.Short;
            FeCredito.Location = new Point(134, 47);
            FeCredito.Margin = new Padding(4);
            FeCredito.Name = "FeCredito";
            FeCredito.Size = new Size(120, 26);
            FeCredito.TabIndex = 4;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(138, 25);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(52, 18);
            label6.TabIndex = 67;
            label6.Text = "Fecha:";
            // 
            // CoModoPago
            // 
            CoModoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            CoModoPago.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoModoPago.FormattingEnabled = true;
            CoModoPago.Location = new Point(5, 47);
            CoModoPago.Margin = new Padding(4);
            CoModoPago.Name = "CoModoPago";
            CoModoPago.Size = new Size(120, 26);
            CoModoPago.TabIndex = 3;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(5, 22);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(86, 18);
            label7.TabIndex = 69;
            label7.Text = "Modo Pago:";
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(413, 26);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(46, 18);
            label11.TabIndex = 77;
            label11.Text = "Bono:";
            // 
            // CoBono
            // 
            CoBono.DropDownStyle = ComboBoxStyle.DropDownList;
            CoBono.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoBono.FormattingEnabled = true;
            CoBono.Location = new Point(413, 47);
            CoBono.Margin = new Padding(4);
            CoBono.Name = "CoBono";
            CoBono.Size = new Size(120, 26);
            CoBono.TabIndex = 2;
            // 
            // LblCostoTotal
            // 
            LblCostoTotal.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblCostoTotal.ImageAlign = ContentAlignment.MiddleRight;
            LblCostoTotal.Location = new Point(545, 22);
            LblCostoTotal.Margin = new Padding(4, 0, 4, 0);
            LblCostoTotal.Name = "LblCostoTotal";
            LblCostoTotal.Size = new Size(120, 25);
            LblCostoTotal.TabIndex = 79;
            LblCostoTotal.Text = "Costo total:";
            LblCostoTotal.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SsCostoTotal
            // 
            SsCostoTotal.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsCostoTotal.Location = new Point(545, 47);
            SsCostoTotal.Margin = new Padding(4);
            SsCostoTotal.Name = "SsCostoTotal";
            SsCostoTotal.Size = new Size(120, 26);
            SsCostoTotal.TabIndex = 5;
            SsCostoTotal.TextAlign = HorizontalAlignment.Right;
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label13.Location = new Point(673, 23);
            label13.Margin = new Padding(4, 0, 4, 0);
            label13.Name = "label13";
            label13.Size = new Size(82, 18);
            label13.TabIndex = 81;
            label13.Text = "Descuento:";
            // 
            // SsDescuento
            // 
            SsDescuento.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsDescuento.Location = new Point(673, 47);
            SsDescuento.Margin = new Padding(4);
            SsDescuento.Name = "SsDescuento";
            SsDescuento.Size = new Size(120, 26);
            SsDescuento.TabIndex = 6;
            SsDescuento.TextAlign = HorizontalAlignment.Right;
            // 
            // TabCredito
            // 
            TabCredito.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            TabCredito.Controls.Add(TabCreditoCredito);
            TabCredito.Controls.Add(TabCreditoCuota);
            TabCredito.Controls.Add(TabCreditoVenta);
            TabCredito.Controls.Add(TabCreditoRecibo);
            TabCredito.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            TabCredito.Location = new Point(0, 0);
            TabCredito.Margin = new Padding(0);
            TabCredito.Name = "TabCredito";
            TabCredito.SelectedIndex = 0;
            TabCredito.Size = new Size(1230, 572);
            TabCredito.TabIndex = 82;
            // 
            // TabCreditoCredito
            // 
            TabCreditoCredito.Controls.Add(GrpComision);
            TabCreditoCredito.Controls.Add(CoCredito);
            TabCreditoCredito.Controls.Add(CoCreditoRef);
            TabCreditoCredito.Controls.Add(label26);
            TabCreditoCredito.Controls.Add(label24);
            TabCreditoCredito.Controls.Add(groupBox4);
            TabCreditoCredito.Controls.Add(groupBox2);
            TabCreditoCredito.Controls.Add(groupBox1);
            TabCreditoCredito.Location = new Point(4, 27);
            TabCreditoCredito.Margin = new Padding(0);
            TabCreditoCredito.Name = "TabCreditoCredito";
            TabCreditoCredito.Size = new Size(1222, 541);
            TabCreditoCredito.TabIndex = 0;
            TabCreditoCredito.Text = "Credito";
            TabCreditoCredito.UseVisualStyleBackColor = true;
            // 
            // GrpComision
            // 
            GrpComision.Controls.Add(FlEntregado);
            GrpComision.Controls.Add(GpbContrato);
            GrpComision.Controls.Add(label28);
            GrpComision.Controls.Add(SsComision);
            GrpComision.Controls.Add(GrdComision);
            GrpComision.Controls.Add(label4);
            GrpComision.Controls.Add(CoVendedor);
            GrpComision.Location = new Point(10, 220);
            GrpComision.Name = "GrpComision";
            GrpComision.Size = new Size(1080, 310);
            GrpComision.TabIndex = 91;
            GrpComision.TabStop = false;
            GrpComision.Text = "Comisión:";
            // 
            // FlEntregado
            // 
            FlEntregado.AutoSize = true;
            FlEntregado.Location = new Point(10, 107);
            FlEntregado.Name = "FlEntregado";
            FlEntregado.Size = new Size(183, 22);
            FlEntregado.TabIndex = 94;
            FlEntregado.Text = "Contratos entregado";
            FlEntregado.UseVisualStyleBackColor = true;
            FlEntregado.CheckedChanged += FlEntregado_CheckedChanged;
            // 
            // GpbContrato
            // 
            GpbContrato.Controls.Add(FlDniCargaFamiliar);
            GpbContrato.Controls.Add(FlDniPropietario);
            GpbContrato.Controls.Add(FlVoucherPago);
            GpbContrato.Controls.Add(FlCronograma);
            GpbContrato.Controls.Add(FlContratoNovaterra);
            GpbContrato.Controls.Add(FlFormularioSTP);
            GpbContrato.Controls.Add(FlContratoSeparacion);
            GpbContrato.Enabled = false;
            GpbContrato.Location = new Point(6, 123);
            GpbContrato.Margin = new Padding(0);
            GpbContrato.Name = "GpbContrato";
            GpbContrato.Padding = new Padding(0);
            GpbContrato.Size = new Size(334, 181);
            GpbContrato.TabIndex = 93;
            GpbContrato.TabStop = false;
            // 
            // FlDniCargaFamiliar
            // 
            FlDniCargaFamiliar.AutoSize = true;
            FlDniCargaFamiliar.Location = new Point(8, 150);
            FlDniCargaFamiliar.Name = "FlDniCargaFamiliar";
            FlDniCargaFamiliar.Size = new Size(158, 22);
            FlDniCargaFamiliar.TabIndex = 6;
            FlDniCargaFamiliar.Text = "DNI carga familiar";
            FlDniCargaFamiliar.UseVisualStyleBackColor = true;
            // 
            // FlDniPropietario
            // 
            FlDniPropietario.AutoSize = true;
            FlDniPropietario.Location = new Point(8, 127);
            FlDniPropietario.Name = "FlDniPropietario";
            FlDniPropietario.Size = new Size(139, 22);
            FlDniPropietario.TabIndex = 5;
            FlDniPropietario.Text = "DNI propietario";
            FlDniPropietario.UseVisualStyleBackColor = true;
            // 
            // FlVoucherPago
            // 
            FlVoucherPago.AutoSize = true;
            FlVoucherPago.Location = new Point(8, 104);
            FlVoucherPago.Name = "FlVoucherPago";
            FlVoucherPago.Size = new Size(129, 22);
            FlVoucherPago.TabIndex = 4;
            FlVoucherPago.Text = "Voucher pago";
            FlVoucherPago.UseVisualStyleBackColor = true;
            // 
            // FlCronograma
            // 
            FlCronograma.AutoSize = true;
            FlCronograma.Location = new Point(8, 86);
            FlCronograma.Name = "FlCronograma";
            FlCronograma.Size = new Size(121, 22);
            FlCronograma.TabIndex = 3;
            FlCronograma.Text = "Cronograma";
            FlCronograma.UseVisualStyleBackColor = true;
            // 
            // FlContratoNovaterra
            // 
            FlContratoNovaterra.AutoSize = true;
            FlContratoNovaterra.Location = new Point(8, 46);
            FlContratoNovaterra.Name = "FlContratoNovaterra";
            FlContratoNovaterra.Size = new Size(174, 22);
            FlContratoNovaterra.TabIndex = 2;
            FlContratoNovaterra.Text = "Contrato Novaterra";
            FlContratoNovaterra.UseVisualStyleBackColor = true;
            // 
            // FlFormularioSTP
            // 
            FlFormularioSTP.AutoSize = true;
            FlFormularioSTP.Location = new Point(8, 66);
            FlFormularioSTP.Name = "FlFormularioSTP";
            FlFormularioSTP.Size = new Size(140, 22);
            FlFormularioSTP.TabIndex = 1;
            FlFormularioSTP.Text = "Formulario STP";
            FlFormularioSTP.UseVisualStyleBackColor = true;
            // 
            // FlContratoSeparacion
            // 
            FlContratoSeparacion.AutoSize = true;
            FlContratoSeparacion.Location = new Point(8, 22);
            FlContratoSeparacion.Name = "FlContratoSeparacion";
            FlContratoSeparacion.Size = new Size(197, 22);
            FlContratoSeparacion.TabIndex = 0;
            FlContratoSeparacion.Text = "Contratode separación";
            FlContratoSeparacion.UseVisualStyleBackColor = true;
            // 
            // label28
            // 
            label28.AutoSize = true;
            label28.Location = new Point(520, 210);
            label28.Name = "label28";
            label28.Size = new Size(124, 18);
            label28.TabIndex = 92;
            label28.Text = "Total Comisión:";
            // 
            // SsComision
            // 
            SsComision.BorderStyle = BorderStyle.Fixed3D;
            SsComision.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsComision.ForeColor = Color.Black;
            SsComision.Location = new Point(650, 210);
            SsComision.Margin = new Padding(4, 0, 4, 0);
            SsComision.Name = "SsComision";
            SsComision.Size = new Size(120, 26);
            SsComision.TabIndex = 91;
            SsComision.TextAlign = ContentAlignment.MiddleRight;
            // 
            // GrdComision
            // 
            GrdComision.Location = new Point(350, 20);
            GrdComision.Margin = new Padding(0);
            GrdComision.Name = "GrdComision";
            GrdComision.Size = new Size(720, 180);
            GrdComision.TabIndex = 89;
            // 
            // CoCredito
            // 
            CoCredito.BorderStyle = BorderStyle.Fixed3D;
            CoCredito.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoCredito.ForeColor = Color.Black;
            CoCredito.Location = new Point(908, 11);
            CoCredito.Margin = new Padding(4, 0, 4, 0);
            CoCredito.Name = "CoCredito";
            CoCredito.Size = new Size(120, 26);
            CoCredito.TabIndex = 87;
            CoCredito.TextAlign = ContentAlignment.MiddleRight;
            // 
            // CoCreditoRef
            // 
            CoCreditoRef.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoCreditoRef.Location = new Point(706, 11);
            CoCreditoRef.Margin = new Padding(4);
            CoCreditoRef.Name = "CoCreditoRef";
            CoCreditoRef.Size = new Size(120, 26);
            CoCreditoRef.TabIndex = 80;
            CoCreditoRef.TextAlign = HorizontalAlignment.Right;
            // 
            // label26
            // 
            label26.AutoSize = true;
            label26.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label26.Location = new Point(516, 7);
            label26.Margin = new Padding(4, 0, 4, 0);
            label26.Name = "label26";
            label26.Size = new Size(179, 18);
            label26.TabIndex = 81;
            label26.Text = "Codigo Crédito Referencia:";
            // 
            // label24
            // 
            label24.AutoSize = true;
            label24.Location = new Point(830, 7);
            label24.Name = "label24";
            label24.Size = new Size(67, 18);
            label24.TabIndex = 31;
            label24.Text = "Codigo:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnCreditoGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Location = new Point(1107, 0);
            groupBox4.Margin = new Padding(4);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(4);
            groupBox4.Size = new Size(115, 541);
            groupBox4.TabIndex = 29;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnCreditoGraba
            // 
            BtnCreditoGraba.Location = new Point(8, 24);
            BtnCreditoGraba.Margin = new Padding(4);
            BtnCreditoGraba.Name = "BtnCreditoGraba";
            BtnCreditoGraba.Size = new Size(100, 30);
            BtnCreditoGraba.TabIndex = 7;
            BtnCreditoGraba.Text = "Grabar";
            BtnCreditoGraba.UseVisualStyleBackColor = true;
            
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(CoCliente);
            groupBox2.Controls.Add(CoModoPago);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(SsDescuento);
            groupBox2.Controls.Add(FeCredito);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(SsCostoTotal);
            groupBox2.Controls.Add(label13);
            groupBox2.Controls.Add(LblCostoTotal);
            groupBox2.Location = new Point(5, 125);
            groupBox2.Margin = new Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4);
            groupBox2.Size = new Size(1090, 81);
            groupBox2.TabIndex = 7;
            groupBox2.TabStop = false;
            groupBox2.Text = "Venta:";
            // 
            // CoCliente
            // 
            CoCliente.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoCliente.Location = new Point(265, 48);
            CoCliente.Name = "CoCliente";
            CoCliente.Size = new Size(273, 26);
            CoCliente.TabIndex = 82;
            CoCliente.TipoPersona = null;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label27);
            groupBox1.Controls.Add(label16);
            groupBox1.Controls.Add(CoEstadoBono);
            groupBox1.Controls.Add(CoLote);
            groupBox1.Controls.Add(Lote_SsCosto);
            groupBox1.Controls.Add(label15);
            groupBox1.Controls.Add(CoManzana);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(CoBono);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(LblLote);
            groupBox1.Location = new Point(5, 40);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(1090, 82);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Inmueble:";
            // 
            // label27
            // 
            label27.AutoSize = true;
            label27.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label27.Location = new Point(393, 50);
            label27.Margin = new Padding(4, 0, 4, 0);
            label27.Name = "label27";
            label27.Size = new Size(14, 18);
            label27.TabIndex = 92;
            label27.Text = "-";
            // 
            // label16
            // 
            label16.AutoSize = true;
            label16.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label16.Location = new Point(543, 26);
            label16.Margin = new Padding(4, 0, 4, 0);
            label16.Name = "label16";
            label16.Size = new Size(95, 18);
            label16.TabIndex = 91;
            label16.Text = "Estado Bono:";
            // 
            // CoEstadoBono
            // 
            CoEstadoBono.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstadoBono.FormattingEnabled = true;
            CoEstadoBono.Location = new Point(543, 47);
            CoEstadoBono.Margin = new Padding(4);
            CoEstadoBono.Name = "CoEstadoBono";
            CoEstadoBono.Size = new Size(250, 26);
            CoEstadoBono.TabIndex = 88;
            // 
            // Lote_SsCosto
            // 
            Lote_SsCosto.BorderStyle = BorderStyle.Fixed3D;
            Lote_SsCosto.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Lote_SsCosto.ForeColor = Color.Black;
            Lote_SsCosto.Location = new Point(265, 47);
            Lote_SsCosto.Margin = new Padding(4, 0, 4, 0);
            Lote_SsCosto.Name = "Lote_SsCosto";
            Lote_SsCosto.Size = new Size(120, 26);
            Lote_SsCosto.TabIndex = 84;
            Lote_SsCosto.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label15
            // 
            label15.AutoSize = true;
            label15.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label15.Location = new Point(265, 22);
            label15.Margin = new Padding(4, 0, 4, 0);
            label15.Name = "label15";
            label15.Size = new Size(50, 18);
            label15.TabIndex = 81;
            label15.Text = "Costo:";
            // 
            // LblLote
            // 
            LblLote.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblLote.ImageAlign = ContentAlignment.MiddleRight;
            LblLote.Location = new Point(134, 23);
            LblLote.Margin = new Padding(4, 0, 4, 0);
            LblLote.Name = "LblLote";
            LblLote.Size = new Size(120, 25);
            LblLote.TabIndex = 86;
            LblLote.Text = "Lote:";
            LblLote.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // TabCreditoCuota
            // 
            TabCreditoCuota.Controls.Add(GrdCuota);
            TabCreditoCuota.Controls.Add(GrdCuotaProceso);
            TabCreditoCuota.Location = new Point(4, 27);
            TabCreditoCuota.Margin = new Padding(0);
            TabCreditoCuota.Name = "TabCreditoCuota";
            TabCreditoCuota.Size = new Size(1222, 541);
            TabCreditoCuota.TabIndex = 2;
            TabCreditoCuota.Text = "Pagos";
            TabCreditoCuota.UseVisualStyleBackColor = true;
            // 
            // GrdCuota
            // 
            GrdCuota.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdCuota.Location = new Point(0, 142);
            GrdCuota.Margin = new Padding(0);
            GrdCuota.Name = "GrdCuota";
            GrdCuota.SettingMaster = null;
            GrdCuota.Size = new Size(1222, 399);
            GrdCuota.TabIndex = 37;
            // 
            // GrdCuotaProceso
            // 
            GrdCuotaProceso.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            GrdCuotaProceso.Location = new Point(0, 0);
            GrdCuotaProceso.Margin = new Padding(0);
            GrdCuotaProceso.Name = "GrdCuotaProceso";
            GrdCuotaProceso.Size = new Size(1228, 142);
            GrdCuotaProceso.TabIndex = 36;
            // 
            // TabCreditoVenta
            // 
            TabCreditoVenta.Controls.Add(GrdDocumento);
            TabCreditoVenta.Location = new Point(4, 27);
            TabCreditoVenta.Margin = new Padding(0);
            TabCreditoVenta.Name = "TabCreditoVenta";
            TabCreditoVenta.Size = new Size(1222, 541);
            TabCreditoVenta.TabIndex = 4;
            TabCreditoVenta.Text = "Comprobantes";
            TabCreditoVenta.UseVisualStyleBackColor = true;
            // 
            // GrdDocumento
            // 
            GrdDocumento.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdDocumento.Location = new Point(0, 0);
            GrdDocumento.Margin = new Padding(0);
            GrdDocumento.Name = "GrdDocumento";
            GrdDocumento.SettingMaster = null;
            GrdDocumento.Size = new Size(1222, 541);
            GrdDocumento.TabIndex = 0;
            // 
            // TabCreditoRecibo
            // 
            TabCreditoRecibo.Controls.Add(GrdDocPago);
            TabCreditoRecibo.Location = new Point(4, 27);
            TabCreditoRecibo.Margin = new Padding(0);
            TabCreditoRecibo.Name = "TabCreditoRecibo";
            TabCreditoRecibo.Size = new Size(1222, 541);
            TabCreditoRecibo.TabIndex = 3;
            TabCreditoRecibo.Text = "Recibos";
            TabCreditoRecibo.UseVisualStyleBackColor = true;
            // 
            // GrdDocPago
            // 
            GrdDocPago.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdDocPago.Location = new Point(0, 0);
            GrdDocPago.Margin = new Padding(0);
            GrdDocPago.Name = "GrdDocPago";
            GrdDocPago.SettingMaster = null;
            GrdDocPago.Size = new Size(1222, 541);
            GrdDocPago.TabIndex = 0;
            // 
            // MnuCuotaNuevo
            // 
            MnuCuotaNuevo.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            MnuCuotaNuevo.Items.AddRange(new ToolStripItem[] { MnuCuotaNuevoSeparacion, MnuCuotaNuevoInicial, MnuCuotaNuevoAbono, MnuCuotaNuevoPenalidad });
            MnuCuotaNuevo.Name = "MnuCuotaNuevo";
            MnuCuotaNuevo.Size = new Size(159, 92);
            // 
            // MnuCuotaNuevoSeparacion
            // 
            MnuCuotaNuevoSeparacion.Name = "MnuCuotaNuevoSeparacion";
            MnuCuotaNuevoSeparacion.Size = new Size(158, 22);
            MnuCuotaNuevoSeparacion.Text = "Separación";
            // 
            // MnuCuotaNuevoInicial
            // 
            MnuCuotaNuevoInicial.Name = "MnuCuotaNuevoInicial";
            MnuCuotaNuevoInicial.Size = new Size(158, 22);
            MnuCuotaNuevoInicial.Text = "Inicial";
            // 
            // MnuCuotaNuevoAbono
            // 
            MnuCuotaNuevoAbono.Name = "MnuCuotaNuevoAbono";
            MnuCuotaNuevoAbono.Size = new Size(158, 22);
            MnuCuotaNuevoAbono.Text = "Abono";
            // 
            // MnuCuotaNuevoPenalidad
            // 
            MnuCuotaNuevoPenalidad.Name = "MnuCuotaNuevoPenalidad";
            MnuCuotaNuevoPenalidad.Size = new Size(158, 22);
            MnuCuotaNuevoPenalidad.Text = "Penalidad";
            // 
            // GrpResumen
            // 
            GrpResumen.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrpResumen.Controls.Add(label22);
            GrpResumen.Controls.Add(label17);
            GrpResumen.Controls.Add(SsFinanciamiento);
            GrpResumen.Controls.Add(label18);
            GrpResumen.Controls.Add(LblResumen_QtCuotaVencio);
            GrpResumen.Controls.Add(LblResumen_QtCuotaPago);
            GrpResumen.Controls.Add(label14);
            GrpResumen.Controls.Add(label20);
            GrpResumen.Controls.Add(label21);
            GrpResumen.Controls.Add(Deuda);
            GrpResumen.Controls.Add(LblResumen_TotalDeuda);
            GrpResumen.Controls.Add(LblResumen_SsAmortizacionPagoCredito);
            GrpResumen.Controls.Add(label25);
            GrpResumen.Controls.Add(label9);
            GrpResumen.Controls.Add(label19);
            GrpResumen.Controls.Add(label23);
            GrpResumen.Controls.Add(label8);
            GrpResumen.Controls.Add(LblResumen_SsInteresPagoCredito);
            GrpResumen.Controls.Add(LblResumen_TotalPagado);
            GrpResumen.Controls.Add(label3);
            GrpResumen.Controls.Add(LblResumen_SsMoraPagoCredito);
            GrpResumen.Controls.Add(label1);
            GrpResumen.Location = new Point(0, 572);
            GrpResumen.Margin = new Padding(0);
            GrpResumen.Name = "GrpResumen";
            GrpResumen.Padding = new Padding(0);
            GrpResumen.Size = new Size(1105, 95);
            GrpResumen.TabIndex = 84;
            GrpResumen.TabStop = false;
            GrpResumen.Text = "Resumen:";
            // 
            // label22
            // 
            label22.BackColor = Color.Black;
            label22.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label22.Location = new Point(786, 16);
            label22.Margin = new Padding(4, 0, 4, 0);
            label22.Name = "label22";
            label22.Size = new Size(1, 70);
            label22.TabIndex = 126;
            // 
            // label17
            // 
            label17.BackColor = Color.Black;
            label17.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label17.Location = new Point(566, 16);
            label17.Margin = new Padding(4, 0, 4, 0);
            label17.Name = "label17";
            label17.Size = new Size(1, 70);
            label17.TabIndex = 125;
            // 
            // SsFinanciamiento
            // 
            SsFinanciamiento.BorderStyle = BorderStyle.Fixed3D;
            SsFinanciamiento.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            SsFinanciamiento.ForeColor = Color.Black;
            SsFinanciamiento.Location = new Point(129, 43);
            SsFinanciamiento.Margin = new Padding(4, 0, 4, 0);
            SsFinanciamiento.Name = "SsFinanciamiento";
            SsFinanciamiento.Size = new Size(120, 21);
            SsFinanciamiento.TabIndex = 124;
            SsFinanciamiento.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label18
            // 
            label18.AutoSize = true;
            label18.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label18.Location = new Point(13, 43);
            label18.Margin = new Padding(4, 0, 4, 0);
            label18.Name = "label18";
            label18.Size = new Size(108, 18);
            label18.TabIndex = 123;
            label18.Text = "Financiamiento:";
            // 
            // LblResumen_QtCuotaVencio
            // 
            LblResumen_QtCuotaVencio.BorderStyle = BorderStyle.Fixed3D;
            LblResumen_QtCuotaVencio.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblResumen_QtCuotaVencio.ForeColor = Color.Red;
            LblResumen_QtCuotaVencio.Location = new Point(963, 36);
            LblResumen_QtCuotaVencio.Margin = new Padding(4, 0, 4, 0);
            LblResumen_QtCuotaVencio.Name = "LblResumen_QtCuotaVencio";
            LblResumen_QtCuotaVencio.Size = new Size(120, 21);
            LblResumen_QtCuotaVencio.TabIndex = 102;
            LblResumen_QtCuotaVencio.TextAlign = ContentAlignment.MiddleRight;
            // 
            // LblResumen_QtCuotaPago
            // 
            LblResumen_QtCuotaPago.BorderStyle = BorderStyle.Fixed3D;
            LblResumen_QtCuotaPago.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblResumen_QtCuotaPago.ForeColor = Color.Blue;
            LblResumen_QtCuotaPago.Location = new Point(963, 65);
            LblResumen_QtCuotaPago.Margin = new Padding(4, 0, 4, 0);
            LblResumen_QtCuotaPago.Name = "LblResumen_QtCuotaPago";
            LblResumen_QtCuotaPago.Size = new Size(120, 21);
            LblResumen_QtCuotaPago.TabIndex = 104;
            LblResumen_QtCuotaPago.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label14
            // 
            label14.BackColor = Color.Black;
            label14.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label14.Location = new Point(270, 16);
            label14.Margin = new Padding(4, 0, 4, 0);
            label14.Name = "label14";
            label14.Size = new Size(1, 70);
            label14.TabIndex = 122;
            // 
            // label20
            // 
            label20.AutoSize = true;
            label20.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label20.Location = new Point(817, 36);
            label20.Margin = new Padding(4, 0, 4, 0);
            label20.Name = "label20";
            label20.Size = new Size(136, 18);
            label20.TabIndex = 101;
            label20.Text = "# Cuotas Vencidas:";
            // 
            // label21
            // 
            label21.AutoSize = true;
            label21.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label21.Location = new Point(817, 65);
            label21.Margin = new Padding(4, 0, 4, 0);
            label21.Name = "label21";
            label21.Size = new Size(134, 18);
            label21.TabIndex = 103;
            label21.Text = "# Cuotas Pagadas:";
            // 
            // Deuda
            // 
            Deuda.AutoSize = true;
            Deuda.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Deuda.Location = new Point(580, 44);
            Deuda.Margin = new Padding(4, 0, 4, 0);
            Deuda.Name = "Deuda";
            Deuda.Size = new Size(55, 18);
            Deuda.TabIndex = 105;
            Deuda.Text = "Deuda:";
            // 
            // LblResumen_TotalDeuda
            // 
            LblResumen_TotalDeuda.BorderStyle = BorderStyle.Fixed3D;
            LblResumen_TotalDeuda.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            LblResumen_TotalDeuda.ForeColor = Color.Red;
            LblResumen_TotalDeuda.Location = new Point(643, 42);
            LblResumen_TotalDeuda.Margin = new Padding(4, 0, 4, 0);
            LblResumen_TotalDeuda.Name = "LblResumen_TotalDeuda";
            LblResumen_TotalDeuda.Size = new Size(120, 21);
            LblResumen_TotalDeuda.TabIndex = 106;
            LblResumen_TotalDeuda.TextAlign = ContentAlignment.MiddleRight;
            // 
            // LblResumen_SsAmortizacionPagoCredito
            // 
            LblResumen_SsAmortizacionPagoCredito.BorderStyle = BorderStyle.Fixed3D;
            LblResumen_SsAmortizacionPagoCredito.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            LblResumen_SsAmortizacionPagoCredito.ForeColor = Color.Black;
            LblResumen_SsAmortizacionPagoCredito.Location = new Point(404, 12);
            LblResumen_SsAmortizacionPagoCredito.Margin = new Padding(4, 0, 4, 0);
            LblResumen_SsAmortizacionPagoCredito.Name = "LblResumen_SsAmortizacionPagoCredito";
            LblResumen_SsAmortizacionPagoCredito.Size = new Size(120, 20);
            LblResumen_SsAmortizacionPagoCredito.TabIndex = 94;
            LblResumen_SsAmortizacionPagoCredito.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label25.Location = new Point(283, 12);
            label25.Margin = new Padding(4, 0, 4, 0);
            label25.Name = "label25";
            label25.Size = new Size(108, 18);
            label25.TabIndex = 93;
            label25.Text = "Capital pagado:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label9.Location = new Point(532, 52);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(20, 18);
            label9.TabIndex = 121;
            label9.Text = "=";
            // 
            // label19
            // 
            label19.AutoSize = true;
            label19.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label19.Location = new Point(283, 32);
            label19.Margin = new Padding(4, 0, 4, 0);
            label19.Name = "label19";
            label19.Size = new Size(113, 18);
            label19.TabIndex = 89;
            label19.Text = "Interes pagado:";
            // 
            // label23
            // 
            label23.AutoSize = true;
            label23.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label23.Location = new Point(283, 72);
            label23.Margin = new Padding(4, 0, 4, 0);
            label23.Name = "label23";
            label23.Size = new Size(110, 18);
            label23.TabIndex = 95;
            label23.Text = "Total Pagado:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label8.Location = new Point(532, 32);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(20, 18);
            label8.TabIndex = 120;
            label8.Text = "+";
            // 
            // LblResumen_SsInteresPagoCredito
            // 
            LblResumen_SsInteresPagoCredito.BorderStyle = BorderStyle.Fixed3D;
            LblResumen_SsInteresPagoCredito.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblResumen_SsInteresPagoCredito.ForeColor = Color.Black;
            LblResumen_SsInteresPagoCredito.Location = new Point(404, 32);
            LblResumen_SsInteresPagoCredito.Margin = new Padding(4, 0, 4, 0);
            LblResumen_SsInteresPagoCredito.Name = "LblResumen_SsInteresPagoCredito";
            LblResumen_SsInteresPagoCredito.Size = new Size(120, 20);
            LblResumen_SsInteresPagoCredito.TabIndex = 90;
            LblResumen_SsInteresPagoCredito.TextAlign = ContentAlignment.MiddleRight;
            // 
            // LblResumen_TotalPagado
            // 
            LblResumen_TotalPagado.BorderStyle = BorderStyle.Fixed3D;
            LblResumen_TotalPagado.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            LblResumen_TotalPagado.ForeColor = Color.FromArgb(0, 0, 192);
            LblResumen_TotalPagado.Location = new Point(404, 72);
            LblResumen_TotalPagado.Margin = new Padding(4, 0, 4, 0);
            LblResumen_TotalPagado.Name = "LblResumen_TotalPagado";
            LblResumen_TotalPagado.Size = new Size(120, 20);
            LblResumen_TotalPagado.TabIndex = 96;
            LblResumen_TotalPagado.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            label3.Location = new Point(532, 12);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(20, 18);
            label3.TabIndex = 119;
            label3.Text = "+";
            // 
            // LblResumen_SsMoraPagoCredito
            // 
            LblResumen_SsMoraPagoCredito.BorderStyle = BorderStyle.Fixed3D;
            LblResumen_SsMoraPagoCredito.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblResumen_SsMoraPagoCredito.ForeColor = Color.Black;
            LblResumen_SsMoraPagoCredito.Location = new Point(404, 52);
            LblResumen_SsMoraPagoCredito.Margin = new Padding(4, 0, 4, 0);
            LblResumen_SsMoraPagoCredito.Name = "LblResumen_SsMoraPagoCredito";
            LblResumen_SsMoraPagoCredito.Size = new Size(120, 20);
            LblResumen_SsMoraPagoCredito.TabIndex = 99;
            LblResumen_SsMoraPagoCredito.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(283, 52);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(99, 18);
            label1.TabIndex = 100;
            label1.Text = "Mora pagada:";
            // 
            // BtnCreditoSale
            // 
            BtnCreditoSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnCreditoSale.Location = new Point(1120, 603);
            BtnCreditoSale.Margin = new Padding(4);
            BtnCreditoSale.Name = "BtnCreditoSale";
            BtnCreditoSale.Size = new Size(100, 30);
            BtnCreditoSale.TabIndex = 85;
            BtnCreditoSale.Text = "Salir";
            BtnCreditoSale.UseVisualStyleBackColor = true;
            // 
            // FrmCreditoGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1233, 667);
            Controls.Add(BtnCreditoSale);
            Controls.Add(GrpResumen);
            Controls.Add(TabCredito);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmCreditoGetById";
            Text = "Credito";
            TabCredito.ResumeLayout(false);
            TabCreditoCredito.ResumeLayout(false);
            TabCreditoCredito.PerformLayout();
            GrpComision.ResumeLayout(false);
            GrpComision.PerformLayout();
            GpbContrato.ResumeLayout(false);
            GpbContrato.PerformLayout();
            groupBox4.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            TabCreditoCuota.ResumeLayout(false);
            TabCreditoVenta.ResumeLayout(false);
            TabCreditoRecibo.ResumeLayout(false);
            MnuCuotaNuevo.ResumeLayout(false);
            GrpResumen.ResumeLayout(false);
            GrpResumen.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private Label label2;
        private ComboBox CoVendedor;
        private Label label4;
        private ComboBox CoLote;
        private ComboBox CoManzana;
        private Label label5;
        private DateTimePicker FeCredito;
        private Label label6;
        private ComboBox CoModoPago;
        private Label label7;
        private Label label11;
        private ComboBox CoBono;
        private Label LblCostoTotal;
        private TextBox SsCostoTotal;
        private Label label13;
        private TextBox SsDescuento;
        private TabControl TabCredito;
        private TabPage TabCreditoCredito;
        private TabPage TabCreditoCambioTitularidad;
        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private Label label15;
        private Label Lote_SsCosto;
        private GroupBox groupBox4;
        private Button BtnCreditoGraba;
        private TabPage TabCuota;
        private TabPage TabCreditoCuota;
        private Button BtnCuotaNuevo;
        private TabPage TabCreditoRecibo;
        private ContextMenuStrip MnuCuotaNuevo;
        private ToolStripMenuItem MnuCuotaNuevoInicial;
        private ToolStripMenuItem MnuCuotaNuevoSeparacion;
        private ToolStripMenuItem MnuCuotaNuevoAbono;
        private GroupBox GrpResumen;
        private Label label20;
        private Label LblResumen_QtCuotaVencio;
        private Label LblResumen_QtCuotaPago;
        private Label label21;
        private Label label1;
        private Label LblResumen_SsMoraPagoCredito;
        private Label LblResumen_TotalPagado;
        private Label label23;
        private Label LblResumen_SsAmortizacionPagoCredito;
        private Label label25;
        private Label LblResumen_SsInteresPagoCredito;
        private Label label19;
        private Label LblResumen_TotalDeuda;
        private Label Deuda;
        private Label label14;
        private Label label9;
        private Label label8;
        private Label label3;
        private Label label10;
        private Label SsFinanciamiento;
        private Label label18;
        private TabPage TabCreditoVenta;
        private Label LblLote;
        private Button BtnCreditoSale;
        private Mozo.Control.MzGrid GrdCuotaProceso;
        private Label label24;
        private TextBox CoCreditoRef;
        private Label label26;
        private Label CoCredito;
        private ToolStripMenuItem MnuCuotaNuevoPenalidad;
        private ComboBox CoEstadoBono;
        private Label label16;
        private Maestro.Persona.Control.PersonaBusca CoCliente;
        private Label label27;
        private GroupBox GrpComision;
        private Label label28;
        private Label SsComision;
        private Mozo.Control.MzGrid GrdComision;
        private Mozo.Control.MzGridMasterDetail GrdCuota;
        private Mozo.Control.MzGridMasterDetail GrdDocumento;
        private Mozo.Control.MzGridMasterDetail GrdDocPago;
        private Label label17;
        private Label label22;
        private GroupBox GpbContrato;
        private CheckBox FlContratoSeparacion;
        private CheckBox FlDniCargaFamiliar;
        private CheckBox FlDniPropietario;
        private CheckBox FlVoucherPago;
        private CheckBox FlCronograma;
        private CheckBox FlContratoNovaterra;
        private CheckBox FlFormularioSTP;
        private CheckBox FlEntregado;
    }
}
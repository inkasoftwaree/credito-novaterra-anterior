namespace Logistica.Rrhh.Contrato
{
    partial class FrmContratoGetById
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
            label2 = new Label();
            label3 = new Label();
            SsMontoBruto = new TextBox();
            TxDescripcion = new TextBox();
            groupBox1 = new GroupBox();
            BtnContratoSale = new Button();
            BtnContratoGraba = new Button();
            cc = new Label();
            FeContrato = new DateTimePicker();
            FeInicio = new DateTimePicker();
            label5 = new Label();
            FeFinal = new DateTimePicker();
            label6 = new Label();
            CoPerfil = new ComboBox();
            label1 = new Label();
            FlComisionistaVenta = new CheckBox();
            GrpComision = new GroupBox();
            SsMonto2 = new TextBox();
            label7 = new Label();
            SsMonto1 = new TextBox();
            Credito = new Label();
            groupBox1.SuspendLayout();
            GrpComision.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(9, 130);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(54, 18);
            label2.TabIndex = 2;
            label2.Text = "Monto:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(8, 280);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(85, 18);
            label3.TabIndex = 3;
            label3.Text = "Descripción:";
            // 
            // SsMontoBruto
            // 
            SsMontoBruto.Location = new Point(130, 130);
            SsMontoBruto.Margin = new Padding(4);
            SsMontoBruto.Name = "SsMontoBruto";
            SsMontoBruto.Size = new Size(120, 26);
            SsMontoBruto.TabIndex = 3;
            SsMontoBruto.Tag = "";
            SsMontoBruto.TextAlign = HorizontalAlignment.Right;
            // 
            // TxDescripcion
            // 
            TxDescripcion.Location = new Point(130, 280);
            TxDescripcion.Margin = new Padding(4);
            TxDescripcion.MaxLength = 400;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(400, 52);
            TxDescripcion.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnContratoSale);
            groupBox1.Controls.Add(BtnContratoGraba);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(541, 0);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(115, 342);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnContratoSale
            // 
            BtnContratoSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnContratoSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnContratoSale.Location = new Point(9, 306);
            BtnContratoSale.Margin = new Padding(4);
            BtnContratoSale.Name = "BtnContratoSale";
            BtnContratoSale.Size = new Size(100, 30);
            BtnContratoSale.TabIndex = 9;
            BtnContratoSale.Text = "Salir";
            BtnContratoSale.UseVisualStyleBackColor = true;
            BtnContratoSale.Click += BtnLoteSale_Click;
            // 
            // BtnContratoGraba
            // 
            BtnContratoGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnContratoGraba.Location = new Point(8, 24);
            BtnContratoGraba.Margin = new Padding(4);
            BtnContratoGraba.Name = "BtnContratoGraba";
            BtnContratoGraba.Size = new Size(100, 30);
            BtnContratoGraba.TabIndex = 8;
            BtnContratoGraba.Text = "Grabar";
            BtnContratoGraba.UseVisualStyleBackColor = true;
            BtnContratoGraba.Click += BtnLoteGraba_Click;
            // 
            // cc
            // 
            cc.AutoSize = true;
            cc.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cc.Location = new Point(13, 49);
            cc.Margin = new Padding(5, 0, 5, 0);
            cc.Name = "cc";
            cc.Size = new Size(113, 18);
            cc.TabIndex = 15;
            cc.Text = "Fecha Contrato:";
            // 
            // FeContrato
            // 
            FeContrato.Location = new Point(130, 50);
            FeContrato.Name = "FeContrato";
            FeContrato.Size = new Size(120, 26);
            FeContrato.TabIndex = 0;
            // 
            // FeInicio
            // 
            FeInicio.Location = new Point(130, 90);
            FeInicio.Name = "FeInicio";
            FeInicio.Size = new Size(120, 26);
            FeInicio.TabIndex = 1;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(13, 89);
            label5.Margin = new Padding(5, 0, 5, 0);
            label5.Name = "label5";
            label5.Size = new Size(86, 18);
            label5.TabIndex = 33;
            label5.Text = "Fecha inicio:";
            // 
            // FeFinal
            // 
            FeFinal.Location = new Point(400, 90);
            FeFinal.Name = "FeFinal";
            FeFinal.Size = new Size(120, 26);
            FeFinal.TabIndex = 2;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(270, 90);
            label6.Margin = new Padding(5, 0, 5, 0);
            label6.Name = "label6";
            label6.Size = new Size(82, 18);
            label6.TabIndex = 35;
            label6.Text = "Fecha final:";
            // 
            // CoPerfil
            // 
            CoPerfil.DropDownStyle = ComboBoxStyle.DropDownList;
            CoPerfil.FormattingEnabled = true;
            CoPerfil.Location = new Point(130, 10);
            CoPerfil.Name = "CoPerfil";
            CoPerfil.Size = new Size(390, 26);
            CoPerfil.TabIndex = 36;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 10);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(43, 18);
            label1.TabIndex = 37;
            label1.Text = "Perfil:";
            // 
            // FlComisionistaVenta
            // 
            FlComisionistaVenta.AutoSize = true;
            FlComisionistaVenta.Location = new Point(10, 160);
            FlComisionistaVenta.Name = "FlComisionistaVenta";
            FlComisionistaVenta.Size = new Size(199, 22);
            FlComisionistaVenta.TabIndex = 38;
            FlComisionistaVenta.Text = "Comisionista de venta:";
            FlComisionistaVenta.UseVisualStyleBackColor = true;
            FlComisionistaVenta.CheckedChanged += FlComisionistaVenta_CheckedChanged;
            // 
            // GrpComision
            // 
            GrpComision.Controls.Add(SsMonto2);
            GrpComision.Controls.Add(label7);
            GrpComision.Controls.Add(SsMonto1);
            GrpComision.Controls.Add(Credito);
            GrpComision.Location = new Point(10, 180);
            GrpComision.Margin = new Padding(0);
            GrpComision.Name = "GrpComision";
            GrpComision.Padding = new Padding(0);
            GrpComision.Size = new Size(260, 90);
            GrpComision.TabIndex = 39;
            GrpComision.TabStop = false;
            // 
            // SsMonto2
            // 
            SsMonto2.Location = new Point(130, 50);
            SsMonto2.Margin = new Padding(4);
            SsMonto2.Name = "SsMonto2";
            SsMonto2.Size = new Size(120, 26);
            SsMonto2.TabIndex = 7;
            SsMonto2.Tag = "";
            SsMonto2.TextAlign = HorizontalAlignment.Right;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(10, 50);
            label7.Margin = new Padding(4, 0, 4, 0);
            label7.Name = "label7";
            label7.Size = new Size(67, 18);
            label7.TabIndex = 6;
            label7.Text = "Contado:";
            // 
            // SsMonto1
            // 
            SsMonto1.Location = new Point(130, 20);
            SsMonto1.Margin = new Padding(4);
            SsMonto1.Name = "SsMonto1";
            SsMonto1.Size = new Size(120, 26);
            SsMonto1.TabIndex = 5;
            SsMonto1.Tag = "";
            SsMonto1.TextAlign = HorizontalAlignment.Right;
            // 
            // Credito
            // 
            Credito.AutoSize = true;
            Credito.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Credito.Location = new Point(10, 20);
            Credito.Margin = new Padding(4, 0, 4, 0);
            Credito.Name = "Credito";
            Credito.Size = new Size(58, 18);
            Credito.TabIndex = 4;
            Credito.Text = "Crédito:";
            // 
            // FrmContratoGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(656, 342);
            Controls.Add(FlComisionistaVenta);
            Controls.Add(GrpComision);
            Controls.Add(label1);
            Controls.Add(CoPerfil);
            Controls.Add(FeFinal);
            Controls.Add(label6);
            Controls.Add(FeInicio);
            Controls.Add(label5);
            Controls.Add(FeContrato);
            Controls.Add(cc);
            Controls.Add(groupBox1);
            Controls.Add(TxDescripcion);
            Controls.Add(SsMontoBruto);
            Controls.Add(label3);
            Controls.Add(label2);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmContratoGetById";
            Text = "Contrato";
            Load += FrmLoteGetById_Load;
            groupBox1.ResumeLayout(false);
            GrpComision.ResumeLayout(false);
            GrpComision.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox CoManzana;
        private Label label2;
        private Label label3;
        private TextBox SsMontoBruto;
        private TextBox TxDescripcion;
        private GroupBox groupBox1;
        private Button BtnContratoSale;
        private Button BtnContratoGraba;
        private Label Credito;
        private Label cc;
        private DateTimePicker FeContrato;
        private DateTimePicker FeInicio;
        private Label label5;
        private DateTimePicker FeFinal;
        private Label label6;
        private ComboBox CoPerfil;
        private CheckBox FlComisionistaVenta;
        private GroupBox GrpComision;
        private TextBox SsMonto2;
        private Label label7;
        private TextBox SsMonto1;
    }
}
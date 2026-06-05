namespace Logistica.Credito.Venta
{
    partial class FrmVentaEstReg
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
            BtnVentaGraba = new Button();
            BtnVentaSale = new Button();
            LblCoEstReg = new Label();
            CoEstReg = new ComboBox();
            PnNC = new Panel();
            NoTipoDocumentoTributario = new Label();
            SsMonto = new Label();
            label25 = new Label();
            label1 = new Label();
            label6 = new Label();
            NuDocumento = new TextBox();
            FeDocumento = new DateTimePicker();
            TxDescripcion = new TextBox();
            label3 = new Label();
            GrdDocPago = new Mozo.Control.MzGridMasterDetail();
            groupBox4.SuspendLayout();
            PnNC.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnVentaGraba);
            groupBox4.Controls.Add(BtnVentaSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(822, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 294);
            groupBox4.TabIndex = 106;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnVentaGraba
            // 
            BtnVentaGraba.ImageAlign = ContentAlignment.MiddleLeft;
            BtnVentaGraba.Location = new Point(8, 24);
            BtnVentaGraba.Margin = new Padding(0);
            BtnVentaGraba.Name = "BtnVentaGraba";
            BtnVentaGraba.Size = new Size(100, 30);
            BtnVentaGraba.TabIndex = 12;
            BtnVentaGraba.Text = "Grabar";
            BtnVentaGraba.UseVisualStyleBackColor = true;
            BtnVentaGraba.Click += BtnVentaGraba_Click;
            // 
            // BtnVentaSale
            // 
            BtnVentaSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnVentaSale.ImageAlign = ContentAlignment.MiddleLeft;
            BtnVentaSale.Location = new Point(5, 255);
            BtnVentaSale.Margin = new Padding(0);
            BtnVentaSale.Name = "BtnVentaSale";
            BtnVentaSale.Size = new Size(100, 30);
            BtnVentaSale.TabIndex = 13;
            BtnVentaSale.Text = "Salir";
            BtnVentaSale.UseVisualStyleBackColor = true;
            BtnVentaSale.Click += BtnVentaSale_Click;
            // 
            // LblCoEstReg
            // 
            LblCoEstReg.AutoSize = true;
            LblCoEstReg.Location = new Point(9, 13);
            LblCoEstReg.Margin = new Padding(4, 0, 4, 0);
            LblCoEstReg.Name = "LblCoEstReg";
            LblCoEstReg.Size = new Size(66, 18);
            LblCoEstReg.TabIndex = 103;
            LblCoEstReg.Text = "Estado:";
            // 
            // CoEstReg
            // 
            CoEstReg.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstReg.FormattingEnabled = true;
            CoEstReg.Location = new Point(110, 13);
            CoEstReg.Margin = new Padding(4);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(100, 26);
            CoEstReg.TabIndex = 102;
            CoEstReg.SelectedIndexChanged += CoEstReg_SelectedIndexChanged;
            // 
            // PnNC
            // 
            PnNC.Controls.Add(GrdDocPago);
            PnNC.Controls.Add(NoTipoDocumentoTributario);
            PnNC.Controls.Add(SsMonto);
            PnNC.Controls.Add(label25);
            PnNC.Controls.Add(label1);
            PnNC.Controls.Add(label6);
            PnNC.Controls.Add(NuDocumento);
            PnNC.Controls.Add(FeDocumento);
            PnNC.Controls.Add(TxDescripcion);
            PnNC.Controls.Add(label3);
            PnNC.Location = new Point(9, 46);
            PnNC.Name = "PnNC";
            PnNC.Size = new Size(805, 239);
            PnNC.TabIndex = 173;
            // 
            // NoTipoDocumentoTributario
            // 
            NoTipoDocumentoTributario.BorderStyle = BorderStyle.Fixed3D;
            NoTipoDocumentoTributario.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            NoTipoDocumentoTributario.ForeColor = Color.Black;
            NoTipoDocumentoTributario.Location = new Point(103, 0);
            NoTipoDocumentoTributario.Margin = new Padding(4, 0, 4, 0);
            NoTipoDocumentoTributario.Name = "NoTipoDocumentoTributario";
            NoTipoDocumentoTributario.Size = new Size(182, 26);
            NoTipoDocumentoTributario.TabIndex = 182;
            NoTipoDocumentoTributario.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // SsMonto
            // 
            SsMonto.BorderStyle = BorderStyle.Fixed3D;
            SsMonto.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            SsMonto.ForeColor = Color.Black;
            SsMonto.Location = new Point(675, 0);
            SsMonto.Margin = new Padding(4, 0, 4, 0);
            SsMonto.Name = "SsMonto";
            SsMonto.Size = new Size(120, 26);
            SsMonto.TabIndex = 181;
            SsMonto.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label25.Location = new Point(603, 0);
            label25.Margin = new Padding(4, 0, 4, 0);
            label25.Name = "label25";
            label25.Size = new Size(54, 18);
            label25.TabIndex = 180;
            label25.Text = "Monto:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(0, 0);
            label1.Name = "label1";
            label1.Size = new Size(88, 18);
            label1.TabIndex = 179;
            label1.Text = "Documento:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(411, 0);
            label6.Name = "label6";
            label6.Size = new Size(52, 18);
            label6.TabIndex = 177;
            label6.Text = "Fecha:";
            // 
            // NuDocumento
            // 
            NuDocumento.Location = new Point(285, 0);
            NuDocumento.Name = "NuDocumento";
            NuDocumento.Size = new Size(120, 26);
            NuDocumento.TabIndex = 173;
            // 
            // FeDocumento
            // 
            FeDocumento.Location = new Point(476, 0);
            FeDocumento.Name = "FeDocumento";
            FeDocumento.Size = new Size(120, 26);
            FeDocumento.TabIndex = 174;
            // 
            // TxDescripcion
            // 
            TxDescripcion.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            TxDescripcion.Location = new Point(103, 34);
            TxDescripcion.Margin = new Padding(4);
            TxDescripcion.MaxLength = 400;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(400, 52);
            TxDescripcion.TabIndex = 175;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(2, 34);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(85, 18);
            label3.TabIndex = 176;
            label3.Text = "Descripción:";
            // 
            // GrdDocPago
            // 
            GrdDocPago.Location = new Point(3, 90);
            GrdDocPago.Margin = new Padding(0);
            GrdDocPago.Name = "GrdDocPago";
            GrdDocPago.SettingMaster = null;
            GrdDocPago.Size = new Size(802, 149);
            GrdDocPago.TabIndex = 183;
            // 
            // FrmVentaEstReg
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(937, 294);
            Controls.Add(PnNC);
            Controls.Add(groupBox4);
            Controls.Add(LblCoEstReg);
            Controls.Add(CoEstReg);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmVentaEstReg";
            Text = "Anular Boleta";
            Load += FrmVentaEstReg_Load;
            groupBox4.ResumeLayout(false);
            PnNC.ResumeLayout(false);
            PnNC.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox4;
        private Button BtnVentaGraba;
        private Button BtnVentaSale;
        private Label LblCoEstReg;
        private ComboBox CoEstReg;
        private Panel PnNC;
        private Label SsMonto;
        private Label label25;
        private Label label1;
        private Label label6;
        private TextBox NuDocumento;
        private DateTimePicker FeDocumento;
        private TextBox TxDescripcion;
        private Label label3;
        private Label NoTipoDocumentoTributario;
        private Mozo.Control.MzGridMasterDetail GrdDocPago;
    }
}
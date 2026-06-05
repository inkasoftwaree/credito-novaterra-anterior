namespace Logistica.Credito.Venta
{
    partial class FrmVentaGetById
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
            GrdDocPago = new Mozo.Control.MzGridMasterDetail();
            BtnVentaRepetido = new Button();
            groupBox4 = new GroupBox();
            BtnVentaGraba = new Button();
            BtnVentaSale = new Button();
            SsMonto = new Label();
            label25 = new Label();
            label1 = new Label();
            CoTipoDocumentoTributario = new ComboBox();
            label6 = new Label();
            NuDocumento = new TextBox();
            FeDocumento = new DateTimePicker();
            TxDescripcion = new TextBox();
            label3 = new Label();
            label2 = new Label();
            CoCorrelativo = new ComboBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // GrdDocPago
            // 
            GrdDocPago.Location = new Point(2, 134);
            GrdDocPago.Margin = new Padding(0);
            GrdDocPago.Name = "GrdDocPago";
            GrdDocPago.SettingMaster = null;
            GrdDocPago.Size = new Size(822, 244);
            GrdDocPago.TabIndex = 180;
            // 
            // BtnVentaRepetido
            // 
            BtnVentaRepetido.Image = Properties.Resources.QuestionSmall;
            BtnVentaRepetido.Location = new Point(263, 0);
            BtnVentaRepetido.Margin = new Padding(4);
            BtnVentaRepetido.Name = "BtnVentaRepetido";
            BtnVentaRepetido.Size = new Size(26, 26);
            BtnVentaRepetido.TabIndex = 179;
            BtnVentaRepetido.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnVentaGraba);
            groupBox4.Controls.Add(BtnVentaSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(829, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 387);
            groupBox4.TabIndex = 178;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnVentaGraba
            // 
            BtnVentaGraba.ImageAlign = ContentAlignment.MiddleLeft;
            BtnVentaGraba.Location = new Point(10, 24);
            BtnVentaGraba.Margin = new Padding(5);
            BtnVentaGraba.Name = "BtnVentaGraba";
            BtnVentaGraba.Size = new Size(100, 30);
            BtnVentaGraba.TabIndex = 100;
            BtnVentaGraba.Text = "Grabar";
            BtnVentaGraba.UseVisualStyleBackColor = true;
            // 
            // BtnVentaSale
            // 
            BtnVentaSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnVentaSale.Location = new Point(10, 347);
            BtnVentaSale.Margin = new Padding(5);
            BtnVentaSale.Name = "BtnVentaSale";
            BtnVentaSale.Size = new Size(100, 30);
            BtnVentaSale.TabIndex = 13;
            BtnVentaSale.Text = "Salir";
            BtnVentaSale.UseVisualStyleBackColor = true;
            // 
            // SsMonto
            // 
            SsMonto.BorderStyle = BorderStyle.Fixed3D;
            SsMonto.Font = new Font("Verdana", 11.25F, FontStyle.Bold, GraphicsUnit.Point);
            SsMonto.ForeColor = Color.Black;
            SsMonto.Location = new Point(489, 27);
            SsMonto.Margin = new Padding(4, 0, 4, 0);
            SsMonto.Name = "SsMonto";
            SsMonto.Size = new Size(120, 26);
            SsMonto.TabIndex = 177;
            SsMonto.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label25
            // 
            label25.AutoSize = true;
            label25.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label25.Location = new Point(487, 6);
            label25.Margin = new Padding(4, 0, 4, 0);
            label25.Name = "label25";
            label25.Size = new Size(54, 18);
            label25.TabIndex = 176;
            label25.Text = "Monto:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(158, 5);
            label1.Name = "label1";
            label1.Size = new Size(88, 18);
            label1.TabIndex = 175;
            label1.Text = "Documento:";
            // 
            // CoTipoDocumentoTributario
            // 
            CoTipoDocumentoTributario.DropDownStyle = ComboBoxStyle.DropDownList;
            CoTipoDocumentoTributario.FormattingEnabled = true;
            CoTipoDocumentoTributario.Location = new Point(3, 26);
            CoTipoDocumentoTributario.Name = "CoTipoDocumentoTributario";
            CoTipoDocumentoTributario.Size = new Size(150, 26);
            CoTipoDocumentoTributario.TabIndex = 169;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(362, 6);
            label6.Name = "label6";
            label6.Size = new Size(52, 18);
            label6.TabIndex = 174;
            label6.Text = "Fecha:";
            // 
            // NuDocumento
            // 
            NuDocumento.Location = new Point(259, 26);
            NuDocumento.MaxLength = 100;
            NuDocumento.Name = "NuDocumento";
            NuDocumento.Size = new Size(100, 26);
            NuDocumento.TabIndex = 170;
            // 
            // FeDocumento
            // 
            FeDocumento.Location = new Point(362, 27);
            FeDocumento.Name = "FeDocumento";
            FeDocumento.Size = new Size(120, 26);
            FeDocumento.TabIndex = 171;
            // 
            // TxDescripcion
            // 
            TxDescripcion.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            TxDescripcion.Location = new Point(3, 78);
            TxDescripcion.Margin = new Padding(4);
            TxDescripcion.MaxLength = 400;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(400, 52);
            TxDescripcion.TabIndex = 172;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(2, 56);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(93, 18);
            label3.TabIndex = 173;
            label3.Text = "Observación:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(3, 5);
            label2.Name = "label2";
            label2.Size = new Size(41, 18);
            label2.TabIndex = 182;
            label2.Text = "Tipo:";
            // 
            // CoCorrelativo
            // 
            CoCorrelativo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoCorrelativo.FormattingEnabled = true;
            CoCorrelativo.Location = new Point(158, 26);
            CoCorrelativo.Name = "CoCorrelativo";
            CoCorrelativo.Size = new Size(100, 26);
            CoCorrelativo.TabIndex = 181;
            // 
            // FrmVentaGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(944, 387);
            Controls.Add(label2);
            Controls.Add(CoCorrelativo);
            Controls.Add(GrdDocPago);
            Controls.Add(BtnVentaRepetido);
            Controls.Add(groupBox4);
            Controls.Add(SsMonto);
            Controls.Add(label25);
            Controls.Add(label1);
            Controls.Add(CoTipoDocumentoTributario);
            Controls.Add(label6);
            Controls.Add(NuDocumento);
            Controls.Add(FeDocumento);
            Controls.Add(TxDescripcion);
            Controls.Add(label3);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmVentaGetById";
            Text = "Venta";          
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Mozo.Control.MzGridMasterDetail GrdDocPago;
        private Button BtnVentaRepetido;
        private GroupBox groupBox4;
        private Button BtnVentaGraba;
        private Button BtnVentaSale;
        private Label SsMonto;
        private Label label25;
        private Label label1;
        private ComboBox CoTipoDocumentoTributario;
        private Label label6;
        private TextBox NuDocumento;
        private DateTimePicker FeDocumento;
        private TextBox TxDescripcion;
        private Label label3;
        private Label label2;
        private ComboBox CoCorrelativo;
    }
}
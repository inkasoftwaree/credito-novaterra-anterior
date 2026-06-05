namespace Logistica.Credito.DocPago
{
    partial class FrmDocPagoGetById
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
            BtnDocPagoGraba = new Button();
            BtnDocPagoSale = new Button();
            BtnDocPagoRepetido = new Button();
            NuOperacion2 = new TextBox();
            label11 = new Label();
            label4 = new Label();
            CoBanco = new ComboBox();
            TxDescripcionDocPago = new TextBox();
            NuOperacion = new TextBox();
            label8 = new Label();
            label5 = new Label();
            label9 = new Label();
            FeOperacion = new DateTimePicker();
            CoMedioPago = new ComboBox();
            label2 = new Label();
            label7 = new Label();
            SsMonto = new TextBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnDocPagoGraba);
            groupBox4.Controls.Add(BtnDocPagoSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(840, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 168);
            groupBox4.TabIndex = 165;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnDocPagoGraba
            // 
            BtnDocPagoGraba.ImageAlign = ContentAlignment.MiddleLeft;
            BtnDocPagoGraba.Location = new Point(10, 24);
            BtnDocPagoGraba.Margin = new Padding(5);
            BtnDocPagoGraba.Name = "BtnDocPagoGraba";
            BtnDocPagoGraba.Size = new Size(100, 30);
            BtnDocPagoGraba.TabIndex = 100;
            BtnDocPagoGraba.Text = "Grabar";
            BtnDocPagoGraba.UseVisualStyleBackColor = true;
            // 
            // BtnDocPagoSale
            // 
            BtnDocPagoSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnDocPagoSale.Location = new Point(10, 128);
            BtnDocPagoSale.Margin = new Padding(5);
            BtnDocPagoSale.Name = "BtnDocPagoSale";
            BtnDocPagoSale.Size = new Size(100, 30);
            BtnDocPagoSale.TabIndex = 13;
            BtnDocPagoSale.Text = "Salir";
            BtnDocPagoSale.UseVisualStyleBackColor = true;
            // 
            // BtnDocPagoRepetido
            // 
            BtnDocPagoRepetido.Image = Properties.Resources.QuestionSmall;
            BtnDocPagoRepetido.Location = new Point(511, 6);
            BtnDocPagoRepetido.Margin = new Padding(4);
            BtnDocPagoRepetido.Name = "BtnDocPagoRepetido";
            BtnDocPagoRepetido.Size = new Size(26, 26);
            BtnDocPagoRepetido.TabIndex = 180;
            BtnDocPagoRepetido.UseVisualStyleBackColor = true;
            // 
            // NuOperacion2
            // 
            NuOperacion2.Location = new Point(595, 30);
            NuOperacion2.MaxLength = 100;
            NuOperacion2.Name = "NuOperacion2";
            NuOperacion2.Size = new Size(120, 26);
            NuOperacion2.TabIndex = 170;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(595, 9);
            label11.Name = "label11";
            label11.Size = new Size(122, 18);
            label11.TabIndex = 179;
            label11.Text = "POS-Autorización:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(256, 9);
            label4.Name = "label4";
            label4.Size = new Size(53, 18);
            label4.TabIndex = 173;
            label4.Text = "Banco:";
            // 
            // CoBanco
            // 
            CoBanco.DropDownStyle = ComboBoxStyle.DropDownList;
            CoBanco.FormattingEnabled = true;
            CoBanco.Location = new Point(256, 30);
            CoBanco.Name = "CoBanco";
            CoBanco.Size = new Size(180, 26);
            CoBanco.TabIndex = 168;
            // 
            // TxDescripcionDocPago
            // 
            TxDescripcionDocPago.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            TxDescripcionDocPago.Location = new Point(6, 89);
            TxDescripcionDocPago.Margin = new Padding(4);
            TxDescripcionDocPago.MaxLength = 400;
            TxDescripcionDocPago.Multiline = true;
            TxDescripcionDocPago.Name = "TxDescripcionDocPago";
            TxDescripcionDocPago.Size = new Size(400, 52);
            TxDescripcionDocPago.TabIndex = 172;
            // 
            // NuOperacion
            // 
            NuOperacion.Location = new Point(442, 30);
            NuOperacion.MaxLength = 100;
            NuOperacion.Name = "NuOperacion";
            NuOperacion.Size = new Size(150, 26);
            NuOperacion.TabIndex = 169;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(6, 67);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(93, 18);
            label8.TabIndex = 178;
            label8.Text = "Observación:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(442, 9);
            label5.Name = "label5";
            label5.Size = new Size(65, 18);
            label5.TabIndex = 174;
            label5.Text = "Número:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(4, 9);
            label9.Name = "label9";
            label9.Size = new Size(88, 18);
            label9.TabIndex = 177;
            label9.Text = "Medio Pago:";
            // 
            // FeOperacion
            // 
            FeOperacion.Location = new Point(130, 31);
            FeOperacion.Name = "FeOperacion";
            FeOperacion.Size = new Size(120, 26);
            FeOperacion.TabIndex = 167;
            // 
            // CoMedioPago
            // 
            CoMedioPago.DropDownStyle = ComboBoxStyle.DropDownList;
            CoMedioPago.FormattingEnabled = true;
            CoMedioPago.Location = new Point(4, 31);
            CoMedioPago.Name = "CoMedioPago";
            CoMedioPago.Size = new Size(120, 26);
            CoMedioPago.TabIndex = 166;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(130, 9);
            label2.Name = "label2";
            label2.Size = new Size(52, 18);
            label2.TabIndex = 175;
            label2.Text = "Fecha:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(724, 9);
            label7.Name = "label7";
            label7.Size = new Size(54, 18);
            label7.TabIndex = 176;
            label7.Text = "Monto:";
            // 
            // SsMonto
            // 
            SsMonto.Location = new Point(724, 30);
            SsMonto.MaxLength = 22;
            SsMonto.Name = "SsMonto";
            SsMonto.Size = new Size(110, 26);
            SsMonto.TabIndex = 171;
            SsMonto.TextAlign = HorizontalAlignment.Right;
            // 
            // FrmDocPagoGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(955, 168);
            Controls.Add(BtnDocPagoRepetido);
            Controls.Add(NuOperacion2);
            Controls.Add(label11);
            Controls.Add(label4);
            Controls.Add(CoBanco);
            Controls.Add(TxDescripcionDocPago);
            Controls.Add(NuOperacion);
            Controls.Add(label8);
            Controls.Add(label5);
            Controls.Add(label9);
            Controls.Add(FeOperacion);
            Controls.Add(CoMedioPago);
            Controls.Add(label2);
            Controls.Add(label7);
            Controls.Add(SsMonto);
            Controls.Add(groupBox4);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmDocPagoGetById";
            Text = "Comprobante";
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox comboBox1;
        private GroupBox groupBox4;
        private Button BtnDocPagoGraba;
        private Button BtnDocPagoSale;
        private Button BtnDocPagoRepetido;
        private TextBox NuOperacion2;
        private Label label11;
        private Label label4;
        private ComboBox CoBanco;
        private TextBox TxDescripcionDocPago;
        private TextBox NuOperacion;
        private Label label8;
        private Label label5;
        private Label label9;
        private DateTimePicker FeOperacion;
        private ComboBox CoMedioPago;
        private Label label2;
        private Label label7;
        private TextBox SsMonto;
    }
}
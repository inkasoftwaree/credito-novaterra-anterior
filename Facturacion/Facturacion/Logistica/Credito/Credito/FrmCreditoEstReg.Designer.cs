namespace Logistica.Credito.Credito
{
    partial class FrmCreditoEstReg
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
            LblCoMotivoAnulacion = new Label();
            CoMotivoAnulacion = new ComboBox();
            LblCoEstReg = new Label();
            CoEstReg = new ComboBox();
            groupBox4 = new GroupBox();
            BtnCreditoGraba = new Button();
            BtnSale = new Button();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // LblCoMotivoAnulacion
            // 
            LblCoMotivoAnulacion.AutoSize = true;
            LblCoMotivoAnulacion.Location = new Point(195, 9);
            LblCoMotivoAnulacion.Margin = new Padding(4, 0, 4, 0);
            LblCoMotivoAnulacion.Name = "LblCoMotivoAnulacion";
            LblCoMotivoAnulacion.Size = new Size(140, 18);
            LblCoMotivoAnulacion.TabIndex = 84;
            LblCoMotivoAnulacion.Text = "Motivo anulación:";
            // 
            // CoMotivoAnulacion
            // 
            CoMotivoAnulacion.DropDownStyle = ComboBoxStyle.DropDownList;
            CoMotivoAnulacion.FormattingEnabled = true;
            CoMotivoAnulacion.Location = new Point(343, 9);
            CoMotivoAnulacion.Margin = new Padding(4);
            CoMotivoAnulacion.Name = "CoMotivoAnulacion";
            CoMotivoAnulacion.Size = new Size(233, 26);
            CoMotivoAnulacion.TabIndex = 83;
            // 
            // LblCoEstReg
            // 
            LblCoEstReg.AutoSize = true;
            LblCoEstReg.Location = new Point(13, 9);
            LblCoEstReg.Margin = new Padding(4, 0, 4, 0);
            LblCoEstReg.Name = "LblCoEstReg";
            LblCoEstReg.Size = new Size(66, 18);
            LblCoEstReg.TabIndex = 82;
            LblCoEstReg.Text = "Estado:";
            // 
            // CoEstReg
            // 
            CoEstReg.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstReg.FormattingEnabled = true;
            CoEstReg.Location = new Point(87, 9);
            CoEstReg.Margin = new Padding(4);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(100, 26);
            CoEstReg.TabIndex = 81;
            CoEstReg.SelectedIndexChanged += CoEstReg_SelectedIndexChanged;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnCreditoGraba);
            groupBox4.Controls.Add(BtnSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(597, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 113);
            groupBox4.TabIndex = 101;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnCreditoGraba
            // 
            BtnCreditoGraba.ImageAlign = ContentAlignment.MiddleLeft;
            BtnCreditoGraba.Location = new Point(8, 24);
            BtnCreditoGraba.Margin = new Padding(0);
            BtnCreditoGraba.Name = "BtnCreditoGraba";
            BtnCreditoGraba.Size = new Size(100, 30);
            BtnCreditoGraba.TabIndex = 12;
            BtnCreditoGraba.Text = "Grabar";
            BtnCreditoGraba.UseVisualStyleBackColor = true;
            BtnCreditoGraba.Click += BtnDocPagoGraba_Click;
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.ImageAlign = ContentAlignment.MiddleLeft;
            BtnSale.Location = new Point(8, 73);
            BtnSale.Margin = new Padding(0);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 13;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // FrmCreditoEstReg
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(712, 113);
            Controls.Add(groupBox4);
            Controls.Add(LblCoMotivoAnulacion);
            Controls.Add(CoMotivoAnulacion);
            Controls.Add(LblCoEstReg);
            Controls.Add(CoEstReg);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmCreditoEstReg";
            Text = "Estado Crédito";
            Load += FrmVentaEstReg_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblCoMotivoAnulacion;
        private ComboBox CoMotivoAnulacion;
        private Label LblCoEstReg;
        private ComboBox CoEstReg;
        private GroupBox groupBox4;
        private Button BtnCreditoGraba;
        private Button BtnSale;
    }
}
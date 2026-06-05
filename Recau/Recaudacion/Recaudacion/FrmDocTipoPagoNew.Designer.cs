namespace Recaudacion
{
    partial class FrmDocTipoPagoNew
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
            this.label9 = new System.Windows.Forms.Label();
            this.TxtNuTipoPago = new System.Windows.Forms.TextBox();
            this.CboTipoPago = new System.Windows.Forms.ComboBox();
            this.BtnGraba = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Location = new System.Drawing.Point(12, 9);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(63, 15);
            this.label9.TabIndex = 57;
            this.label9.Text = "Tipo Pago:";
            // 
            // TxtNuTipoPago
            // 
            this.TxtNuTipoPago.Location = new System.Drawing.Point(204, 6);
            this.TxtNuTipoPago.Name = "TxtNuTipoPago";
            this.TxtNuTipoPago.Size = new System.Drawing.Size(28, 23);
            this.TxtNuTipoPago.TabIndex = 56;
            this.TxtNuTipoPago.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.TxtNuTipoPago_KeyPress);
            // 
            // CboTipoPago
            // 
            this.CboTipoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CboTipoPago.FormattingEnabled = true;
            this.CboTipoPago.Location = new System.Drawing.Point(95, 6);
            this.CboTipoPago.Name = "CboTipoPago";
            this.CboTipoPago.Size = new System.Drawing.Size(103, 23);
            this.CboTipoPago.TabIndex = 55;
            // 
            // BtnGraba
            // 
            this.BtnGraba.Location = new System.Drawing.Point(95, 40);
            this.BtnGraba.Name = "BtnGraba";
            this.BtnGraba.Size = new System.Drawing.Size(58, 23);
            this.BtnGraba.TabIndex = 58;
            this.BtnGraba.Text = "Grabar";
            this.BtnGraba.UseVisualStyleBackColor = true;
            this.BtnGraba.Click += new System.EventHandler(this.BtnDocTipoPagoNew_Click);
            // 
            // FrmDocTipoPagoNew
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(248, 75);
            this.Controls.Add(this.BtnGraba);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.TxtNuTipoPago);
            this.Controls.Add(this.CboTipoPago);
            this.Name = "FrmDocTipoPagoNew";
            this.Text = "Tipo Pago";
            this.Load += new System.EventHandler(this.FrmDocTipoPagoNew_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private Label label9;
        private TextBox TxtNuTipoPago;
        private ComboBox CboTipoPago;
        private Button BtnGraba;
    }
}
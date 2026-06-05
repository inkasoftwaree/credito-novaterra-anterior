namespace Logistica.Credito.DocPago
{
    partial class FrmDocPagoAdd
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
            CoDocPago = new ComboBox();
            BtnDocPagoSelecciona = new Button();
            SuspendLayout();
            // 
            // CoDocPago
            // 
            CoDocPago.DropDownStyle = ComboBoxStyle.DropDownList;
            CoDocPago.Font = new Font("Courier New", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoDocPago.FormattingEnabled = true;
            CoDocPago.Location = new Point(0, 0);
            CoDocPago.Margin = new Padding(4);
            CoDocPago.Name = "CoDocPago";
            CoDocPago.Size = new Size(380, 25);
            CoDocPago.TabIndex = 0;
            CoDocPago.SelectedIndexChanged += CoDocPago_SelectedIndexChanged;
       
            // 
            // BtnDocPagoSelecciona
            // 
            BtnDocPagoSelecciona.Location = new Point(385, 0);
            BtnDocPagoSelecciona.Margin = new Padding(4);
            BtnDocPagoSelecciona.Name = "BtnDocPagoSelecciona";
            BtnDocPagoSelecciona.Size = new Size(100, 30);
            BtnDocPagoSelecciona.TabIndex = 12;
            BtnDocPagoSelecciona.Text = "Seleccionar";
            BtnDocPagoSelecciona.UseVisualStyleBackColor = true;
            BtnDocPagoSelecciona.Click += BtnDocPagoGraba_Click;
            // 
            // FrmDocPagoAdd
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(491, 34);
            Controls.Add(BtnDocPagoSelecciona);
            Controls.Add(CoDocPago);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "FrmDocPagoAdd";
            Text = "Agregar Comprobante Existente";
            Load += FrmDocPagoAdd_Load;
            ResumeLayout(false);
        }

        #endregion

        private ComboBox CoDocPago;
        private Button BtnDocPagoSelecciona;
    }
}
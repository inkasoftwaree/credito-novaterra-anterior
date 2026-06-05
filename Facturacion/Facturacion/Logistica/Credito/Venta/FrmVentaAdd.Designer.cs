namespace Logistica.Credito.Venta
{
    partial class FrmVentaAdd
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
            SsMontoDisponible = new Label();
            label1 = new Label();
            label4 = new Label();
            CoVenta = new ComboBox();
            SsMontoAsignar = new TextBox();
            BtnVentaSelecciona = new Button();
            SuspendLayout();
            // 
            // SsMontoDisponible
            // 
            SsMontoDisponible.BorderStyle = BorderStyle.Fixed3D;
            SsMontoDisponible.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsMontoDisponible.ForeColor = Color.Black;
            SsMontoDisponible.Location = new Point(460, 0);
            SsMontoDisponible.Margin = new Padding(4, 0, 4, 0);
            SsMontoDisponible.Name = "SsMontoDisponible";
            SsMontoDisponible.Size = new Size(100, 26);
            SsMontoDisponible.TabIndex = 140;
            SsMontoDisponible.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(565, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 14);
            label1.TabIndex = 136;
            label1.Text = "Asignar:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(395, 0);
            label4.Name = "label4";
            label4.Size = new Size(65, 14);
            label4.TabIndex = 139;
            label4.Text = "Disponible:";
            // 
            // CoVenta
            // 
            CoVenta.DropDownStyle = ComboBoxStyle.DropDownList;
            CoVenta.Font = new Font("Courier New", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoVenta.FormattingEnabled = true;
            CoVenta.Location = new Point(0, 0);
            CoVenta.Margin = new Padding(4);
            CoVenta.Name = "CoVenta";
            CoVenta.Size = new Size(390, 25);
            CoVenta.TabIndex = 132;
            CoVenta.SelectedIndexChanged += CoVenta_SelectedIndexChanged;
            // 
            // SsMontoAsignar
            // 
            SsMontoAsignar.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsMontoAsignar.Location = new Point(615, 0);
            SsMontoAsignar.Margin = new Padding(4);
            SsMontoAsignar.Name = "SsMontoAsignar";
            SsMontoAsignar.ReadOnly = true;
            SsMontoAsignar.Size = new Size(100, 26);
            SsMontoAsignar.TabIndex = 137;
            SsMontoAsignar.TextAlign = HorizontalAlignment.Right;
            SsMontoAsignar.DoubleClick += SsMontoAsignar_DoubleClick;
            // 
            // BtnVentaSelecciona
            // 
            BtnVentaSelecciona.Location = new Point(720, 0);
            BtnVentaSelecciona.Margin = new Padding(0);
            BtnVentaSelecciona.Name = "BtnVentaSelecciona";
            BtnVentaSelecciona.Size = new Size(100, 30);
            BtnVentaSelecciona.TabIndex = 141;
            BtnVentaSelecciona.Text = "Seleccionar";
            BtnVentaSelecciona.UseVisualStyleBackColor = true;
            BtnVentaSelecciona.Click += BtnVentaSelecciona_Click;
            // 
            // FrmVentaAdd
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(825, 33);
            Controls.Add(BtnVentaSelecciona);
            Controls.Add(label1);
            Controls.Add(SsMontoDisponible);
            Controls.Add(SsMontoAsignar);
            Controls.Add(label4);
            Controls.Add(CoVenta);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "FrmVentaAdd";
            Text = "Venta";
            Load += FrmVentaAdd_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private Label label3;
        private Label ds;
        private ComboBox CoVenta;

        private Label label12;
        private Label label13;
        private Label label1;
        private TextBox SsMontoAsignar;
        private Label SsMontoDisponible;
        private Label label4;

        private Button BtnVentaSelecciona;
        private Label label2;
    }
}
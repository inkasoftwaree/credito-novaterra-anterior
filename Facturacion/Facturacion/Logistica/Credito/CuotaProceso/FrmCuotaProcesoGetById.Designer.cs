namespace Logistica.Credito.CuotaProceso
{
    partial class FrmCuotaProcesoGetById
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
            BtnCuotaProcesoGraba = new Button();
            BtnCuotaProcesoSale = new Button();
            PqInteresMensual = new Label();
            SsMontoCuota = new Label();
            label10 = new Label();
            label9 = new Label();
            QtPeriodo = new TextBox();
            label8 = new Label();
            PqInteresAnual = new TextBox();
            FePrimeraCuota = new DateTimePicker();
            LblPqInteresAnual = new Label();
            LblPqInteresMensual = new Label();
            SsFinanciamiento = new Label();
            label2 = new Label();
            label3 = new Label();
            PqITF = new TextBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnCuotaProcesoGraba);
            groupBox4.Controls.Add(BtnCuotaProcesoSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Location = new Point(573, 0);
            groupBox4.Margin = new Padding(4);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(4);
            groupBox4.Size = new Size(115, 131);
            groupBox4.TabIndex = 30;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnCuotaProcesoGraba
            // 
            BtnCuotaProcesoGraba.Location = new Point(8, 24);
            BtnCuotaProcesoGraba.Margin = new Padding(4);
            BtnCuotaProcesoGraba.Name = "BtnCuotaProcesoGraba";
            BtnCuotaProcesoGraba.Size = new Size(100, 30);
            BtnCuotaProcesoGraba.TabIndex = 7;
            BtnCuotaProcesoGraba.Text = "Grabar";
            BtnCuotaProcesoGraba.UseVisualStyleBackColor = true;
            BtnCuotaProcesoGraba.Click += BtnCuotaProcesoGraba_Click;
            // 
            // BtnCuotaProcesoSale
            // 
            BtnCuotaProcesoSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnCuotaProcesoSale.Location = new Point(8, 88);
            BtnCuotaProcesoSale.Margin = new Padding(4);
            BtnCuotaProcesoSale.Name = "BtnCuotaProcesoSale";
            BtnCuotaProcesoSale.Size = new Size(100, 30);
            BtnCuotaProcesoSale.TabIndex = 6;
            BtnCuotaProcesoSale.Text = "Salir";
            BtnCuotaProcesoSale.UseVisualStyleBackColor = true;
            BtnCuotaProcesoSale.Click += BtnCuotaProcesoSale_Click;
            // 
            // PqInteresMensual
            // 
            PqInteresMensual.BorderStyle = BorderStyle.Fixed3D;
            PqInteresMensual.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            PqInteresMensual.ForeColor = Color.Black;
            PqInteresMensual.Location = new Point(150, 92);
            PqInteresMensual.Margin = new Padding(4, 0, 4, 0);
            PqInteresMensual.Name = "PqInteresMensual";
            PqInteresMensual.Size = new Size(130, 26);
            PqInteresMensual.TabIndex = 99;
            PqInteresMensual.TextAlign = ContentAlignment.MiddleRight;
            // 
            // SsMontoCuota
            // 
            SsMontoCuota.BorderStyle = BorderStyle.Fixed3D;
            SsMontoCuota.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsMontoCuota.ForeColor = Color.Black;
            SsMontoCuota.Location = new Point(426, 91);
            SsMontoCuota.Margin = new Padding(4, 0, 4, 0);
            SsMontoCuota.Name = "SsMontoCuota";
            SsMontoCuota.Size = new Size(130, 26);
            SsMontoCuota.TabIndex = 100;
            SsMontoCuota.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(426, 68);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(97, 18);
            label10.TabIndex = 97;
            label10.Text = "Monto Cuota:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(150, 10);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(67, 18);
            label9.TabIndex = 95;
            label9.Text = "Periodos:";
            // 
            // QtPeriodo
            // 
            QtPeriodo.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            QtPeriodo.Location = new Point(150, 32);
            QtPeriodo.Margin = new Padding(4);
            QtPeriodo.Name = "QtPeriodo";
            QtPeriodo.Size = new Size(130, 26);
            QtPeriodo.TabIndex = 91;
            QtPeriodo.TextAlign = HorizontalAlignment.Right;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(288, 9);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(105, 18);
            label8.TabIndex = 94;
            label8.Text = "Primera Cuota:";
            // 
            // PqInteresAnual
            // 
            PqInteresAnual.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            PqInteresAnual.Location = new Point(10, 92);
            PqInteresAnual.Margin = new Padding(4);
            PqInteresAnual.Name = "PqInteresAnual";
            PqInteresAnual.Size = new Size(130, 26);
            PqInteresAnual.TabIndex = 93;
            PqInteresAnual.TextAlign = HorizontalAlignment.Right;
            // 
            // FePrimeraCuota
            // 
            FePrimeraCuota.CalendarFont = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FePrimeraCuota.Checked = false;
            FePrimeraCuota.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FePrimeraCuota.Format = DateTimePickerFormat.Short;
            FePrimeraCuota.Location = new Point(288, 32);
            FePrimeraCuota.Margin = new Padding(4);
            FePrimeraCuota.Name = "FePrimeraCuota";
            FePrimeraCuota.ShowCheckBox = true;
            FePrimeraCuota.Size = new Size(140, 26);
            FePrimeraCuota.TabIndex = 92;
            // 
            // LblPqInteresAnual
            // 
            LblPqInteresAnual.AutoSize = true;
            LblPqInteresAnual.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblPqInteresAnual.Location = new Point(10, 70);
            LblPqInteresAnual.Margin = new Padding(4, 0, 4, 0);
            LblPqInteresAnual.Name = "LblPqInteresAnual";
            LblPqInteresAnual.Size = new Size(72, 18);
            LblPqInteresAnual.TabIndex = 96;
            LblPqInteresAnual.Text = "TEA (%):";
            // 
            // LblPqInteresMensual
            // 
            LblPqInteresMensual.AutoSize = true;
            LblPqInteresMensual.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblPqInteresMensual.Location = new Point(150, 70);
            LblPqInteresMensual.Margin = new Padding(4, 0, 4, 0);
            LblPqInteresMensual.Name = "LblPqInteresMensual";
            LblPqInteresMensual.Size = new Size(75, 18);
            LblPqInteresMensual.TabIndex = 98;
            LblPqInteresMensual.Text = "TEM (%):";
            // 
            // SsFinanciamiento
            // 
            SsFinanciamiento.BorderStyle = BorderStyle.Fixed3D;
            SsFinanciamiento.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsFinanciamiento.ForeColor = Color.Black;
            SsFinanciamiento.Location = new Point(10, 32);
            SsFinanciamiento.Margin = new Padding(4, 0, 4, 0);
            SsFinanciamiento.Name = "SsFinanciamiento";
            SsFinanciamiento.Size = new Size(130, 26);
            SsFinanciamiento.TabIndex = 102;
            SsFinanciamiento.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(10, 10);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(108, 18);
            label2.TabIndex = 101;
            label2.Text = "Financiamiento:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(288, 69);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(69, 18);
            label3.TabIndex = 103;
            label3.Text = "ITF (%):";
            // 
            // PqITF
            // 
            PqITF.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            PqITF.Location = new Point(288, 93);
            PqITF.Margin = new Padding(4);
            PqITF.Name = "PqITF";
            PqITF.Size = new Size(130, 26);
            PqITF.TabIndex = 105;
            PqITF.TextAlign = HorizontalAlignment.Right;
            // 
            // FrmCuotaProcesoGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 131);
            Controls.Add(PqITF);
            Controls.Add(label3);
            Controls.Add(SsFinanciamiento);
            Controls.Add(label2);
            Controls.Add(PqInteresMensual);
            Controls.Add(SsMontoCuota);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(QtPeriodo);
            Controls.Add(label8);
            Controls.Add(PqInteresAnual);
            Controls.Add(FePrimeraCuota);
            Controls.Add(LblPqInteresAnual);
            Controls.Add(LblPqInteresMensual);
            Controls.Add(groupBox4);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmCuotaProcesoGetById";
            Text = "Cronograma";
            Load += FrmCuotaProcesoGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private GroupBox groupBox4;
        private Button BtnCuotaProcesoGraba;
        private Button BtnCuotaProcesoSale;
        private System.CodeDom.CodeTypeReference ctrCuotaProceso2;
        private Label PqInteresMensual;
        private Label SsMontoCuota;
        private Label label10;
        private Label label9;
        private TextBox QtPeriodo;
        private Label label8;
        private TextBox PqInteresAnual;
        private DateTimePicker FePrimeraCuota;
        private Label LblPqInteresAnual;
        private Label LblPqInteresMensual;
        private Label SsFinanciamiento;
        private Label label2;
        private Label label3;
        private TextBox PqITF;
    }
}
namespace Logistica.Credito.CuotaProceso.Control
{
    partial class CtrCuotaProceso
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            GrpCuota = new GroupBox();
            SsFinanciamiento = new Label();
            label2 = new Label();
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
            BtnCuotaProcesoNuevo = new Button();
            GrpCuota.SuspendLayout();
            SuspendLayout();
            // 
            // GrpCuota
            // 
            GrpCuota.Controls.Add(SsFinanciamiento);
            GrpCuota.Controls.Add(label2);
            GrpCuota.Controls.Add(PqInteresMensual);
            GrpCuota.Controls.Add(SsMontoCuota);
            GrpCuota.Controls.Add(label10);
            GrpCuota.Controls.Add(label9);
            GrpCuota.Controls.Add(QtPeriodo);
            GrpCuota.Controls.Add(label8);
            GrpCuota.Controls.Add(PqInteresAnual);
            GrpCuota.Controls.Add(FePrimeraCuota);
            GrpCuota.Controls.Add(LblPqInteresAnual);
            GrpCuota.Controls.Add(LblPqInteresMensual);
            GrpCuota.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            GrpCuota.Location = new Point(0, 0);
            GrpCuota.Margin = new Padding(4);
            GrpCuota.Name = "GrpCuota";
            GrpCuota.Padding = new Padding(4);
            GrpCuota.Size = new Size(490, 160);
            GrpCuota.TabIndex = 9;
            GrpCuota.TabStop = false;
            GrpCuota.Text = "Cuota";
            GrpCuota.Enter += GrpCuota_Enter;
            // 
            // SsFinanciamiento
            // 
            SsFinanciamiento.BorderStyle = BorderStyle.Fixed3D;
            SsFinanciamiento.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsFinanciamiento.ForeColor = Color.Black;
            SsFinanciamiento.Location = new Point(10, 43);
            SsFinanciamiento.Margin = new Padding(4, 0, 4, 0);
            SsFinanciamiento.Name = "SsFinanciamiento";
            SsFinanciamiento.Size = new Size(130, 26);
            SsFinanciamiento.TabIndex = 90;
            SsFinanciamiento.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(10, 20);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(103, 18);
            label2.TabIndex = 89;
            label2.Text = "Financiamiento";
            // 
            // PqInteresMensual
            // 
            PqInteresMensual.BorderStyle = BorderStyle.Fixed3D;
            PqInteresMensual.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            PqInteresMensual.ForeColor = Color.Black;
            PqInteresMensual.Location = new Point(150, 102);
            PqInteresMensual.Margin = new Padding(4, 0, 4, 0);
            PqInteresMensual.Name = "PqInteresMensual";
            PqInteresMensual.Size = new Size(130, 26);
            PqInteresMensual.TabIndex = 86;
            PqInteresMensual.TextAlign = ContentAlignment.MiddleRight;
            // 
            // SsMontoCuota
            // 
            SsMontoCuota.BorderStyle = BorderStyle.Fixed3D;
            SsMontoCuota.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            SsMontoCuota.ForeColor = Color.Black;
            SsMontoCuota.Location = new Point(290, 103);
            SsMontoCuota.Margin = new Padding(4, 0, 4, 0);
            SsMontoCuota.Name = "SsMontoCuota";
            SsMontoCuota.Size = new Size(130, 26);
            SsMontoCuota.TabIndex = 86;
            SsMontoCuota.TextAlign = ContentAlignment.MiddleRight;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(290, 80);
            label10.Margin = new Padding(4, 0, 4, 0);
            label10.Name = "label10";
            label10.Size = new Size(97, 18);
            label10.TabIndex = 77;
            label10.Text = "Monto Cuota:";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(150, 20);
            label9.Margin = new Padding(4, 0, 4, 0);
            label9.Name = "label9";
            label9.Size = new Size(67, 18);
            label9.TabIndex = 73;
            label9.Text = "Periodos:";
            // 
            // QtPeriodo
            // 
            QtPeriodo.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            QtPeriodo.Location = new Point(150, 42);
            QtPeriodo.Margin = new Padding(4);
            QtPeriodo.Name = "QtPeriodo";
            QtPeriodo.Size = new Size(130, 26);
            QtPeriodo.TabIndex = 0;
            QtPeriodo.TextAlign = HorizontalAlignment.Right;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(288, 19);
            label8.Margin = new Padding(4, 0, 4, 0);
            label8.Name = "label8";
            label8.Size = new Size(105, 18);
            label8.TabIndex = 71;
            label8.Text = "Primera Cuota:";
            // 
            // PqInteresAnual
            // 
            PqInteresAnual.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            PqInteresAnual.Location = new Point(10, 102);
            PqInteresAnual.Margin = new Padding(4);
            PqInteresAnual.Name = "PqInteresAnual";
            PqInteresAnual.PlaceholderText = "Interes Anual";
            PqInteresAnual.Size = new Size(130, 26);
            PqInteresAnual.TabIndex = 2;
            PqInteresAnual.TextAlign = HorizontalAlignment.Right;
            // 
            // FePrimeraCuota
            // 
            FePrimeraCuota.CalendarFont = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FePrimeraCuota.Checked = false;
            FePrimeraCuota.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FePrimeraCuota.Format = DateTimePickerFormat.Short;
            FePrimeraCuota.Location = new Point(288, 42);
            FePrimeraCuota.Margin = new Padding(4);
            FePrimeraCuota.Name = "FePrimeraCuota";
            FePrimeraCuota.ShowCheckBox = true;
            FePrimeraCuota.Size = new Size(130, 26);
            FePrimeraCuota.TabIndex = 1;
            // 
            // LblPqInteresAnual
            // 
            LblPqInteresAnual.AutoSize = true;
            LblPqInteresAnual.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblPqInteresAnual.Location = new Point(10, 80);
            LblPqInteresAnual.Margin = new Padding(4, 0, 4, 0);
            LblPqInteresAnual.Name = "LblPqInteresAnual";
            LblPqInteresAnual.Size = new Size(72, 18);
            LblPqInteresAnual.TabIndex = 75;
            LblPqInteresAnual.Text = "TEA (%):";
            // 
            // LblPqInteresMensual
            // 
            LblPqInteresMensual.AutoSize = true;
            LblPqInteresMensual.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            LblPqInteresMensual.Location = new Point(150, 80);
            LblPqInteresMensual.Margin = new Padding(4, 0, 4, 0);
            LblPqInteresMensual.Name = "LblPqInteresMensual";
            LblPqInteresMensual.Size = new Size(75, 18);
            LblPqInteresMensual.TabIndex = 83;
            LblPqInteresMensual.Text = "TEM (%):";
            // 
            // BtnCuotaProcesoNuevo
            // 
            BtnCuotaProcesoNuevo.Location = new Point(441, 52);
            BtnCuotaProcesoNuevo.Name = "BtnCuotaProcesoNuevo";
            BtnCuotaProcesoNuevo.Size = new Size(117, 46);
            BtnCuotaProcesoNuevo.TabIndex = 87;
            BtnCuotaProcesoNuevo.Text = "Nuevo Cronograma";
            BtnCuotaProcesoNuevo.UseVisualStyleBackColor = true;
            BtnCuotaProcesoNuevo.Visible = false;
            // 
            // CtrCuotaProceso
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(GrpCuota);
            Controls.Add(BtnCuotaProcesoNuevo);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "CtrCuotaProceso";
            Size = new Size(567, 170);
            Load += CtrCuotaProceso_Load;
            GrpCuota.ResumeLayout(false);
            GrpCuota.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox GrpCuota;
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
        private Button BtnCuotaProcesoNuevo;
        private Label SsFinanciamiento;
        private Label label2;
    }
}

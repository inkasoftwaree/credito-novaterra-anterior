namespace Logistica.Credito.Bono
{
    partial class FrmBonoGetById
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
            label1 = new Label();
            SsBono = new TextBox();
            label2 = new Label();
            CoTipoBono = new ComboBox();
            label5 = new Label();
            FeBono = new DateTimePicker();
            label6 = new Label();
            FlBonoActual = new CheckBox();
            groupBox4 = new GroupBox();
            BtnBonoGraba = new Button();
            BtnSale = new Button();
            CoEntidad = new Maestro.Persona.Control.PersonaBusca();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(12, 112);
            label1.Name = "label1";
            label1.Size = new Size(54, 18);
            label1.TabIndex = 0;
            label1.Text = "Monto:";
            // 
            // SsBono
            // 
            SsBono.Location = new Point(92, 112);
            SsBono.Name = "SsBono";
            SsBono.Size = new Size(120, 26);
            SsBono.TabIndex = 1;
            SsBono.TextAlign = HorizontalAlignment.Right;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(10, 46);
            label2.Name = "label2";
            label2.Size = new Size(41, 18);
            label2.TabIndex = 2;
            label2.Text = "Tipo:";
            // 
            // CoTipoBono
            // 
            CoTipoBono.DropDownStyle = ComboBoxStyle.DropDownList;
            CoTipoBono.FormattingEnabled = true;
            CoTipoBono.Location = new Point(92, 46);
            CoTipoBono.Name = "CoTipoBono";
            CoTipoBono.Size = new Size(296, 26);
            CoTipoBono.TabIndex = 5;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(10, 10);
            label5.Name = "label5";
            label5.Size = new Size(60, 18);
            label5.TabIndex = 24;
            label5.Text = "Entidad:";
            // 
            // FeBono
            // 
            FeBono.Checked = false;
            FeBono.Format = DateTimePickerFormat.Short;
            FeBono.Location = new Point(92, 78);
            FeBono.Name = "FeBono";
            FeBono.Size = new Size(120, 26);
            FeBono.TabIndex = 25;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(10, 78);
            label6.Name = "label6";
            label6.Size = new Size(52, 18);
            label6.TabIndex = 26;
            label6.Text = "Fecha:";
            // 
            // FlBonoActual
            // 
            FlBonoActual.AutoSize = true;
            FlBonoActual.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FlBonoActual.Location = new Point(12, 159);
            FlBonoActual.Name = "FlBonoActual";
            FlBonoActual.Size = new Size(102, 22);
            FlBonoActual.TabIndex = 28;
            FlBonoActual.Text = "Por defecto";
            FlBonoActual.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnBonoGraba);
            groupBox4.Controls.Add(BtnSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Location = new Point(400, 0);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(115, 194);
            groupBox4.TabIndex = 29;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnBonoGraba
            // 
            BtnBonoGraba.Location = new Point(10, 30);
            BtnBonoGraba.Name = "BtnBonoGraba";
            BtnBonoGraba.Size = new Size(100, 30);
            BtnBonoGraba.TabIndex = 7;
            BtnBonoGraba.Text = "Grabar";
            BtnBonoGraba.UseVisualStyleBackColor = true;
            BtnBonoGraba.Click += BtnBonoGraba_Click;
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.Location = new Point(9, 158);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 6;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // CoEntidad
            // 
            CoEntidad.Location = new Point(92, 10);
            CoEntidad.Name = "CoEntidad";
            CoEntidad.Size = new Size(296, 27);
            CoEntidad.TabIndex = 30;
            CoEntidad.TipoPersona = null;          
            // 
            // FrmBonoGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(515, 194);
            Controls.Add(CoEntidad);
            Controls.Add(groupBox4);
            Controls.Add(FlBonoActual);
            Controls.Add(FeBono);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(CoTipoBono);
            Controls.Add(label2);
            Controls.Add(SsBono);
            Controls.Add(label1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmBonoGetById";
            Text = "Bono";
            Load += FrmBonoGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox SsBono;
        private Label label2;
        private ComboBox CoTipoBono;
        private Label label5;
        private DateTimePicker FeBono;
        private Label label6;
        private CheckBox FlBonoActual;
        private GroupBox groupBox4;
        private Button BtnBonoGraba;
        private Button BtnSale;
        private Maestro.Persona.Control.PersonaBusca CoEntidad;
    }
}
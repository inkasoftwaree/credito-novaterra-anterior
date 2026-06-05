namespace Logistica.Maestro.TelCor
{
    partial class FrmTelCorGetById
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
            LblCoClasificacion = new Label();
            label1 = new Label();
            CoTipo = new ComboBox();
            NoTelCor = new TextBox();
            FlWhatsapp = new CheckBox();
            FlTelegram = new CheckBox();
            groupBox1 = new GroupBox();
            BtnGraba = new Button();
            BtnSale = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // LblCoClasificacion
            // 
            LblCoClasificacion.AutoSize = true;
            LblCoClasificacion.Location = new Point(10, 50);
            LblCoClasificacion.Name = "LblCoClasificacion";
            LblCoClasificacion.Size = new Size(51, 18);
            LblCoClasificacion.TabIndex = 0;
            LblCoClasificacion.Text = "label1";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 10);
            label1.Name = "label1";
            label1.Size = new Size(46, 18);
            label1.TabIndex = 1;
            label1.Text = "Tipo:";
            // 
            // CoTipo
            // 
            CoTipo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoTipo.FormattingEnabled = true;
            CoTipo.Location = new Point(160, 10);
            CoTipo.Name = "CoTipo";
            CoTipo.Size = new Size(290, 26);
            CoTipo.TabIndex = 2;
            CoTipo.Tag = "Seleccione tipo de contacto";
            // 
            // NoTelCor
            // 
            NoTelCor.Location = new Point(160, 50);
            NoTelCor.Name = "NoTelCor";
            NoTelCor.Size = new Size(290, 26);
            NoTelCor.TabIndex = 3;
            NoTelCor.Tag = "Ingrese dato del contacto";
            // 
            // FlWhatsapp
            // 
            FlWhatsapp.AutoSize = true;
            FlWhatsapp.Location = new Point(10, 90);
            FlWhatsapp.Name = "FlWhatsapp";
            FlWhatsapp.Size = new Size(123, 22);
            FlWhatsapp.TabIndex = 4;
            FlWhatsapp.Text = "Es Whatsapp";
            FlWhatsapp.UseVisualStyleBackColor = true;
            // 
            // FlTelegram
            // 
            FlTelegram.AutoSize = true;
            FlTelegram.Location = new Point(10, 120);
            FlTelegram.Name = "FlTelegram";
            FlTelegram.Size = new Size(116, 22);
            FlTelegram.TabIndex = 5;
            FlTelegram.Text = "Es Telegram";
            FlTelegram.UseVisualStyleBackColor = true;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnGraba);
            groupBox1.Controls.Add(BtnSale);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(458, 0);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(122, 149);
            groupBox1.TabIndex = 15;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnGraba
            // 
            BtnGraba.Location = new Point(10, 26);
            BtnGraba.Margin = new Padding(4);
            BtnGraba.Name = "BtnGraba";
            BtnGraba.Size = new Size(96, 28);
            BtnGraba.TabIndex = 12;
            BtnGraba.Text = "Grabar";
            BtnGraba.UseVisualStyleBackColor = true;
            BtnGraba.Click += BtnGraba_Click;
            // 
            // BtnSale
            // 
            BtnSale.Location = new Point(10, 110);
            BtnSale.Margin = new Padding(4);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(96, 28);
            BtnSale.TabIndex = 13;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // FrmTelCorGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(580, 149);
            Controls.Add(groupBox1);
            Controls.Add(FlTelegram);
            Controls.Add(FlWhatsapp);
            Controls.Add(NoTelCor);
            Controls.Add(CoTipo);
            Controls.Add(label1);
            Controls.Add(LblCoClasificacion);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmTelCorGetById";
            Text = "Contacto";
            Load += FrmTelCorGetById_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label LblCoClasificacion;
        private Label label1;
        private ComboBox CoTipo;
        private TextBox NoTelCor;
        private CheckBox FlWhatsapp;
        private CheckBox FlTelegram;
        private GroupBox groupBox1;
        private Button BtnGraba;
        private Button BtnSale;
    }
}
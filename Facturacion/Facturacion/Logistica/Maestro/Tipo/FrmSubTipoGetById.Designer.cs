namespace Logistica.Maestro.Tipo
{
    partial class FrmSubTipoGetById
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
            CldColor = new ColorDialog();
            groupBox4 = new GroupBox();
            BtnTipoGraba = new Button();
            BtnSale = new Button();
            groupBox1 = new GroupBox();
            NoColor = new Label();
            label6 = new Label();
            label7 = new Label();
            NoIcono = new TextBox();
            TxDescripcion = new TextBox();
            label5 = new Label();
            NoValor = new TextBox();
            label4 = new Label();
            NoSigla = new TextBox();
            label3 = new Label();
            NoTipo = new TextBox();
            label2 = new Label();
            NuOrden = new TextBox();
            label1 = new Label();
            groupBox4.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnTipoGraba);
            groupBox4.Controls.Add(BtnSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Location = new Point(538, 0);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(115, 187);
            groupBox4.TabIndex = 29;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnTipoGraba
            // 
            BtnTipoGraba.Location = new Point(9, 25);
            BtnTipoGraba.Name = "BtnTipoGraba";
            BtnTipoGraba.Size = new Size(100, 30);
            BtnTipoGraba.TabIndex = 7;
            BtnTipoGraba.Text = "Grabar";
            BtnTipoGraba.UseVisualStyleBackColor = true;
            BtnTipoGraba.Click += BtnTipoGraba_Click;
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.Location = new Point(9, 151);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 6;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(NoColor);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(NoIcono);
            groupBox1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(3, 122);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(516, 60);
            groupBox1.TabIndex = 42;
            groupBox1.TabStop = false;
            groupBox1.Text = "Adminsitrador";
            // 
            // NoColor
            // 
            NoColor.BorderStyle = BorderStyle.Fixed3D;
            NoColor.Location = new Point(85, 27);
            NoColor.Name = "NoColor";
            NoColor.Size = new Size(40, 26);
            NoColor.TabIndex = 12;
            NoColor.Click += NoColor_Click;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(8, 27);
            label6.Name = "label6";
            label6.Size = new Size(45, 18);
            label6.TabIndex = 11;
            label6.Text = "Color:";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(146, 27);
            label7.Name = "label7";
            label7.Size = new Size(50, 18);
            label7.TabIndex = 13;
            label7.Text = "Icono:";
            // 
            // NoIcono
            // 
            NoIcono.Location = new Point(214, 25);
            NoIcono.MaxLength = 30;
            NoIcono.Name = "NoIcono";
            NoIcono.Size = new Size(296, 26);
            NoIcono.TabIndex = 14;
            // 
            // TxDescripcion
            // 
            TxDescripcion.Location = new Point(88, 78);
            TxDescripcion.MaxLength = 1000;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(431, 38);
            TxDescripcion.TabIndex = 41;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(3, 78);
            label5.Name = "label5";
            label5.Size = new Size(85, 18);
            label5.TabIndex = 40;
            label5.Text = "Descripción:";
            // 
            // NoValor
            // 
            NoValor.Location = new Point(269, 46);
            NoValor.MaxLength = 20;
            NoValor.Name = "NoValor";
            NoValor.Size = new Size(249, 26);
            NoValor.TabIndex = 39;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(218, 46);
            label4.Name = "label4";
            label4.Size = new Size(45, 18);
            label4.TabIndex = 38;
            label4.Text = "Valor:";
            // 
            // NoSigla
            // 
            NoSigla.Location = new Point(88, 46);
            NoSigla.MaxLength = 10;
            NoSigla.Name = "NoSigla";
            NoSigla.Size = new Size(120, 26);
            NoSigla.TabIndex = 37;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(3, 46);
            label3.Name = "label3";
            label3.Size = new Size(41, 18);
            label3.TabIndex = 36;
            label3.Text = "Sigla:";
            // 
            // NoTipo
            // 
            NoTipo.Location = new Point(218, 9);
            NoTipo.MaxLength = 150;
            NoTipo.Name = "NoTipo";
            NoTipo.Size = new Size(300, 26);
            NoTipo.TabIndex = 35;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(134, 9);
            label2.Name = "label2";
            label2.Size = new Size(65, 18);
            label2.TabIndex = 34;
            label2.Text = "Nombre:";
            // 
            // NuOrden
            // 
            NuOrden.Location = new Point(88, 9);
            NuOrden.MaxLength = 4;
            NuOrden.Name = "NuOrden";
            NuOrden.Size = new Size(40, 26);
            NuOrden.TabIndex = 33;
            NuOrden.TextAlign = HorizontalAlignment.Right;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(3, 9);
            label1.Name = "label1";
            label1.Size = new Size(53, 18);
            label1.TabIndex = 32;
            label1.Text = "Orden:";
            // 
            // FrmSubTipoGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(653, 187);
            Controls.Add(groupBox1);
            Controls.Add(TxDescripcion);
            Controls.Add(label5);
            Controls.Add(NoValor);
            Controls.Add(label4);
            Controls.Add(NoSigla);
            Controls.Add(label3);
            Controls.Add(NoTipo);
            Controls.Add(label2);
            Controls.Add(NuOrden);
            Controls.Add(label1);
            Controls.Add(groupBox4);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmSubTipoGetById";
            Text = "Sub Tipo";
            Load += FrmTipoGetById_Load;
            groupBox4.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ColorDialog CldColor;
        private GroupBox groupBox4;
        private Button BtnTipoGraba;
        private Button BtnSale;
        private GroupBox groupBox1;
        private Label NoColor;
        private Label label6;
        private Label label7;
        private TextBox NoIcono;
        private TextBox TxDescripcion;
        private Label label5;
        private TextBox NoValor;
        private Label label4;
        private TextBox NoSigla;
        private Label label3;
        private TextBox NoTipo;
        private Label label2;
        private TextBox NuOrden;
        private Label label1;
    }
}
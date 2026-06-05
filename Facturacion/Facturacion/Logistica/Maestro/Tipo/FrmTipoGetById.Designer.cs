namespace Logistica.Maestro.Tipo
{
    partial class FrmTipoGetById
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
            NuOrden = new TextBox();
            NoTipo = new TextBox();
            label2 = new Label();
            NoSigla = new TextBox();
            label3 = new Label();
            NoValor = new TextBox();
            label4 = new Label();
            TxDescripcion = new TextBox();
            label5 = new Label();
            label6 = new Label();
            NoColor = new Label();
            NoIcono = new TextBox();
            label7 = new Label();
            groupBox4 = new GroupBox();
            BtnTipoGraba = new Button();
            BtnSale = new Button();
            GrdTipoHijo = new Mozo.Control.MzGrid();
            groupBox1 = new GroupBox();
            groupBox4.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(4, 9);
            label1.Name = "label1";
            label1.Size = new Size(53, 18);
            label1.TabIndex = 0;
            label1.Text = "Orden:";
            // 
            // NuOrden
            // 
            NuOrden.Location = new Point(89, 9);
            NuOrden.MaxLength = 4;
            NuOrden.Name = "NuOrden";
            NuOrden.Size = new Size(40, 26);
            NuOrden.TabIndex = 1;
            NuOrden.TextAlign = HorizontalAlignment.Right;
            // 
            // NoTipo
            // 
            NoTipo.Location = new Point(219, 9);
            NoTipo.MaxLength = 150;
            NoTipo.Name = "NoTipo";
            NoTipo.Size = new Size(271, 26);
            NoTipo.TabIndex = 3;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(135, 9);
            label2.Name = "label2";
            label2.Size = new Size(65, 18);
            label2.TabIndex = 2;
            label2.Text = "Nombre:";
            // 
            // NoSigla
            // 
            NoSigla.Location = new Point(89, 46);
            NoSigla.MaxLength = 10;
            NoSigla.Name = "NoSigla";
            NoSigla.Size = new Size(100, 26);
            NoSigla.TabIndex = 5;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(4, 46);
            label3.Name = "label3";
            label3.Size = new Size(41, 18);
            label3.TabIndex = 4;
            label3.Text = "Sigla:";
            // 
            // NoValor
            // 
            NoValor.Location = new Point(260, 46);
            NoValor.MaxLength = 20;
            NoValor.Name = "NoValor";
            NoValor.Size = new Size(230, 26);
            NoValor.TabIndex = 7;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(200, 50);
            label4.Name = "label4";
            label4.Size = new Size(45, 18);
            label4.TabIndex = 6;
            label4.Text = "Valor:";
            // 
            // TxDescripcion
            // 
            TxDescripcion.Location = new Point(89, 78);
            TxDescripcion.MaxLength = 1000;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(400, 38);
            TxDescripcion.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(4, 78);
            label5.Name = "label5";
            label5.Size = new Size(85, 18);
            label5.TabIndex = 8;
            label5.Text = "Descripción:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(10, 30);
            label6.Name = "label6";
            label6.Size = new Size(45, 18);
            label6.TabIndex = 11;
            label6.Text = "Color:";
            // 
            // NoColor
            // 
            NoColor.BorderStyle = BorderStyle.Fixed3D;
            NoColor.Location = new Point(90, 30);
            NoColor.Name = "NoColor";
            NoColor.Size = new Size(40, 26);
            NoColor.TabIndex = 12;
            NoColor.Click += NoColor_Click;
            // 
            // NoIcono
            // 
            NoIcono.Location = new Point(200, 30);
            NoIcono.MaxLength = 30;
            NoIcono.Name = "NoIcono";
            NoIcono.Size = new Size(290, 26);
            NoIcono.TabIndex = 14;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(140, 30);
            label7.Name = "label7";
            label7.Size = new Size(50, 18);
            label7.TabIndex = 13;
            label7.Text = "Icono:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnTipoGraba);
            groupBox4.Controls.Add(BtnSale);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Location = new Point(674, 0);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(115, 433);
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
            BtnSale.Location = new Point(9, 397);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 6;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // GrdTipoHijo
            // 
            GrdTipoHijo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdTipoHijo.Location = new Point(0, 185);
            GrdTipoHijo.Margin = new Padding(0);
            GrdTipoHijo.Name = "GrdTipoHijo";
            GrdTipoHijo.Size = new Size(670, 247);
            GrdTipoHijo.TabIndex = 30;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(NoColor);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(NoIcono);
            groupBox1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(0, 122);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(500, 60);
            groupBox1.TabIndex = 31;
            groupBox1.TabStop = false;
            groupBox1.Text = "Adminsitrador";
            // 
            // FrmTipoGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(789, 433);
            Controls.Add(groupBox1);
            Controls.Add(GrdTipoHijo);
            Controls.Add(groupBox4);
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
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmTipoGetById";
            Text = "Tipo";
            Load += FrmTipoGetById_Load;
            groupBox4.ResumeLayout(false);
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private TextBox NuOrden;
        private TextBox NoTipo;
        private Label label2;
        private TextBox NoSigla;
        private Label label3;
        private TextBox NoValor;
        private Label label4;
        private TextBox TxDescripcion;
        private Label label5;
        private Label label6;
        private Label NoColor;
        private TextBox NoIcono;
        private Label label7;
        private GroupBox groupBox4;
        private Button BtnTipoGraba;
        private Button BtnSale;
        private Mozo.Control.MzGrid GrdTipoHijo;
        private GroupBox groupBox1;
    }
}
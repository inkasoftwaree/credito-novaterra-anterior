namespace Logistica.Empresa.Local
{
    partial class FrmLocalGetById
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
            label7 = new Label();
            NoLocal = new TextBox();
            groupBox4 = new GroupBox();
            BtnLocalSale = new Button();
            BtnLocalGraba = new Button();
            label8 = new Label();
            CoDepartamento = new ComboBox();
            label9 = new Label();
            CoProvincia = new ComboBox();
            label10 = new Label();
            CoDistrito = new ComboBox();
            label1 = new Label();
            NoCodigoPostal = new TextBox();
            label2 = new Label();
            NoDireccion = new TextBox();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(10, 10);
            label7.Name = "label7";
            label7.Size = new Size(65, 18);
            label7.TabIndex = 63;
            label7.Text = "Nombre:";
            // 
            // NoLocal
            // 
            NoLocal.Location = new Point(110, 10);
            NoLocal.MaxLength = 150;
            NoLocal.Name = "NoLocal";
            NoLocal.Size = new Size(370, 26);
            NoLocal.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnLocalSale);
            groupBox4.Controls.Add(BtnLocalGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(499, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 210);
            groupBox4.TabIndex = 73;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnLocalSale
            // 
            BtnLocalSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnLocalSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnLocalSale.Location = new Point(10, 170);
            BtnLocalSale.Margin = new Padding(5);
            BtnLocalSale.Name = "BtnLocalSale";
            BtnLocalSale.Size = new Size(100, 30);
            BtnLocalSale.TabIndex = 8;
            BtnLocalSale.Text = "Salir";
            BtnLocalSale.UseVisualStyleBackColor = true;
            BtnLocalSale.Click += BtnMarcaSale_Click;
            // 
            // BtnLocalGraba
            // 
            BtnLocalGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnLocalGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnLocalGraba.Location = new Point(10, 24);
            BtnLocalGraba.Margin = new Padding(0);
            BtnLocalGraba.Name = "BtnLocalGraba";
            BtnLocalGraba.Size = new Size(100, 30);
            BtnLocalGraba.TabIndex = 73;
            BtnLocalGraba.Text = "Grabar";
            BtnLocalGraba.UseVisualStyleBackColor = true;
            BtnLocalGraba.Click += BtnMarcaGraba_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label8.Location = new Point(10, 110);
            label8.Name = "label8";
            label8.Size = new Size(107, 18);
            label8.TabIndex = 77;
            label8.Text = "Departamento:";
            // 
            // CoDepartamento
            // 
            CoDepartamento.DropDownStyle = ComboBoxStyle.DropDownList;
            CoDepartamento.FormattingEnabled = true;
            CoDepartamento.Location = new Point(10, 130);
            CoDepartamento.Name = "CoDepartamento";
            CoDepartamento.Size = new Size(140, 26);
            CoDepartamento.TabIndex = 78;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label9.Location = new Point(160, 110);
            label9.Name = "label9";
            label9.Size = new Size(69, 18);
            label9.TabIndex = 79;
            label9.Text = "Provincia:";
            // 
            // CoProvincia
            // 
            CoProvincia.DropDownStyle = ComboBoxStyle.DropDownList;
            CoProvincia.FormattingEnabled = true;
            CoProvincia.Location = new Point(160, 130);
            CoProvincia.Name = "CoProvincia";
            CoProvincia.Size = new Size(140, 26);
            CoProvincia.TabIndex = 80;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label10.Location = new Point(310, 110);
            label10.Name = "label10";
            label10.Size = new Size(57, 18);
            label10.TabIndex = 81;
            label10.Text = "Distrito:";
            // 
            // CoDistrito
            // 
            CoDistrito.DropDownStyle = ComboBoxStyle.DropDownList;
            CoDistrito.FormattingEnabled = true;
            CoDistrito.Location = new Point(310, 130);
            CoDistrito.Name = "CoDistrito";
            CoDistrito.Size = new Size(170, 26);
            CoDistrito.TabIndex = 82;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 170);
            label1.Name = "label1";
            label1.Size = new Size(99, 18);
            label1.TabIndex = 84;
            label1.Text = "Codigo Postal:";
            // 
            // NoCodigoPostal
            // 
            NoCodigoPostal.Location = new Point(110, 170);
            NoCodigoPostal.MaxLength = 50;
            NoCodigoPostal.Name = "NoCodigoPostal";
            NoCodigoPostal.Size = new Size(300, 26);
            NoCodigoPostal.TabIndex = 83;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(10, 50);
            label2.Name = "label2";
            label2.Size = new Size(70, 18);
            label2.TabIndex = 86;
            label2.Text = "Dirección:";
            // 
            // NoDireccion
            // 
            NoDireccion.Location = new Point(110, 50);
            NoDireccion.MaxLength = 300;
            NoDireccion.Multiline = true;
            NoDireccion.Name = "NoDireccion";
            NoDireccion.Size = new Size(370, 50);
            NoDireccion.TabIndex = 85;
            // 
            // FrmLocalGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(614, 210);
            Controls.Add(label2);
            Controls.Add(NoDireccion);
            Controls.Add(label1);
            Controls.Add(NoCodigoPostal);
            Controls.Add(label8);
            Controls.Add(CoDepartamento);
            Controls.Add(label9);
            Controls.Add(CoProvincia);
            Controls.Add(label10);
            Controls.Add(CoDistrito);
            Controls.Add(groupBox4);
            Controls.Add(label7);
            Controls.Add(NoLocal);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmLocalGetById";
            Text = "Almacen";
            Load += FrmArticuloGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label16;
        private Button BtnArticuloSale;
        private Label label7;
        private TextBox NoLocal;
        private GroupBox groupBox4;
        private Button BtnLocalSale;
        private Button BtnLocalGraba;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label8;
        private ComboBox CoDepartamento;
        private Label label9;
        private ComboBox CoProvincia;
        private Label label10;
        private ComboBox CoDistrito;
        private Label label1;
        private TextBox NoCodigoPostal;
        private TextBox NoDireccion;
    }
}
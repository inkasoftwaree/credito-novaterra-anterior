namespace Logistica.Inventario.Marca
{
    partial class FrmMarcaGetById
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
            label14 = new Label();
            TxDescripcion = new TextBox();
            label7 = new Label();
            NuOrden = new TextBox();
            NoMarca = new TextBox();
            label5 = new Label();
            groupBox4 = new GroupBox();
            BtnMarcaSale = new Button();
            BtnMarcaGraba = new Button();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label14.Location = new Point(5, 45);
            label14.Name = "label14";
            label14.Size = new Size(85, 18);
            label14.TabIndex = 71;
            label14.Text = "Descripción:";
            // 
            // TxDescripcion
            // 
            TxDescripcion.Location = new Point(90, 45);
            TxDescripcion.MaxLength = 500;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(348, 52);
            TxDescripcion.TabIndex = 1;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(167, 9);
            label7.Name = "label7";
            label7.Size = new Size(65, 18);
            label7.TabIndex = 63;
            label7.Text = "Nombre:";
            // 
            // NuOrden
            // 
            NuOrden.Location = new Point(90, 6);
            NuOrden.MaxLength = 5;
            NuOrden.Name = "NuOrden";
            NuOrden.Size = new Size(50, 26);
            NuOrden.TabIndex = 3;
            // 
            // NoMarca
            // 
            NoMarca.Location = new Point(238, 9);
            NoMarca.MaxLength = 150;
            NoMarca.Name = "NoMarca";
            NoMarca.Size = new Size(200, 26);
            NoMarca.TabIndex = 0;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(5, 9);
            label5.Name = "label5";
            label5.Size = new Size(53, 18);
            label5.TabIndex = 58;
            label5.Text = "Orden:";
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnMarcaSale);
            groupBox4.Controls.Add(BtnMarcaGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(446, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 119);
            groupBox4.TabIndex = 73;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnMarcaSale
            // 
            BtnMarcaSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnMarcaSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnMarcaSale.Location = new Point(10, 79);
            BtnMarcaSale.Margin = new Padding(5);
            BtnMarcaSale.Name = "BtnMarcaSale";
            BtnMarcaSale.Size = new Size(100, 30);
            BtnMarcaSale.TabIndex = 8;
            BtnMarcaSale.Text = "Salir";
            BtnMarcaSale.UseVisualStyleBackColor = true;
            BtnMarcaSale.Click += BtnMarcaSale_Click;
            // 
            // BtnMarcaGraba
            // 
            BtnMarcaGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnMarcaGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnMarcaGraba.Location = new Point(10, 24);
            BtnMarcaGraba.Margin = new Padding(0);
            BtnMarcaGraba.Name = "BtnMarcaGraba";
            BtnMarcaGraba.Size = new Size(100, 30);
            BtnMarcaGraba.TabIndex = 73;
            BtnMarcaGraba.Text = "Grabar";
            BtnMarcaGraba.UseVisualStyleBackColor = true;
            BtnMarcaGraba.Click += BtnMarcaGraba_Click;
            // 
            // FrmMarcaGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(561, 119);
            Controls.Add(groupBox4);
            Controls.Add(label14);
            Controls.Add(TxDescripcion);
            Controls.Add(label7);
            Controls.Add(NuOrden);
            Controls.Add(NoMarca);
            Controls.Add(label5);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmMarcaGetById";
            Text = "Marca";
            Load += FrmArticuloGetById_Load;
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label16;
        private ComboBox comboBox1;
        private Button BtnArticuloSale;
        private Label label14;
        private TextBox TxDescripcion;
        private Label label7;
        private TextBox NuOrden;
        private TextBox NoMarca;
        private Label label5;
        private GroupBox groupBox4;
        private Button BtnMarcaSale;
        private Button BtnMarcaGraba;
        private Label label6;
        private Label label3;
        private Label label2;
        private Label label1;
    }
}
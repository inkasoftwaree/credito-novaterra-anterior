namespace Logistica.Facturacion.Compra
{
    partial class FrmCompraIndex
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
            d = new Label();
            CoTipoDocumento = new ComboBox();
            CoModoPago = new ComboBox();
            label1 = new Label();
            GrdCompra = new Mozo.Control.MzGrid();
            groupBox1 = new GroupBox();
            BtnCompraSale = new Button();
            BtnCompraBusca = new Button();
            groupBox2 = new GroupBox();
            label4 = new Label();
            label2 = new Label();
            FeFinal = new DateTimePicker();
            FeInicio = new DateTimePicker();
            NuDocumento = new TextBox();
            label3 = new Label();
            CoEstReg = new ComboBox();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // d
            // 
            d.AutoSize = true;
            d.Location = new Point(290, 30);
            d.Name = "d";
            d.Size = new Size(102, 18);
            d.TabIndex = 0;
            d.Text = "Documento:";
            // 
            // CoTipoDocumento
            // 
            CoTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            CoTipoDocumento.FormattingEnabled = true;
            CoTipoDocumento.Location = new Point(290, 50);
            CoTipoDocumento.Name = "CoTipoDocumento";
            CoTipoDocumento.Size = new Size(130, 26);
            CoTipoDocumento.TabIndex = 1;
            // 
            // CoModoPago
            // 
            CoModoPago.DropDownStyle = ComboBoxStyle.DropDownList;
            CoModoPago.FormattingEnabled = true;
            CoModoPago.Location = new Point(520, 50);
            CoModoPago.Name = "CoModoPago";
            CoModoPago.Size = new Size(130, 26);
            CoModoPago.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(520, 30);
            label1.Name = "label1";
            label1.Size = new Size(99, 18);
            label1.TabIndex = 3;
            label1.Text = "Modo pago:";
            // 
            // GrdCompra
            // 
            GrdCompra.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdCompra.Location = new Point(1, 88);
            GrdCompra.Margin = new Padding(0);
            GrdCompra.Name = "GrdCompra";
            GrdCompra.Size = new Size(948, 440);
            GrdCompra.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnCompraSale);
            groupBox1.Controls.Add(BtnCompraBusca);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(956, 0);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(115, 530);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnCompraSale
            // 
            BtnCompraSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnCompraSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnCompraSale.Location = new Point(10, 490);
            BtnCompraSale.Margin = new Padding(5);
            BtnCompraSale.Name = "BtnCompraSale";
            BtnCompraSale.Size = new Size(100, 30);
            BtnCompraSale.TabIndex = 8;
            BtnCompraSale.Text = "Salir";
            BtnCompraSale.UseVisualStyleBackColor = true;
            BtnCompraSale.Click += BtnPersonaSale_Click;
            // 
            // BtnCompraBusca
            // 
            BtnCompraBusca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnCompraBusca.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnCompraBusca.Location = new Point(6, 21);
            BtnCompraBusca.Margin = new Padding(0);
            BtnCompraBusca.Name = "BtnCompraBusca";
            BtnCompraBusca.Size = new Size(100, 30);
            BtnCompraBusca.TabIndex = 73;
            BtnCompraBusca.Text = "Busca";
            BtnCompraBusca.UseVisualStyleBackColor = true;
            BtnCompraBusca.Click += BtnPersonaBusca_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(FeFinal);
            groupBox2.Controls.Add(FeInicio);
            groupBox2.Controls.Add(NuDocumento);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(CoEstReg);
            groupBox2.Controls.Add(CoTipoDocumento);
            groupBox2.Controls.Add(d);
            groupBox2.Controls.Add(CoModoPago);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(948, 85);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Criterios de Busqueda";           
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(150, 30);
            label4.Name = "label4";
            label4.Size = new Size(48, 18);
            label4.TabIndex = 12;
            label4.Text = "Final:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(10, 30);
            label2.Name = "label2";
            label2.Size = new Size(53, 18);
            label2.TabIndex = 11;
            label2.Text = "Inicio:";
            // 
            // FeFinal
            // 
            FeFinal.Location = new Point(150, 50);
            FeFinal.Name = "FeFinal";
            FeFinal.ShowCheckBox = true;
            FeFinal.Size = new Size(130, 26);
            FeFinal.TabIndex = 10;
            // 
            // FeInicio
            // 
            FeInicio.Location = new Point(10, 50);
            FeInicio.Name = "FeInicio";
            FeInicio.ShowCheckBox = true;
            FeInicio.Size = new Size(130, 26);
            FeInicio.TabIndex = 9;
            // 
            // NuDocumento
            // 
            NuDocumento.Location = new Point(420, 50);
            NuDocumento.Name = "NuDocumento";
            NuDocumento.Size = new Size(90, 26);
            NuDocumento.TabIndex = 8;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(660, 30);
            label3.Name = "label3";
            label3.Size = new Size(66, 18);
            label3.TabIndex = 7;
            label3.Text = "Estado:";
            // 
            // CoEstReg
            // 
            CoEstReg.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstReg.FormattingEnabled = true;
            CoEstReg.Location = new Point(660, 50);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(100, 26);
            CoEstReg.TabIndex = 6;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // FrmCompraIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1071, 530);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(GrdCompra);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmCompraIndex";
            Text = "Compras";
            Load += FrmPersonaIndex_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label d;
        private ComboBox CoTipoDocumento;
        private ComboBox CoModoPago;
        private Label label1;
        private Mozo.Control.MzGrid GrdCompra;
        private GroupBox groupBox1;
        private Button BtnCompraSale;
        private Button BtnCompraBusca;
        private GroupBox groupBox2;
        private ComboBox CoEstReg;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Label label3;
        private TextBox NuDocumento;
        private Label label4;
        private Label label2;
        private DateTimePicker FeFinal;
        private DateTimePicker FeInicio;
    }
}
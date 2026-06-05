namespace Logistica.Facturacion.Correlativo
{
    partial class FrmCorrelativoIndex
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
            CoLocal = new ComboBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            BtnCorrelativoSale = new Button();
            groupBox2 = new GroupBox();
            label3 = new Label();
            CoEstReg = new ComboBox();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            GrdCorrelativo = new Mozo.Control.MzGridMasterDetail();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // d
            // 
            d.AutoSize = true;
            d.Location = new Point(201, 27);
            d.Name = "d";
            d.Size = new Size(102, 18);
            d.TabIndex = 0;
            d.Text = "Documento:";
            // 
            // CoTipoDocumento
            // 
            CoTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            CoTipoDocumento.FormattingEnabled = true;
            CoTipoDocumento.Location = new Point(201, 47);
            CoTipoDocumento.Name = "CoTipoDocumento";
            CoTipoDocumento.Size = new Size(130, 26);
            CoTipoDocumento.TabIndex = 1;
            // 
            // CoLocal
            // 
            CoLocal.DropDownStyle = ComboBoxStyle.DropDownList;
            CoLocal.FormattingEnabled = true;
            CoLocal.Location = new Point(12, 47);
            CoLocal.Name = "CoLocal";
            CoLocal.Size = new Size(180, 26);
            CoLocal.TabIndex = 2;         
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 27);
            label1.Name = "label1";
            label1.Size = new Size(46, 18);
            label1.TabIndex = 3;
            label1.Text = "Local";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnCorrelativoSale);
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
            // BtnCorrelativoSale
            // 
            BtnCorrelativoSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnCorrelativoSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnCorrelativoSale.Location = new Point(10, 490);
            BtnCorrelativoSale.Margin = new Padding(5);
            BtnCorrelativoSale.Name = "BtnCorrelativoSale";
            BtnCorrelativoSale.Size = new Size(100, 30);
            BtnCorrelativoSale.TabIndex = 8;
            BtnCorrelativoSale.Text = "Salir";
            BtnCorrelativoSale.UseVisualStyleBackColor = true;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(CoEstReg);
            groupBox2.Controls.Add(CoTipoDocumento);
            groupBox2.Controls.Add(d);
            groupBox2.Controls.Add(CoLocal);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(948, 85);
            groupBox2.TabIndex = 8;
            groupBox2.TabStop = false;
            groupBox2.Text = "Criterios de Busqueda";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(343, 27);
            label3.Name = "label3";
            label3.Size = new Size(66, 18);
            label3.TabIndex = 7;
            label3.Text = "Estado:";
            // 
            // CoEstReg
            // 
            CoEstReg.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstReg.FormattingEnabled = true;
            CoEstReg.Location = new Point(343, 47);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(100, 26);
            CoEstReg.TabIndex = 6;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // GrdCorrelativo
            // 
            GrdCorrelativo.Location = new Point(0, 88);
            GrdCorrelativo.Margin = new Padding(0);
            GrdCorrelativo.Name = "GrdCorrelativo";
            GrdCorrelativo.SettingMaster = null;
            GrdCorrelativo.Size = new Size(948, 442);
            GrdCorrelativo.TabIndex = 9;
            // 
            // FrmCorrelativoIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1071, 530);
            Controls.Add(GrdCorrelativo);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmCorrelativoIndex";
            Text = "Correlativos";
            Load += FrmPersonaIndex_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label d;
        private ComboBox CoTipoDocumento;
        private ComboBox CoLocal;
        private Label label1;
        private GroupBox groupBox1;
        private Button BtnCorrelativoSale;
        private GroupBox groupBox2;
        private ComboBox CoEstReg;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Label label3;
        private Mozo.Control.MzGridMasterDetail GrdCorrelativo;
    }
}
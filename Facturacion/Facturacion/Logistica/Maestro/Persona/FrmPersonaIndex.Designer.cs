namespace Logistica.Maestro.Persona
{
    partial class FrmPersonaIndex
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
            CoModulo = new ComboBox();
            CoTipoPersona = new ComboBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            BtnPersonaSale = new Button();
            BtnPersonaBusca = new Button();
            groupBox2 = new GroupBox();
            label3 = new Label();
            CoEstReg = new ComboBox();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            GrdPersona = new Mozo.Control.MzGridMasterDetail();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // d
            // 
            d.AutoSize = true;
            d.Location = new Point(6, 22);
            d.Name = "d";
            d.Size = new Size(69, 18);
            d.TabIndex = 0;
            d.Text = "Módulo:";
            // 
            // CoModulo
            // 
            CoModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoModulo.FormattingEnabled = true;
            CoModulo.Location = new Point(6, 43);
            CoModulo.Name = "CoModulo";
            CoModulo.Size = new Size(200, 26);
            CoModulo.TabIndex = 1;
            CoModulo.SelectedIndexChanged += CoModulo_SelectedIndexChanged;
            // 
            // CoTipoPersona
            // 
            CoTipoPersona.DropDownStyle = ComboBoxStyle.DropDownList;
            CoTipoPersona.FormattingEnabled = true;
            CoTipoPersona.Location = new Point(212, 43);
            CoTipoPersona.Name = "CoTipoPersona";
            CoTipoPersona.Size = new Size(200, 26);
            CoTipoPersona.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(212, 22);
            label1.Name = "label1";
            label1.Size = new Size(111, 18);
            label1.TabIndex = 3;
            label1.Text = "Tipo Persona:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnPersonaSale);
            groupBox1.Controls.Add(BtnPersonaBusca);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(956, 0);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(115, 584);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnPersonaSale
            // 
            BtnPersonaSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnPersonaSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnPersonaSale.Location = new Point(10, 544);
            BtnPersonaSale.Margin = new Padding(5);
            BtnPersonaSale.Name = "BtnPersonaSale";
            BtnPersonaSale.Size = new Size(100, 30);
            BtnPersonaSale.TabIndex = 8;
            BtnPersonaSale.Text = "Salir";
            BtnPersonaSale.UseVisualStyleBackColor = true;
            BtnPersonaSale.Click += BtnPersonaSale_Click;
            // 
            // BtnPersonaBusca
            // 
            BtnPersonaBusca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnPersonaBusca.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnPersonaBusca.Location = new Point(6, 21);
            BtnPersonaBusca.Margin = new Padding(0);
            BtnPersonaBusca.Name = "BtnPersonaBusca";
            BtnPersonaBusca.Size = new Size(100, 30);
            BtnPersonaBusca.TabIndex = 73;
            BtnPersonaBusca.Text = "Busca";
            BtnPersonaBusca.UseVisualStyleBackColor = true;
            BtnPersonaBusca.Click += BtnPersonaBusca_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(CoEstReg);
            groupBox2.Controls.Add(CoModulo);
            groupBox2.Controls.Add(d);
            groupBox2.Controls.Add(CoTipoPersona);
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
            label3.Location = new Point(420, 20);
            label3.Name = "label3";
            label3.Size = new Size(66, 18);
            label3.TabIndex = 7;
            label3.Text = "Estado:";
            // 
            // CoEstReg
            // 
            CoEstReg.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstReg.FormattingEnabled = true;
            CoEstReg.Location = new Point(420, 42);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(100, 26);
            CoEstReg.TabIndex = 6;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // GrdPersona
            // 
            GrdPersona.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdPersona.Location = new Point(0, 88);
            GrdPersona.Margin = new Padding(0);
            GrdPersona.Name = "GrdPersona";
            GrdPersona.SettingMaster = null;
            GrdPersona.Size = new Size(948, 496);
            GrdPersona.TabIndex = 9;
            // 
            // FrmPersonaIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1071, 584);
            Controls.Add(GrdPersona);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPersonaIndex";
            Text = "Personas";
            Load += FrmPersonaIndex_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label d;
        private ComboBox CoModulo;
        private ComboBox CoTipoPersona;
        private Label label1;
        private GroupBox groupBox1;
        private Button BtnPersonaSale;
        private Button BtnPersonaBusca;
        private GroupBox groupBox2;
        private ComboBox CoEstReg;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
        private Label label3;
        private Mozo.Control.MzGridMasterDetail GrdPersona;
    }
}
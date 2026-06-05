namespace Logistica.Facturacion.Correlativo
{
    partial class FrmCorrelativoGetById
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
            NuSerie = new TextBox();
            groupBox4 = new GroupBox();
            BtnCorrelativoSale = new Button();
            BtnCorrelativoGraba = new Button();
            NuDocumento = new TextBox();
            label1 = new Label();
            CoLocal = new ComboBox();
            label3 = new Label();
            CoTipoDocumento = new ComboBox();
            d = new Label();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label7.Location = new Point(12, 84);
            label7.Name = "label7";
            label7.Size = new Size(44, 18);
            label7.TabIndex = 63;
            label7.Text = "Serie:";
            // 
            // NuSerie
            // 
            NuSerie.Location = new Point(138, 76);
            NuSerie.MaxLength = 5;
            NuSerie.Name = "NuSerie";
            NuSerie.Size = new Size(120, 26);
            NuSerie.TabIndex = 0;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(BtnCorrelativoSale);
            groupBox4.Controls.Add(BtnCorrelativoGraba);
            groupBox4.Dock = DockStyle.Right;
            groupBox4.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox4.Location = new Point(389, 0);
            groupBox4.Margin = new Padding(5);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5);
            groupBox4.Size = new Size(115, 162);
            groupBox4.TabIndex = 73;
            groupBox4.TabStop = false;
            groupBox4.Text = "Opciones";
            // 
            // BtnCorrelativoSale
            // 
            BtnCorrelativoSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnCorrelativoSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnCorrelativoSale.Location = new Point(10, 122);
            BtnCorrelativoSale.Margin = new Padding(5);
            BtnCorrelativoSale.Name = "BtnCorrelativoSale";
            BtnCorrelativoSale.Size = new Size(100, 30);
            BtnCorrelativoSale.TabIndex = 8;
            BtnCorrelativoSale.Text = "Salir";
            BtnCorrelativoSale.UseVisualStyleBackColor = true;
            // 
            // BtnCorrelativoGraba
            // 
            BtnCorrelativoGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnCorrelativoGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnCorrelativoGraba.Location = new Point(10, 24);
            BtnCorrelativoGraba.Margin = new Padding(0);
            BtnCorrelativoGraba.Name = "BtnCorrelativoGraba";
            BtnCorrelativoGraba.Size = new Size(100, 30);
            BtnCorrelativoGraba.TabIndex = 73;
            BtnCorrelativoGraba.Text = "Grabar";
            BtnCorrelativoGraba.UseVisualStyleBackColor = true;
            // 
            // NuDocumento
            // 
            NuDocumento.Location = new Point(138, 116);
            NuDocumento.MaxLength = 200;
            NuDocumento.Name = "NuDocumento";
            NuDocumento.Size = new Size(120, 26);
            NuDocumento.TabIndex = 74;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(12, 116);
            label1.Name = "label1";
            label1.Size = new Size(108, 18);
            label1.TabIndex = 75;
            label1.Text = "N° documento:";
            // 
            // CoLocal
            // 
            CoLocal.DropDownStyle = ComboBoxStyle.DropDownList;
            CoLocal.FormattingEnabled = true;
            CoLocal.Location = new Point(138, 9);
            CoLocal.Name = "CoLocal";
            CoLocal.Size = new Size(180, 26);
            CoLocal.TabIndex = 78;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 9);
            label3.Name = "label3";
            label3.Size = new Size(53, 18);
            label3.TabIndex = 79;
            label3.Text = "Local:";
            // 
            // CoTipoDocumento
            // 
            CoTipoDocumento.DropDownStyle = ComboBoxStyle.DropDownList;
            CoTipoDocumento.FormattingEnabled = true;
            CoTipoDocumento.Location = new Point(138, 41);
            CoTipoDocumento.Name = "CoTipoDocumento";
            CoTipoDocumento.Size = new Size(130, 26);
            CoTipoDocumento.TabIndex = 81;
            // 
            // d
            // 
            d.AutoSize = true;
            d.Location = new Point(12, 41);
            d.Name = "d";
            d.Size = new Size(102, 18);
            d.TabIndex = 80;
            d.Text = "Documento:";
            // 
            // FrmCorrelativoGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(504, 162);
            Controls.Add(CoTipoDocumento);
            Controls.Add(d);
            Controls.Add(CoLocal);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(NuDocumento);
            Controls.Add(groupBox4);
            Controls.Add(label7);
            Controls.Add(NuSerie);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmCorrelativoGetById";
            Text = "Correlativo";
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label16;
        private Label label7;
        private TextBox NuSerie;
        private GroupBox groupBox4;
        private Button BtnCorrelativoSale;
        private Button BtnCorrelativoGraba;
        private Label label6;
        private Label label3;
        private Label label1;
        private TextBox NuDocumento;
        private ComboBox CoLocal;
        private ComboBox CoTipoDocumento;
        private Label d;
    }
}
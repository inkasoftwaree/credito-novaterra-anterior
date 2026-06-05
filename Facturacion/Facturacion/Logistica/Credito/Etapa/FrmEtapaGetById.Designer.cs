namespace Logistica.Credito.Etapa
{
    partial class FrmEtapaGetById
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
            BtnSale = new Button();
            BtnGraba = new Button();
            NoEtapa = new TextBox();
            label1 = new Label();
            groupBox1 = new GroupBox();
            PqTEA = new TextBox();
            label2 = new Label();
            label3 = new Label();
            PqITF = new TextBox();
            GrdManzana = new Mozo.Control.MzGridMasterDetail();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.Location = new Point(8, 570);
            BtnSale.Margin = new Padding(4);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 100;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // BtnGraba
            // 
            BtnGraba.Location = new Point(8, 27);
            BtnGraba.Margin = new Padding(4);
            BtnGraba.Name = "BtnGraba";
            BtnGraba.Size = new Size(100, 30);
            BtnGraba.TabIndex = 3;
            BtnGraba.Text = "Grabar";
            BtnGraba.UseVisualStyleBackColor = true;
            BtnGraba.Click += BtnGraba_Click;
            // 
            // NoEtapa
            // 
            NoEtapa.Location = new Point(116, 14);
            NoEtapa.Margin = new Padding(4);
            NoEtapa.Name = "NoEtapa";
            NoEtapa.Size = new Size(348, 26);
            NoEtapa.TabIndex = 0;
            NoEtapa.Tag = "Ingrese nombre de la Etapa";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 18);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(65, 18);
            label1.TabIndex = 8;
            label1.Text = "Nombre:";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnGraba);
            groupBox1.Controls.Add(BtnSale);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(819, 0);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(115, 613);
            groupBox1.TabIndex = 14;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // PqTEA
            // 
            PqTEA.Location = new Point(116, 47);
            PqTEA.Name = "PqTEA";
            PqTEA.Size = new Size(120, 26);
            PqTEA.TabIndex = 1;
            PqTEA.TextAlign = HorizontalAlignment.Right;
            PqTEA.KeyPress += NuTEA_KeyPress;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(10, 51);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(40, 18);
            label2.TabIndex = 17;
            label2.Text = "TEA:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(243, 47);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(37, 18);
            label3.TabIndex = 19;
            label3.Text = "ITF:";
            // 
            // PqITF
            // 
            PqITF.Location = new Point(280, 48);
            PqITF.Name = "PqITF";
            PqITF.Size = new Size(184, 26);
            PqITF.TabIndex = 2;
            PqITF.TextAlign = HorizontalAlignment.Right;
            // 
            // GrdManzana
            // 
            GrdManzana.Location = new Point(0, 85);
            GrdManzana.Margin = new Padding(0);
            GrdManzana.Name = "GrdManzana";
            GrdManzana.SettingMaster = null;
            GrdManzana.Size = new Size(815, 519);
            GrdManzana.TabIndex = 21;
            // 
            // FrmEtapaGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(934, 613);
            Controls.Add(GrdManzana);
            Controls.Add(label3);
            Controls.Add(PqITF);
            Controls.Add(label2);
            Controls.Add(PqTEA);
            Controls.Add(groupBox1);
            Controls.Add(NoEtapa);
            Controls.Add(label1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmEtapaGetById";
            Text = "Etapa";
            Load += FrmEtapaGetById_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnSale;
        private Button BtnGraba;
        private TextBox NoEtapa;
        private Label label1;
        private GroupBox groupBox1;
        private TextBox PqTEA;
        private Label label2;
        private Label label3;
        private TextBox PqITF;
        private Mozo.Control.MzGridMasterDetail GrdManzana;
    }
}
namespace Logistica.Credito.Manzana
{
    partial class FrmManzana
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
            groupBox1 = new GroupBox();
            BtnGraba = new Button();
            BtnSale = new Button();
            NoManzana = new TextBox();
            label1 = new Label();
            label2 = new Label();
            CoTipoManzana = new ComboBox();
            GrdLote = new Mozo.Control.MzGridMasterDetail();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnGraba);
            groupBox1.Controls.Add(BtnSale);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(761, 0);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(115, 459);
            groupBox1.TabIndex = 17;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnGraba
            // 
            BtnGraba.Location = new Point(8, 27);
            BtnGraba.Margin = new Padding(4);
            BtnGraba.Name = "BtnGraba";
            BtnGraba.Size = new Size(100, 30);
            BtnGraba.TabIndex = 12;
            BtnGraba.Text = "Grabar";
            BtnGraba.UseVisualStyleBackColor = true;
            BtnGraba.Click += BtnGraba_Click;
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.Location = new Point(8, 421);
            BtnSale.Margin = new Padding(4);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 13;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // NoManzana
            // 
            NoManzana.Location = new Point(98, 15);
            NoManzana.Margin = new Padding(4);
            NoManzana.MaxLength = 3;
            NoManzana.Name = "NoManzana";
            NoManzana.Size = new Size(120, 26);
            NoManzana.TabIndex = 0;
            NoManzana.Tag = "Ingrese el nombre de la Manzana";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(5, 18);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(75, 18);
            label1.TabIndex = 15;
            label1.Text = "Nombre:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(240, 14);
            label2.Margin = new Padding(5, 0, 5, 0);
            label2.Name = "label2";
            label2.Size = new Size(41, 18);
            label2.TabIndex = 20;
            label2.Text = "Tipo:";
            // 
            // CoTipoManzana
            // 
            CoTipoManzana.DropDownStyle = ComboBoxStyle.DropDownList;
            CoTipoManzana.FormattingEnabled = true;
            CoTipoManzana.Location = new Point(305, 14);
            CoTipoManzana.Margin = new Padding(5);
            CoTipoManzana.Name = "CoTipoManzana";
            CoTipoManzana.Size = new Size(160, 26);
            CoTipoManzana.TabIndex = 19;
            CoTipoManzana.Tag = "";
            // 
            // GrdLote
            // 
            GrdLote.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdLote.Location = new Point(0, 45);
            GrdLote.Margin = new Padding(0);
            GrdLote.Name = "GrdLote";
            GrdLote.SettingMaster = null;
            GrdLote.Size = new Size(757, 414);
            GrdLote.TabIndex = 21;
            // 
            // FrmManzana
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(876, 459);
            Controls.Add(GrdLote);
            Controls.Add(label2);
            Controls.Add(CoTipoManzana);
            Controls.Add(groupBox1);
            Controls.Add(NoManzana);
            Controls.Add(label1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmManzana";
            Text = "Manzana";
            Load += FrmManzanaGetById_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button BtnGraba;
        private Button BtnSale;
        private TextBox NoManzana;
        private Label label1;
        private Label label2;
        private ComboBox CoTipoManzana;
        private Mozo.Control.MzGridMasterDetail GrdLote;
    }
}
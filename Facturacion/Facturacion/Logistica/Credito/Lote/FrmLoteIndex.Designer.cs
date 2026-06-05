namespace Logistica.Credito.Lote
{
    partial class FrmLoteIndex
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
            BtnSale = new Button();
            BtnLoteBusca = new Button();
            groupBox2 = new GroupBox();
            label2 = new Label();
            CoManzana = new ComboBox();
            label1 = new Label();
            cc = new Label();
            CoEtapa = new ComboBox();
            CoProyecto = new ComboBox();
            GrdLote2 = new Mozo.Control.MzGridMasterDetail();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnSale);
            groupBox1.Controls.Add(BtnLoteBusca);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(810, 0);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(115, 443);
            groupBox1.TabIndex = 3;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnSale.Location = new Point(10, 406);
            BtnSale.Margin = new Padding(4);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 8;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // BtnLoteBusca
            // 
            BtnLoteBusca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnLoteBusca.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnLoteBusca.Location = new Point(10, 20);
            BtnLoteBusca.Margin = new Padding(4);
            BtnLoteBusca.Name = "BtnLoteBusca";
            BtnLoteBusca.Size = new Size(100, 30);
            BtnLoteBusca.TabIndex = 10;
            BtnLoteBusca.Text = "Busca";
            BtnLoteBusca.UseVisualStyleBackColor = true;
            BtnLoteBusca.Click += BtnLoteBusca_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(CoManzana);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(cc);
            groupBox2.Controls.Add(CoEtapa);
            groupBox2.Controls.Add(CoProyecto);
            groupBox2.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox2.Location = new Point(4, 4);
            groupBox2.Margin = new Padding(4);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(4);
            groupBox2.Size = new Size(796, 66);
            groupBox2.TabIndex = 4;
            groupBox2.TabStop = false;
            groupBox2.Text = "Busqueda";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(490, 30);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(72, 18);
            label2.TabIndex = 12;
            label2.Text = "Manzana:";
            // 
            // CoManzana
            // 
            CoManzana.DropDownStyle = ComboBoxStyle.DropDownList;
            CoManzana.FormattingEnabled = true;
            CoManzana.Location = new Point(570, 30);
            CoManzana.Margin = new Padding(4);
            CoManzana.Name = "CoManzana";
            CoManzana.Size = new Size(72, 26);
            CoManzana.TabIndex = 2;
            CoManzana.Tag = "Seleccione la Manzana";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(300, 30);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(50, 18);
            label1.TabIndex = 3;
            label1.Text = "Etapa:";
            // 
            // cc
            // 
            cc.AutoSize = true;
            cc.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cc.Location = new Point(10, 30);
            cc.Margin = new Padding(4, 0, 4, 0);
            cc.Name = "cc";
            cc.Size = new Size(70, 18);
            cc.TabIndex = 2;
            cc.Text = "Proyecto:";
            // 
            // CoEtapa
            // 
            CoEtapa.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEtapa.FormattingEnabled = true;
            CoEtapa.Location = new Point(350, 30);
            CoEtapa.Margin = new Padding(4);
            CoEtapa.Name = "CoEtapa";
            CoEtapa.Size = new Size(128, 26);
            CoEtapa.TabIndex = 1;
            CoEtapa.Tag = "Seleccione la Etapa";
            CoEtapa.SelectedIndexChanged += CoEtapa_SelectedIndexChanged;
            // 
            // CoProyecto
            // 
            CoProyecto.DropDownStyle = ComboBoxStyle.DropDownList;
            CoProyecto.FormattingEnabled = true;
            CoProyecto.Location = new Point(80, 30);
            CoProyecto.Margin = new Padding(4);
            CoProyecto.Name = "CoProyecto";
            CoProyecto.Size = new Size(209, 26);
            CoProyecto.TabIndex = 0;
            CoProyecto.Tag = "Seleccione el Proyecto";
            // 
            // GrdLote2
            // 
            GrdLote2.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdLote2.Location = new Point(4, 74);
            GrdLote2.Margin = new Padding(0);
            GrdLote2.Name = "GrdLote2";
            GrdLote2.SettingMaster = null;
            GrdLote2.Size = new Size(796, 366);
            GrdLote2.TabIndex = 5;
            // 
            // FrmLoteIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(925, 443);
            Controls.Add(GrdLote2);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmLoteIndex";
            Text = "Lotes";
            Load += FrmLoteIndex_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Button BtnSale;
        private GroupBox groupBox2;
        private Label cc;
        private ComboBox CoEtapa;
        private ComboBox CoProyecto;
        private Label label1;
        private Button BtnLoteBusca;
        private Label label2;
        private ComboBox CoManzana;
        private Mozo.Control.MzGridMasterDetail GrdLote2;
    }
}
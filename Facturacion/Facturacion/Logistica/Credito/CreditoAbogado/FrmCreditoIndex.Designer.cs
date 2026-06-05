namespace Logistica.Credito.CreditoAbogado
{
    partial class FrmCreditoIndex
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
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.CoModoPago = new System.Windows.Forms.ComboBox();
            this.label7 = new System.Windows.Forms.Label();
            this.CoLote = new System.Windows.Forms.ComboBox();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.CoManzana = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.cc = new System.Windows.Forms.Label();
            this.CoEtapa = new System.Windows.Forms.ComboBox();
            this.CoProyecto = new System.Windows.Forms.ComboBox();
            this.BtnCreditoBusca = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.BtnSale = new System.Windows.Forms.Button();
            this.GrdCredito = new Mozo.Control.MzGridMasterDetail();
            this.groupBox2.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBox2
            // 
            this.groupBox2.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.groupBox2.Controls.Add(this.CoModoPago);
            this.groupBox2.Controls.Add(this.label7);
            this.groupBox2.Controls.Add(this.CoLote);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.CoManzana);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Controls.Add(this.cc);
            this.groupBox2.Controls.Add(this.CoEtapa);
            this.groupBox2.Controls.Add(this.CoProyecto);
            this.groupBox2.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox2.Location = new System.Drawing.Point(0, 0);
            this.groupBox2.Margin = new System.Windows.Forms.Padding(5);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Padding = new System.Windows.Forms.Padding(5);
            this.groupBox2.Size = new System.Drawing.Size(1241, 74);
            this.groupBox2.TabIndex = 6;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Criterios de Busqueda";
            // 
            // CoModoPago
            // 
            this.CoModoPago.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CoModoPago.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.CoModoPago.FormattingEnabled = true;
            this.CoModoPago.Location = new System.Drawing.Point(813, 28);
            this.CoModoPago.Margin = new System.Windows.Forms.Padding(5);
            this.CoModoPago.Name = "CoModoPago";
            this.CoModoPago.Size = new System.Drawing.Size(150, 26);
            this.CoModoPago.TabIndex = 76;
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label7.Location = new System.Drawing.Point(754, 31);
            this.label7.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(49, 18);
            this.label7.TabIndex = 77;
            this.label7.Text = "Modo:";
            // 
            // CoLote
            // 
            this.CoLote.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CoLote.FormattingEnabled = true;
            this.CoLote.Location = new System.Drawing.Point(635, 30);
            this.CoLote.Margin = new System.Windows.Forms.Padding(4);
            this.CoLote.Name = "CoLote";
            this.CoLote.Size = new System.Drawing.Size(100, 26);
            this.CoLote.TabIndex = 62;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(585, 30);
            this.label3.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(48, 18);
            this.label3.TabIndex = 61;
            this.label3.Text = "Lote:";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label2.Location = new System.Drawing.Point(400, 30);
            this.label2.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 18);
            this.label2.TabIndex = 12;
            this.label2.Text = "Manzana:";
            // 
            // CoManzana
            // 
            this.CoManzana.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CoManzana.FormattingEnabled = true;
            this.CoManzana.Location = new System.Drawing.Point(475, 30);
            this.CoManzana.Margin = new System.Windows.Forms.Padding(5);
            this.CoManzana.Name = "CoManzana";
            this.CoManzana.Size = new System.Drawing.Size(100, 26);
            this.CoManzana.TabIndex = 11;
            this.CoManzana.Tag = "Seleccione la Manzana";
            this.CoManzana.SelectedIndexChanged += new System.EventHandler(this.CoManzana_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.label1.Location = new System.Drawing.Point(240, 30);
            this.label1.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(50, 18);
            this.label1.TabIndex = 3;
            this.label1.Text = "Etapa:";
            // 
            // cc
            // 
            this.cc.AutoSize = true;
            this.cc.Font = new System.Drawing.Font("Tahoma", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.cc.Location = new System.Drawing.Point(7, 30);
            this.cc.Margin = new System.Windows.Forms.Padding(5, 0, 5, 0);
            this.cc.Name = "cc";
            this.cc.Size = new System.Drawing.Size(70, 18);
            this.cc.TabIndex = 2;
            this.cc.Text = "Proyecto:";
            // 
            // CoEtapa
            // 
            this.CoEtapa.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CoEtapa.FormattingEnabled = true;
            this.CoEtapa.Location = new System.Drawing.Point(294, 30);
            this.CoEtapa.Margin = new System.Windows.Forms.Padding(5);
            this.CoEtapa.Name = "CoEtapa";
            this.CoEtapa.Size = new System.Drawing.Size(100, 26);
            this.CoEtapa.TabIndex = 1;
            this.CoEtapa.Tag = "Seleccione la Etapa";
            this.CoEtapa.SelectedIndexChanged += new System.EventHandler(this.CoEtapa_SelectedIndexChanged);
            // 
            // CoProyecto
            // 
            this.CoProyecto.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.CoProyecto.FormattingEnabled = true;
            this.CoProyecto.Location = new System.Drawing.Point(80, 30);
            this.CoProyecto.Margin = new System.Windows.Forms.Padding(5);
            this.CoProyecto.Name = "CoProyecto";
            this.CoProyecto.Size = new System.Drawing.Size(150, 26);
            this.CoProyecto.TabIndex = 0;
            this.CoProyecto.Tag = "Seleccione el Proyecto";
            // 
            // BtnCreditoBusca
            // 
            this.BtnCreditoBusca.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnCreditoBusca.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.BtnCreditoBusca.Location = new System.Drawing.Point(6, 23);
            this.BtnCreditoBusca.Margin = new System.Windows.Forms.Padding(0);
            this.BtnCreditoBusca.Name = "BtnCreditoBusca";
            this.BtnCreditoBusca.Size = new System.Drawing.Size(100, 30);
            this.BtnCreditoBusca.TabIndex = 73;
            this.BtnCreditoBusca.Text = "Busca";
            this.BtnCreditoBusca.UseVisualStyleBackColor = true;
            this.BtnCreditoBusca.Click += new System.EventHandler(this.BtnCreditoBusca_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.BtnSale);
            this.groupBox1.Controls.Add(this.BtnCreditoBusca);
            this.groupBox1.Dock = System.Windows.Forms.DockStyle.Right;
            this.groupBox1.Font = new System.Drawing.Font("Verdana", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.groupBox1.Location = new System.Drawing.Point(1251, 0);
            this.groupBox1.Margin = new System.Windows.Forms.Padding(5);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Padding = new System.Windows.Forms.Padding(5);
            this.groupBox1.Size = new System.Drawing.Size(115, 607);
            this.groupBox1.TabIndex = 5;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "Opciones";
            // 
            // BtnSale
            // 
            this.BtnSale.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.BtnSale.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.BtnSale.Location = new System.Drawing.Point(10, 567);
            this.BtnSale.Margin = new System.Windows.Forms.Padding(5);
            this.BtnSale.Name = "BtnSale";
            this.BtnSale.Size = new System.Drawing.Size(100, 30);
            this.BtnSale.TabIndex = 8;
            this.BtnSale.Text = "Salir";
            this.BtnSale.UseVisualStyleBackColor = true;
            this.BtnSale.Click += new System.EventHandler(this.BtnSale_Click);
            // 
            // GrdCredito
            // 
            this.GrdCredito.Location = new System.Drawing.Point(0, 79);
            this.GrdCredito.Margin = new System.Windows.Forms.Padding(0);
            this.GrdCredito.Name = "GrdCredito";
            this.GrdCredito.SettingMaster = null;
            this.GrdCredito.Size = new System.Drawing.Size(1241, 518);
            this.GrdCredito.TabIndex = 7;
            // 
            // FrmCreditoIndex
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 18F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1366, 607);
            this.Controls.Add(this.GrdCredito);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Font = new System.Drawing.Font("Verdana", 11.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "FrmCreditoIndex";
            this.Text = "Creditos";
            this.Load += new System.EventHandler(this.FrmCreditoIndex_Load);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private GroupBox groupBox2;
        private Label label2;
        private ComboBox CoManzana;
        private Label label1;
        private Label cc;
        private ComboBox CoEtapa;
        private ComboBox CoProyecto;
        private GroupBox groupBox1;
        private Button BtnSale;
        private ComboBox CoLote;
        private Label label3;
        private Button BtnCreditoBusca;
        private ComboBox CoModoPago;
        private Label label7;
        private Mozo.Control.MzGridMasterDetail GrdCredito;
    }
}
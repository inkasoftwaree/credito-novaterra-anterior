namespace Logistica.Credito.Lote
{
    partial class FrmLoteGetById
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
            label2 = new Label();
            label3 = new Label();
            NuLote = new TextBox();
            TxDescripcion = new TextBox();
            groupBox1 = new GroupBox();
            BtnLoteSale = new Button();
            BtnLoteGraba = new Button();
            BtnNuevo = new Button();
            label1 = new Label();
            CoManzana = new ComboBox();
            label4 = new Label();
            cc = new Label();
            CoEtapa = new ComboBox();
            CoProyecto = new ComboBox();
            SsCosto = new TextBox();
            label6 = new Label();
            NuAreaTechada = new TextBox();
            label11 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(13, 114);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(41, 18);
            label2.TabIndex = 2;
            label2.Text = "Lote:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(13, 158);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(85, 18);
            label3.TabIndex = 3;
            label3.Text = "Descripción:";
            // 
            // NuLote
            // 
            NuLote.Location = new Point(137, 114);
            NuLote.Margin = new Padding(4);
            NuLote.Name = "NuLote";
            NuLote.Size = new Size(120, 26);
            NuLote.TabIndex = 3;
            NuLote.Tag = "";
            NuLote.TextAlign = HorizontalAlignment.Right;
            // 
            // TxDescripcion
            // 
            TxDescripcion.Location = new Point(137, 158);
            TxDescripcion.Margin = new Padding(4);
            TxDescripcion.MaxLength = 400;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(350, 52);
            TxDescripcion.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnLoteSale);
            groupBox1.Controls.Add(BtnLoteGraba);
            groupBox1.Controls.Add(BtnNuevo);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(501, 0);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(115, 218);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnLoteSale
            // 
            BtnLoteSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnLoteSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnLoteSale.Location = new Point(7, 180);
            BtnLoteSale.Margin = new Padding(4);
            BtnLoteSale.Name = "BtnLoteSale";
            BtnLoteSale.Size = new Size(100, 30);
            BtnLoteSale.TabIndex = 9;
            BtnLoteSale.Text = "Salir";
            BtnLoteSale.UseVisualStyleBackColor = true;
            BtnLoteSale.Click += BtnLoteSale_Click;
            // 
            // BtnLoteGraba
            // 
            BtnLoteGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnLoteGraba.Location = new Point(8, 24);
            BtnLoteGraba.Margin = new Padding(4);
            BtnLoteGraba.Name = "BtnLoteGraba";
            BtnLoteGraba.Size = new Size(100, 30);
            BtnLoteGraba.TabIndex = 8;
            BtnLoteGraba.Text = "Grabar";
            BtnLoteGraba.UseVisualStyleBackColor = true;
            BtnLoteGraba.Click += BtnLoteGraba_Click;
            // 
            // BtnNuevo
            // 
            BtnNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnNuevo.Location = new Point(-130, 26);
            BtnNuevo.Margin = new Padding(4);
            BtnNuevo.Name = "BtnNuevo";
            BtnNuevo.Size = new Size(96, 28);
            BtnNuevo.TabIndex = 2;
            BtnNuevo.Text = "Nuevo";
            BtnNuevo.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(285, 45);
            label1.Margin = new Padding(5, 0, 5, 0);
            label1.Name = "label1";
            label1.Size = new Size(72, 18);
            label1.TabIndex = 18;
            label1.Text = "Manzana:";
            // 
            // CoManzana
            // 
            CoManzana.DropDownStyle = ComboBoxStyle.DropDownList;
            CoManzana.FormattingEnabled = true;
            CoManzana.Location = new Point(367, 45);
            CoManzana.Margin = new Padding(5);
            CoManzana.Name = "CoManzana";
            CoManzana.Size = new Size(120, 26);
            CoManzana.TabIndex = 2;
            CoManzana.Tag = "";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(13, 45);
            label4.Margin = new Padding(5, 0, 5, 0);
            label4.Name = "label4";
            label4.Size = new Size(50, 18);
            label4.TabIndex = 16;
            label4.Text = "Etapa:";
            // 
            // cc
            // 
            cc.AutoSize = true;
            cc.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cc.Location = new Point(10, 9);
            cc.Margin = new Padding(5, 0, 5, 0);
            cc.Name = "cc";
            cc.Size = new Size(70, 18);
            cc.TabIndex = 15;
            cc.Text = "Proyecto:";
            // 
            // CoEtapa
            // 
            CoEtapa.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEtapa.FormattingEnabled = true;
            CoEtapa.Location = new Point(137, 45);
            CoEtapa.Margin = new Padding(5);
            CoEtapa.Name = "CoEtapa";
            CoEtapa.Size = new Size(120, 26);
            CoEtapa.TabIndex = 1;
            CoEtapa.Tag = "";
            CoEtapa.SelectedIndexChanged += CoEtapa_SelectedIndexChanged;
            // 
            // CoProyecto
            // 
            CoProyecto.DropDownStyle = ComboBoxStyle.DropDownList;
            CoProyecto.FormattingEnabled = true;
            CoProyecto.Location = new Point(137, 9);
            CoProyecto.Margin = new Padding(5);
            CoProyecto.Name = "CoProyecto";
            CoProyecto.Size = new Size(350, 26);
            CoProyecto.TabIndex = 0;
            // 
            // SsCosto
            // 
            SsCosto.Location = new Point(367, 114);
            SsCosto.Margin = new Padding(4);
            SsCosto.Name = "SsCosto";
            SsCosto.Size = new Size(120, 26);
            SsCosto.TabIndex = 5;
            SsCosto.Tag = "";
            SsCosto.TextAlign = HorizontalAlignment.Right;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label6.Location = new Point(265, 114);
            label6.Margin = new Padding(4, 0, 4, 0);
            label6.Name = "label6";
            label6.Size = new Size(94, 18);
            label6.TabIndex = 21;
            label6.Text = "Precio Venta:";
            // 
            // NuAreaTechada
            // 
            NuAreaTechada.Location = new Point(137, 80);
            NuAreaTechada.Margin = new Padding(4);
            NuAreaTechada.Name = "NuAreaTechada";
            NuAreaTechada.Size = new Size(120, 26);
            NuAreaTechada.TabIndex = 30;
            NuAreaTechada.Tag = "";
            NuAreaTechada.TextAlign = HorizontalAlignment.Right;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label11.Location = new Point(13, 80);
            label11.Margin = new Padding(4, 0, 4, 0);
            label11.Name = "label11";
            label11.Size = new Size(116, 18);
            label11.TabIndex = 31;
            label11.Text = "Area Construida:";
            // 
            // FrmLoteGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(616, 218);
            Controls.Add(NuAreaTechada);
            Controls.Add(label11);
            Controls.Add(SsCosto);
            Controls.Add(label6);
            Controls.Add(label1);
            Controls.Add(CoManzana);
            Controls.Add(label4);
            Controls.Add(cc);
            Controls.Add(CoEtapa);
            Controls.Add(CoProyecto);
            Controls.Add(groupBox1);
            Controls.Add(TxDescripcion);
            Controls.Add(NuLote);
            Controls.Add(label3);
            Controls.Add(label2);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmLoteGetById";
            Text = "Lote";
            Load += FrmLoteGetById_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private ComboBox CoManzana;
        private Label label2;
        private Label label3;
        private TextBox NuLote;
        private TextBox TxDescripcion;
        private GroupBox groupBox1;
        private Button BtnLoteSale;
        private Button BtnLoteGraba;
        private Button BtnSale;
        private Button BtnNuevo;
        private Label label4;
        private Label cc;
        private ComboBox CoEtapa;
        private ComboBox CoProyecto;
        private TextBox SsCosto;
        private Label label6;
        private TextBox NuAreaTechada;
        private Label label11;
    }
}
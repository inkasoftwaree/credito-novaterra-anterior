namespace Logistica.Inventario.Articulo
{
    partial class FrmArticuloIndex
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
            GrdArticulo = new Mozo.Control.MzGrid();
            groupBox2 = new GroupBox();
            CoClase = new ComboBox();
            label5 = new Label();
            CoFamilia = new ComboBox();
            CoEstReg = new ComboBox();
            label3 = new Label();
            label4 = new Label();
            CoSegmentoGrupo = new ComboBox();
            d = new Label();
            CoSegmento = new ComboBox();
            label2 = new Label();
            label1 = new Label();
            NoInputSearch = new TextBox();
            groupBox1 = new GroupBox();
            BtnArticuloSale = new Button();
            BtnArticuloBusca = new Button();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // GrdArticulo
            // 
            GrdArticulo.Location = new Point(0, 132);
            GrdArticulo.Margin = new Padding(0);
            GrdArticulo.Name = "GrdArticulo";
            GrdArticulo.Size = new Size(1134, 390);
            GrdArticulo.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(CoClase);
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(CoFamilia);
            groupBox2.Controls.Add(CoEstReg);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(label4);
            groupBox2.Controls.Add(CoSegmentoGrupo);
            groupBox2.Controls.Add(d);
            groupBox2.Controls.Add(CoSegmento);
            groupBox2.Controls.Add(label2);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(NoInputSearch);
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1134, 129);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Criterios de Busqueda";
            // 
            // CoClase
            // 
            CoClase.DropDownStyle = ComboBoxStyle.DropDownList;
            CoClase.FormattingEnabled = true;
            CoClase.Location = new Point(627, 57);
            CoClase.Name = "CoClase";
            CoClase.Size = new Size(490, 26);
            CoClase.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label5.Location = new Point(574, 57);
            label5.Name = "label5";
            label5.Size = new Size(47, 18);
            label5.TabIndex = 11;
            label5.Text = "Clase:";
            // 
            // CoFamilia
            // 
            CoFamilia.DropDownStyle = ComboBoxStyle.DropDownList;
            CoFamilia.FormattingEnabled = true;
            CoFamilia.Location = new Point(76, 57);
            CoFamilia.Name = "CoFamilia";
            CoFamilia.Size = new Size(490, 26);
            CoFamilia.TabIndex = 8;
            CoFamilia.SelectedIndexChanged += CoFamilia_SelectedIndexChanged;
            // 
            // CoEstReg
            // 
            CoEstReg.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstReg.FormattingEnabled = true;
            CoEstReg.Location = new Point(318, 91);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(100, 26);
            CoEstReg.TabIndex = 6;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(255, 91);
            label3.Name = "label3";
            label3.Size = new Size(57, 18);
            label3.TabIndex = 7;
            label3.Text = "Estado:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label4.Location = new Point(6, 55);
            label4.Name = "label4";
            label4.Size = new Size(56, 18);
            label4.TabIndex = 9;
            label4.Text = "Familia:";
            // 
            // CoSegmentoGrupo
            // 
            CoSegmentoGrupo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoSegmentoGrupo.FormattingEnabled = true;
            CoSegmentoGrupo.Location = new Point(76, 25);
            CoSegmentoGrupo.Name = "CoSegmentoGrupo";
            CoSegmentoGrupo.Size = new Size(300, 26);
            CoSegmentoGrupo.TabIndex = 1;
            CoSegmentoGrupo.SelectedIndexChanged += CoSegmentoGrupo_SelectedIndexChanged;
            // 
            // d
            // 
            d.AutoSize = true;
            d.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            d.Location = new Point(6, 22);
            d.Name = "d";
            d.Size = new Size(52, 18);
            d.TabIndex = 0;
            d.Text = "Grupo:";
            // 
            // CoSegmento
            // 
            CoSegmento.DropDownStyle = ComboBoxStyle.DropDownList;
            CoSegmento.FormattingEnabled = true;
            CoSegmento.Location = new Point(467, 26);
            CoSegmento.Name = "CoSegmento";
            CoSegmento.Size = new Size(650, 26);
            CoSegmento.TabIndex = 2;
            CoSegmento.SelectedIndexChanged += CoSegmento_SelectedIndexChanged;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(6, 91);
            label2.Name = "label2";
            label2.Size = new Size(57, 18);
            label2.TabIndex = 5;
            label2.Text = "Buscar:";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(382, 25);
            label1.Name = "label1";
            label1.Size = new Size(79, 18);
            label1.TabIndex = 3;
            label1.Text = "Segmento:";
            // 
            // NoInputSearch
            // 
            NoInputSearch.Location = new Point(76, 91);
            NoInputSearch.Name = "NoInputSearch";
            NoInputSearch.Size = new Size(163, 26);
            NoInputSearch.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnArticuloSale);
            groupBox1.Controls.Add(BtnArticuloBusca);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(1147, 0);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(115, 525);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnArticuloSale
            // 
            BtnArticuloSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnArticuloSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnArticuloSale.Location = new Point(10, 485);
            BtnArticuloSale.Margin = new Padding(5);
            BtnArticuloSale.Name = "BtnArticuloSale";
            BtnArticuloSale.Size = new Size(100, 30);
            BtnArticuloSale.TabIndex = 8;
            BtnArticuloSale.Text = "Salir";
            BtnArticuloSale.UseVisualStyleBackColor = true;
            BtnArticuloSale.Click += BtnArticuloSale_Click;
            // 
            // BtnArticuloBusca
            // 
            BtnArticuloBusca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnArticuloBusca.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnArticuloBusca.Location = new Point(10, 22);
            BtnArticuloBusca.Margin = new Padding(0);
            BtnArticuloBusca.Name = "BtnArticuloBusca";
            BtnArticuloBusca.Size = new Size(100, 30);
            BtnArticuloBusca.TabIndex = 73;
            BtnArticuloBusca.Text = "Busca";
            BtnArticuloBusca.UseVisualStyleBackColor = true;
            BtnArticuloBusca.Click += BtnArticuloBusca_Click;
            // 
            // FrmArticuloIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1262, 525);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(GrdArticulo);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmArticuloIndex";
            Text = "Mantenimiento de Productos";
            Load += FrmArticuloIndex_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Mozo.Control.MzGrid GrdArticulo;
        private GroupBox groupBox2;
        private Label label3;
        private ComboBox CoEstReg;
        private ComboBox CoSegmentoGrupo;
        private Label d;
        private ComboBox CoSegmento;
        private Label label2;
        private Label label1;
        private TextBox NoInputSearch;
        private GroupBox groupBox1;
        private Button BtnArticuloSale;
        private Button BtnArticuloBusca;
        private ComboBox CoClase;
        private Label label5;
        private ComboBox CoFamilia;
        private Label label4;
    }
}
namespace Logistica.Inventario.Familia
{
    partial class FrmFamiliaIndex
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
            GrdFamilia = new Mozo.Control.MzGrid();
            BtnArticuloSale = new Button();
            BtnArticuloBusca = new Button();
            label1 = new Label();
            CoSegmento = new ComboBox();
            d = new Label();
            CoSegmentoGrupo = new ComboBox();
            label3 = new Label();
            CoEstReg = new ComboBox();
            groupBox2 = new GroupBox();
            groupBox1 = new GroupBox();
            groupBox2.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // GrdFamilia
            // 
            GrdFamilia.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdFamilia.Location = new Point(0, 90);
            GrdFamilia.Margin = new Padding(0);
            GrdFamilia.Name = "GrdFamilia";
            GrdFamilia.Size = new Size(780, 435);
            GrdFamilia.TabIndex = 0;
            // 
            // BtnArticuloSale
            // 
            BtnArticuloSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnArticuloSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnArticuloSale.Location = new Point(10, 490);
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
            BtnArticuloBusca.Location = new Point(10, 30);
            BtnArticuloBusca.Margin = new Padding(0);
            BtnArticuloBusca.Name = "BtnArticuloBusca";
            BtnArticuloBusca.Size = new Size(100, 30);
            BtnArticuloBusca.TabIndex = 73;
            BtnArticuloBusca.Text = "Busca";
            BtnArticuloBusca.UseVisualStyleBackColor = true;
            BtnArticuloBusca.Click += BtnArticuloBusca_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(10, 60);
            label1.Name = "label1";
            label1.Size = new Size(79, 18);
            label1.TabIndex = 3;
            label1.Text = "Segmento:";
            // 
            // CoSegmento
            // 
            CoSegmento.DropDownStyle = ComboBoxStyle.DropDownList;
            CoSegmento.FormattingEnabled = true;
            CoSegmento.Location = new Point(90, 60);
            CoSegmento.Name = "CoSegmento";
            CoSegmento.Size = new Size(500, 26);
            CoSegmento.TabIndex = 2;
            // 
            // d
            // 
            d.AutoSize = true;
            d.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            d.Location = new Point(10, 30);
            d.Name = "d";
            d.Size = new Size(52, 18);
            d.TabIndex = 0;
            d.Text = "Grupo:";
            // 
            // CoSegmentoGrupo
            // 
            CoSegmentoGrupo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoSegmentoGrupo.FormattingEnabled = true;
            CoSegmentoGrupo.Location = new Point(90, 30);
            CoSegmentoGrupo.Name = "CoSegmentoGrupo";
            CoSegmentoGrupo.Size = new Size(300, 26);
            CoSegmentoGrupo.TabIndex = 1;
            CoSegmentoGrupo.SelectedIndexChanged += CoSegmentoGrupo_SelectedIndexChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(600, 20);
            label3.Name = "label3";
            label3.Size = new Size(57, 18);
            label3.TabIndex = 7;
            label3.Text = "Estado:";
            // 
            // CoEstReg
            // 
            CoEstReg.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstReg.FormattingEnabled = true;
            CoEstReg.Location = new Point(660, 20);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(100, 26);
            CoEstReg.TabIndex = 6;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(CoEstReg);
            groupBox2.Controls.Add(label3);
            groupBox2.Controls.Add(CoSegmentoGrupo);
            groupBox2.Controls.Add(d);
            groupBox2.Controls.Add(CoSegmento);
            groupBox2.Controls.Add(label1);
            groupBox2.Location = new Point(0, 0);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(780, 90);
            groupBox2.TabIndex = 9;
            groupBox2.TabStop = false;
            groupBox2.Text = "Criterios de Busqueda";
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnArticuloSale);
            groupBox1.Controls.Add(BtnArticuloBusca);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(790, 0);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(115, 525);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // FrmFamiliaIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(905, 525);
            Controls.Add(groupBox1);
            Controls.Add(groupBox2);
            Controls.Add(GrdFamilia);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmFamiliaIndex";
            Text = "Clasificación de Productos";
            Load += FrmArticuloIndex_Load;
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Mozo.Control.MzGrid GrdFamilia;
        private Button BtnArticuloSale;
        private Button BtnArticuloBusca;
        private Label label1;
        private ComboBox CoSegmento;
        private Label d;
        private ComboBox CoSegmentoGrupo;
        private Label label3;
        private ComboBox CoEstReg;
        private GroupBox groupBox2;
        private Mozo.Control.MzGrid mzGrid1;
        private Mozo.Control.MzGrid mzGrid2;
        private GroupBox groupBox1;
    }
}
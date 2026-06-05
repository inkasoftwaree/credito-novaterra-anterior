namespace Logistica.Inventario.Marca
{
    partial class FrmMarcaIndex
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
            GrdMarca = new Mozo.Control.MzGrid();
            groupBox1 = new GroupBox();
            BtnMarcaSale = new Button();
            BtnMarcaBusca = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // GrdMarca
            // 
            GrdMarca.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdMarca.Location = new Point(0, 0);
            GrdMarca.Margin = new Padding(0);
            GrdMarca.Name = "GrdMarca";
            GrdMarca.Size = new Size(689, 468);
            GrdMarca.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnMarcaSale);
            groupBox1.Controls.Add(BtnMarcaBusca);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(698, 0);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(115, 471);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnMarcaSale
            // 
            BtnMarcaSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnMarcaSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnMarcaSale.Location = new Point(10, 431);
            BtnMarcaSale.Margin = new Padding(5);
            BtnMarcaSale.Name = "BtnMarcaSale";
            BtnMarcaSale.Size = new Size(100, 30);
            BtnMarcaSale.TabIndex = 8;
            BtnMarcaSale.Text = "Salir";
            BtnMarcaSale.UseVisualStyleBackColor = true;
            BtnMarcaSale.Click += BtnArticuloSale_Click;
            // 
            // BtnMarcaBusca
            // 
            BtnMarcaBusca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnMarcaBusca.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnMarcaBusca.Location = new Point(10, 22);
            BtnMarcaBusca.Margin = new Padding(0);
            BtnMarcaBusca.Name = "BtnMarcaBusca";
            BtnMarcaBusca.Size = new Size(100, 30);
            BtnMarcaBusca.TabIndex = 73;
            BtnMarcaBusca.Text = "Busca";
            BtnMarcaBusca.UseVisualStyleBackColor = true;
            BtnMarcaBusca.Click += BtnArticuloBusca_Click;
            // 
            // FrmMarcaIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(813, 471);
            Controls.Add(groupBox1);
            Controls.Add(GrdMarca);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmMarcaIndex";
            Text = "Mantenimiento de Marcas";
            Load += FrmMarcaIndex_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Mozo.Control.MzGrid GrdMarca;
        private GroupBox groupBox1;
        private Button BtnMarcaSale;
        private Button BtnMarcaBusca;
    }
}
namespace Logistica.Inventario.Almacen
{
    partial class FrmAlmacenIndex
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
            GrdAlmacen = new Mozo.Control.MzGrid();
            groupBox1 = new GroupBox();
            BtnAlmacenSale = new Button();
            BtnAlmacenBusca = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // GrdAlmacen
            // 
            GrdAlmacen.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdAlmacen.Location = new Point(0, 0);
            GrdAlmacen.Margin = new Padding(0);
            GrdAlmacen.Name = "GrdAlmacen";
            GrdAlmacen.Size = new Size(689, 468);
            GrdAlmacen.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnAlmacenSale);
            groupBox1.Controls.Add(BtnAlmacenBusca);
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
            // BtnAlmacenSale
            // 
            BtnAlmacenSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnAlmacenSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnAlmacenSale.Location = new Point(10, 431);
            BtnAlmacenSale.Margin = new Padding(5);
            BtnAlmacenSale.Name = "BtnAlmacenSale";
            BtnAlmacenSale.Size = new Size(100, 30);
            BtnAlmacenSale.TabIndex = 8;
            BtnAlmacenSale.Text = "Salir";
            BtnAlmacenSale.UseVisualStyleBackColor = true;
            BtnAlmacenSale.Click += BtnArticuloSale_Click;
            // 
            // BtnAlmacenBusca
            // 
            BtnAlmacenBusca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnAlmacenBusca.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnAlmacenBusca.Location = new Point(10, 22);
            BtnAlmacenBusca.Margin = new Padding(0);
            BtnAlmacenBusca.Name = "BtnAlmacenBusca";
            BtnAlmacenBusca.Size = new Size(100, 30);
            BtnAlmacenBusca.TabIndex = 73;
            BtnAlmacenBusca.Text = "Busca";
            BtnAlmacenBusca.UseVisualStyleBackColor = true;
            BtnAlmacenBusca.Click += BtnArticuloBusca_Click;
            // 
            // FrmAlmacenIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(813, 471);
            Controls.Add(groupBox1);
            Controls.Add(GrdAlmacen);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmAlmacenIndex";
            Text = "Mantenimiento de Almacenes";
            Load += FrmMarcaIndex_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Mozo.Control.MzGrid GrdAlmacen;
        private GroupBox groupBox1;
        private Button BtnAlmacenSale;
        private Button BtnAlmacenBusca;
    }
}
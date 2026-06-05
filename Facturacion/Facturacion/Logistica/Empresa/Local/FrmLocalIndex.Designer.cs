namespace Logistica.Empresa.Local
{
    partial class FrmLocalIndex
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
            GrdLocal = new Mozo.Control.MzGrid();
            groupBox1 = new GroupBox();
            BtnLocalSale = new Button();
            BtnLocalBusca = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // GrdLocal
            // 
            GrdLocal.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdLocal.Location = new Point(0, 0);
            GrdLocal.Margin = new Padding(0);
            GrdLocal.Name = "GrdLocal";
            GrdLocal.Size = new Size(689, 468);
            GrdLocal.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnLocalSale);
            groupBox1.Controls.Add(BtnLocalBusca);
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
            // BtnLocalSale
            // 
            BtnLocalSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnLocalSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnLocalSale.Location = new Point(10, 431);
            BtnLocalSale.Margin = new Padding(5);
            BtnLocalSale.Name = "BtnLocalSale";
            BtnLocalSale.Size = new Size(100, 30);
            BtnLocalSale.TabIndex = 8;
            BtnLocalSale.Text = "Salir";
            BtnLocalSale.UseVisualStyleBackColor = true;
            BtnLocalSale.Click += BtnArticuloSale_Click;
            // 
            // BtnLocalBusca
            // 
            BtnLocalBusca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnLocalBusca.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnLocalBusca.Location = new Point(10, 22);
            BtnLocalBusca.Margin = new Padding(0);
            BtnLocalBusca.Name = "BtnLocalBusca";
            BtnLocalBusca.Size = new Size(100, 30);
            BtnLocalBusca.TabIndex = 73;
            BtnLocalBusca.Text = "Busca";
            BtnLocalBusca.UseVisualStyleBackColor = true;
            BtnLocalBusca.Click += BtnArticuloBusca_Click;
            // 
            // FrmLocalIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(813, 471);
            Controls.Add(groupBox1);
            Controls.Add(GrdLocal);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmLocalIndex";
            Text = "Mantenimiento de Locales";
            Load += FrmMarcaIndex_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Mozo.Control.MzGrid GrdLocal;
        private GroupBox groupBox1;
        private Button BtnLocalSale;
        private Button BtnLocalBusca;
    }
}
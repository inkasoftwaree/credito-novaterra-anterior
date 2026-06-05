namespace Logistica.Credito.Bono
{
    partial class FrmBonoIndex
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
            GrdBono = new Mozo.Control.MzGrid();
            groupBox1 = new GroupBox();
            BtnSale = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // GrdBono
            // 
            GrdBono.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdBono.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            GrdBono.Location = new Point(0, 0);
            GrdBono.Margin = new Padding(2, 1, 2, 1);
            GrdBono.Name = "GrdBono";
            GrdBono.Size = new Size(757, 439);
            GrdBono.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnSale);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(763, 0);
            groupBox1.Margin = new Padding(5, 5, 5, 5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5, 5, 5, 5);
            groupBox1.Size = new Size(115, 439);
            groupBox1.TabIndex = 4;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";       
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.Location = new Point(5, 399);
            BtnSale.Margin = new Padding(5, 5, 5, 5);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 8;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // FrmBonoIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(878, 439);
            Controls.Add(groupBox1);
            Controls.Add(GrdBono);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4, 4, 4, 4);
            Name = "FrmBonoIndex";
            Text = "Bonos";
            Load += FrmBonoIndex_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Mozo.Control.MzGrid GrdBono;
        private GroupBox groupBox1;
        private Button BtnSale;
    }
}
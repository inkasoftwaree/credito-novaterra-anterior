namespace Logistica.Inventario.Articulo.Control
{
    partial class FrmArticuloSearch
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
            SuspendLayout();
            // 
            // GrdArticulo
            // 
            GrdArticulo.Dock = DockStyle.Fill;
            GrdArticulo.Location = new Point(0, 0);
            GrdArticulo.Margin = new Padding(0);
            GrdArticulo.Name = "GrdArticulo";
            GrdArticulo.Size = new Size(538, 328);
            GrdArticulo.TabIndex = 0;
            // 
            // FrmArticuloSearch
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(538, 328);
            Controls.Add(GrdArticulo);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmArticuloSearch";
            Text = "Buscar Productos";
            Load += FrmArticuloSearch_Load;
            ResumeLayout(false);
        }

        #endregion

        private Mozo.Control.MzGrid GrdArticulo;
    }
}
namespace Mozo.Control.Search
{
    partial class FrmBusca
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
            Grd = new MzGrid();
            SuspendLayout();
            // 
            // Grd
            // 
            Grd.Dock = DockStyle.Fill;
            Grd.Location = new Point(0, 0);
            Grd.Margin = new Padding(0);
            Grd.Name = "Grd";
            Grd.Size = new Size(500, 300);
            Grd.TabIndex = 0;
            // 
            // FrmBusca
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 300);
            ControlBox = false;
            Controls.Add(Grd);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.None;
            Margin = new Padding(4);
            Name = "FrmBusca";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "FrmBusca";
            ResumeLayout(false);
        }

        #endregion

        private MzGrid Grd;
    }
}
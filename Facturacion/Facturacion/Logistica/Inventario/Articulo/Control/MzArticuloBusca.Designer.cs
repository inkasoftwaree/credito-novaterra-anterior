namespace Logistica.Inventario.Articulo.Control
{
    partial class MzArticuloBusca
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

        #region Component Designer generated code

        /// <summary> 
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            BtnArticuloBusca = new Button();
            CoArticulo = new TextBox();
            SuspendLayout();
            // 
            // BtnArticuloBusca
            // 
            BtnArticuloBusca.BackgroundImageLayout = ImageLayout.Center;
            BtnArticuloBusca.Dock = DockStyle.Right;
            BtnArticuloBusca.Image = Properties.Resources.Search;
            BtnArticuloBusca.Location = new Point(330, 0);
            BtnArticuloBusca.Name = "BtnArticuloBusca";
            BtnArticuloBusca.Size = new Size(26, 26);
            BtnArticuloBusca.TabIndex = 27;
            BtnArticuloBusca.UseVisualStyleBackColor = true;
            BtnArticuloBusca.Click += BtnArticuloBusca_Click;
            // 
            // CoArticulo
            // 
            CoArticulo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CoArticulo.Location = new Point(0, 0);
            CoArticulo.Name = "CoArticulo";
            CoArticulo.ReadOnly = true;
            CoArticulo.Size = new Size(324, 26);
            CoArticulo.TabIndex = 26;
            CoArticulo.Tag = "";          
            // 
            // ArticuloBusca
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            Controls.Add(BtnArticuloBusca);
            Controls.Add(CoArticulo);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Name = "MzArticuloBusca";
            Size = new Size(356, 26);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnArticuloBusca;
        private TextBox CoArticulo;
    }
}

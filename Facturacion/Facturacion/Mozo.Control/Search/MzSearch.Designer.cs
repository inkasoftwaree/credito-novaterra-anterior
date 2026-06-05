namespace Mozo.Control.Search
{
    partial class MzSearch
    {
        /// <summary> 
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de componentes

        /// <summary> 
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            BtnSearch = new Button();
            CoEntidad = new TextBox();
            SuspendLayout();
            // 
            // BtnSearch
            // 
            BtnSearch.BackgroundImageLayout = ImageLayout.Center;
            BtnSearch.Dock = DockStyle.Right;
            BtnSearch.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnSearch.Image = Properties.Resources.SearchSmall;
            BtnSearch.Location = new Point(310, 0);
            BtnSearch.Margin = new Padding(4);
            BtnSearch.Name = "BtnSearch";
            BtnSearch.Size = new Size(26, 26);
            BtnSearch.TabIndex = 29;
            BtnSearch.UseVisualStyleBackColor = true;
            BtnSearch.Click += BtnSearch_Click;
            // 
            // CoEntidad
            // 
            CoEntidad.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CoEntidad.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            CoEntidad.Location = new Point(0, 0);
            CoEntidad.Margin = new Padding(4);
            CoEntidad.Name = "CoEntidad";
            CoEntidad.ReadOnly = true;
            CoEntidad.Size = new Size(310, 26);
            CoEntidad.TabIndex = 28;
            CoEntidad.Tag = "";
            // 
            // MzSearch
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(BtnSearch);
            Controls.Add(CoEntidad);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "MzSearch";
            Size = new Size(336, 26);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnSearch;
        private TextBox CoEntidad;
    }
}

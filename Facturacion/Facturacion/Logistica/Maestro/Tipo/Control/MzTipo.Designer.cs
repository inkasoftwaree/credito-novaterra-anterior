namespace Logistica.Maestro.Tipo.Control
{
    partial class MzTipo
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
            Cbo = new ComboBox();
            BtnTipoNuevo = new Button();
            SuspendLayout();
            // 
            // Cbo
            // 
            Cbo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Cbo.DropDownStyle = ComboBoxStyle.DropDownList;
            Cbo.FormattingEnabled = true;
            Cbo.Location = new Point(0, 0);
            Cbo.Margin = new Padding(4);
            Cbo.Name = "Cbo";
            Cbo.Size = new Size(310, 26);
            Cbo.TabIndex = 17;
            // 
            // BtnTipoNuevo
            // 
            BtnTipoNuevo.BackgroundImageLayout = ImageLayout.Center;
            BtnTipoNuevo.Dock = DockStyle.Right;
            BtnTipoNuevo.Image = Properties.Resources.New;
            BtnTipoNuevo.Location = new Point(310, 0);
            BtnTipoNuevo.Name = "BtnTipoNuevo";
            BtnTipoNuevo.Size = new Size(26, 26);
            BtnTipoNuevo.TabIndex = 28;
            BtnTipoNuevo.UseVisualStyleBackColor = true;
            BtnTipoNuevo.Click += BtnTipoNuevo_Click;
            // 
            // MzTipo
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(BtnTipoNuevo);
            Controls.Add(Cbo);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "MzTipo";
            Size = new Size(336, 26);
            ResumeLayout(false);
        }

        #endregion

        private ComboBox Cbo;
        private Button BtnTipoNuevo;
    }
}

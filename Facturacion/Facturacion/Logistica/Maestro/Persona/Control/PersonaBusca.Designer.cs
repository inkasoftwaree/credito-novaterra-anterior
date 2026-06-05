namespace Logistica.Maestro.Persona.Control
{
    partial class PersonaBusca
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
            BtnEntidadBusca = new Button();
            CoPersona = new TextBox();
            SuspendLayout();
            // 
            // BtnEntidadBusca
            // 
            BtnEntidadBusca.BackgroundImageLayout = ImageLayout.Center;
            BtnEntidadBusca.Dock = DockStyle.Right;
            BtnEntidadBusca.Image = Properties.Resources.Search;
            BtnEntidadBusca.Location = new Point(330, 0);
            BtnEntidadBusca.Name = "BtnEntidadBusca";
            BtnEntidadBusca.Size = new Size(26, 26);
            BtnEntidadBusca.TabIndex = 27;
            BtnEntidadBusca.UseVisualStyleBackColor = true;
            BtnEntidadBusca.Click += BtnEntidadBusca_Click;
            // 
            // CoPersona
            // 
            CoPersona.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            CoPersona.Location = new Point(0, 0);
            CoPersona.Name = "CoPersona";
            CoPersona.ReadOnly = true;
            CoPersona.Size = new Size(324, 26);
            CoPersona.TabIndex = 26;
            CoPersona.Tag = "";
            CoPersona.TextChanged += CoPersona_TextChanged;
            // 
            // PersonaBusca
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            Controls.Add(BtnEntidadBusca);
            Controls.Add(CoPersona);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Name = "PersonaBusca";
            Size = new Size(356, 26);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnEntidadBusca;
        private TextBox CoPersona;
    }
}

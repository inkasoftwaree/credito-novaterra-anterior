namespace Logistica.Seguridad.Perfil
{
    partial class FrmPerfilIndex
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
            groupBox1 = new GroupBox();
            BtnPerfilSale = new Button();
            BtnPerfilBusca = new Button();
            Criterio = new GroupBox();
            label1 = new Label();
            CoModulo = new ComboBox();
            GrdPerfil = new Mozo.Control.MzGrid();
            groupBox1.SuspendLayout();
            Criterio.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnPerfilSale);
            groupBox1.Controls.Add(BtnPerfilBusca);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(576, 0);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(115, 411);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnPerfilSale
            // 
            BtnPerfilSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnPerfilSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnPerfilSale.Location = new Point(7, 371);
            BtnPerfilSale.Margin = new Padding(5);
            BtnPerfilSale.Name = "BtnPerfilSale";
            BtnPerfilSale.Size = new Size(100, 30);
            BtnPerfilSale.TabIndex = 8;
            BtnPerfilSale.Text = "Salir";
            BtnPerfilSale.UseVisualStyleBackColor = true;
            BtnPerfilSale.Click += BtnPersonaSale_Click;
            // 
            // BtnPerfilBusca
            // 
            BtnPerfilBusca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnPerfilBusca.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnPerfilBusca.Location = new Point(7, 21);
            BtnPerfilBusca.Margin = new Padding(0);
            BtnPerfilBusca.Name = "BtnPerfilBusca";
            BtnPerfilBusca.Size = new Size(100, 30);
            BtnPerfilBusca.TabIndex = 73;
            BtnPerfilBusca.Text = "Busca";
            BtnPerfilBusca.UseVisualStyleBackColor = true;
            BtnPerfilBusca.Click += BtnPersonaBusca_Click;
            // 
            // Criterio
            // 
            Criterio.Controls.Add(label1);
            Criterio.Controls.Add(CoModulo);
            Criterio.Location = new Point(0, 0);
            Criterio.Name = "Criterio";
            Criterio.Size = new Size(550, 70);
            Criterio.TabIndex = 8;
            Criterio.TabStop = false;
            Criterio.Text = "Criterio";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(10, 30);
            label1.Name = "label1";
            label1.Size = new Size(69, 18);
            label1.TabIndex = 1;
            label1.Text = "Módulo:";
            // 
            // CoModulo
            // 
            CoModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoModulo.FormattingEnabled = true;
            CoModulo.Location = new Point(80, 30);
            CoModulo.Name = "CoModulo";
            CoModulo.Size = new Size(300, 26);
            CoModulo.TabIndex = 0;
            // 
            // GrdPerfil
            // 
            GrdPerfil.Location = new Point(0, 75);
            GrdPerfil.Margin = new Padding(0);
            GrdPerfil.Name = "GrdPerfil";
            GrdPerfil.Size = new Size(550, 335);
            GrdPerfil.TabIndex = 9;
            // 
            // FrmPerfilIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(691, 411);
            Controls.Add(GrdPerfil);
            Controls.Add(Criterio);
            Controls.Add(groupBox1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPerfilIndex";
            Text = "Menus";
            Load += FrmPersonaIndex_Load;
            groupBox1.ResumeLayout(false);
            Criterio.ResumeLayout(false);
            Criterio.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Button BtnPerfilSale;
        private Button BtnPerfilBusca;
        private GroupBox Criterio;
        private Label label1;
        private ComboBox CoModulo;
        private Mozo.Control.MzGrid GrdMenu;
        private Mozo.Control.MzGrid GrdPerfil;
    }
}
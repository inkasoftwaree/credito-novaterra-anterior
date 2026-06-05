namespace Logistica.Seguridad.Empresa
{
    partial class FrmEmpresaIndex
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
            GrdEmpresa = new Mozo.Control.MzGrid();
            groupBox1 = new GroupBox();
            BtnEmpresaSale = new Button();
            BtnEmpresaBusca = new Button();
            sqlCommand1 = new Microsoft.Data.SqlClient.SqlCommand();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // GrdEmpresa
            // 
            GrdEmpresa.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdEmpresa.Location = new Point(0, 0);
            GrdEmpresa.Margin = new Padding(0);
            GrdEmpresa.Name = "GrdEmpresa";
            GrdEmpresa.Size = new Size(948, 485);
            GrdEmpresa.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnEmpresaSale);
            groupBox1.Controls.Add(BtnEmpresaBusca);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(956, 0);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(115, 486);
            groupBox1.TabIndex = 7;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnEmpresaSale
            // 
            BtnEmpresaSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnEmpresaSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnEmpresaSale.Location = new Point(10, 446);
            BtnEmpresaSale.Margin = new Padding(5);
            BtnEmpresaSale.Name = "BtnEmpresaSale";
            BtnEmpresaSale.Size = new Size(100, 30);
            BtnEmpresaSale.TabIndex = 8;
            BtnEmpresaSale.Text = "Salir";
            BtnEmpresaSale.UseVisualStyleBackColor = true;
            BtnEmpresaSale.Click += BtnPersonaSale_Click;
            // 
            // BtnEmpresaBusca
            // 
            BtnEmpresaBusca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnEmpresaBusca.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnEmpresaBusca.Location = new Point(6, 21);
            BtnEmpresaBusca.Margin = new Padding(0);
            BtnEmpresaBusca.Name = "BtnEmpresaBusca";
            BtnEmpresaBusca.Size = new Size(100, 30);
            BtnEmpresaBusca.TabIndex = 73;
            BtnEmpresaBusca.Text = "Busca";
            BtnEmpresaBusca.UseVisualStyleBackColor = true;
            BtnEmpresaBusca.Click += BtnPersonaBusca_Click;
            // 
            // sqlCommand1
            // 
            sqlCommand1.CommandTimeout = 30;
            sqlCommand1.EnableOptimizedParameterBinding = false;
            // 
            // FrmEmpresaIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1071, 486);
            Controls.Add(groupBox1);
            Controls.Add(GrdEmpresa);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmEmpresaIndex";
            Text = "Empresas";
            Load += FrmPersonaIndex_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion
        private Mozo.Control.MzGrid GrdEmpresa;
        private GroupBox groupBox1;
        private Button BtnEmpresaSale;
        private Button BtnEmpresaBusca;
        private Microsoft.Data.SqlClient.SqlCommand sqlCommand1;
    }
}
namespace Logistica.Contabilidad.TipoCambio
{
    partial class FrmTipoCambioIndex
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
            GrdTipoCambio = new Mozo.Control.MzGrid();
            groupBox1 = new GroupBox();
            BtnTipoCambioBusca = new Button();
            BtnTipoCambioSale = new Button();
            groupBox2 = new GroupBox();
            FeTipoCambioMes = new DateTimePicker();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // GrdTipoCambio
            // 
            GrdTipoCambio.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdTipoCambio.Location = new Point(0, 75);
            GrdTipoCambio.Margin = new Padding(0);
            GrdTipoCambio.Name = "GrdTipoCambio";
            GrdTipoCambio.Size = new Size(1018, 450);
            GrdTipoCambio.TabIndex = 0;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnTipoCambioSale);
            groupBox1.Controls.Add(BtnTipoCambioBusca);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Location = new Point(1028, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(115, 525);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnTipoCambioBusca
            // 
            BtnTipoCambioBusca.Location = new Point(12, 30);
            BtnTipoCambioBusca.Name = "BtnTipoCambioBusca";
            BtnTipoCambioBusca.Size = new Size(100, 30);
            BtnTipoCambioBusca.TabIndex = 2;
            BtnTipoCambioBusca.Text = "Busca";
            BtnTipoCambioBusca.UseVisualStyleBackColor = true;
            BtnTipoCambioBusca.Click += BtnTipoBusca_Click;
            // 
            // BtnTipoCambioSale
            // 
            BtnTipoCambioSale.Location = new Point(10, 480);
            BtnTipoCambioSale.Name = "BtnTipoCambioSale";
            BtnTipoCambioSale.Size = new Size(100, 30);
            BtnTipoCambioSale.TabIndex = 1;
            BtnTipoCambioSale.Text = "Salir";
            BtnTipoCambioSale.UseVisualStyleBackColor = true;
            BtnTipoCambioSale.Click += BtnTipoSale_Click;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(FeTipoCambioMes);
            groupBox2.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox2.Location = new Point(0, 0);
            groupBox2.Margin = new Padding(0);
            groupBox2.Name = "groupBox2";
            groupBox2.Padding = new Padding(0);
            groupBox2.Size = new Size(1018, 75);
            groupBox2.TabIndex = 5;
            groupBox2.TabStop = false;
            groupBox2.Text = "Busqueda";
            // 
            // FeTipoCambioMes
            // 
            FeTipoCambioMes.Location = new Point(30, 30);
            FeTipoCambioMes.Name = "FeTipoCambioMes";
            FeTipoCambioMes.Size = new Size(200, 26);
            FeTipoCambioMes.TabIndex = 11;
            // 
            // FrmTipoCambioIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 525);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(GrdTipoCambio);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmTipoCambioIndex";
            Text = "Tipo Cambio";
            Load += FrmTipoCambioIndex_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Mozo.Control.MzGrid GrdTipoCambio;
        private GroupBox groupBox1;
        private Button BtnTipoCambioSale;
        private GroupBox groupBox2;
        private Label label2;
        private Button BtnTipoCambioBusca;
        private DateTimePicker FeTipoCambioMes;
    }
}
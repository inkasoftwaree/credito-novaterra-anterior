namespace Logistica.Maestro.Tipo
{
    partial class FrmTipoIndex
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
            BtnTipoBusca = new Button();
            BtnTipoSale = new Button();
            groupBox2 = new GroupBox();
            label5 = new Label();
            CoEstReg = new ComboBox();
            BtnLoteBusca = new Button();
            label1 = new Label();
            cc = new Label();
            CoGrupo = new ComboBox();
            CoModulo = new ComboBox();
            GrdTipo = new Mozo.Control.MzGridMasterDetail();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnTipoBusca);
            groupBox1.Controls.Add(BtnTipoSale);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Location = new Point(1028, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(115, 525);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnTipoBusca
            // 
            BtnTipoBusca.Location = new Point(10, 30);
            BtnTipoBusca.Name = "BtnTipoBusca";
            BtnTipoBusca.Size = new Size(100, 30);
            BtnTipoBusca.TabIndex = 2;
            BtnTipoBusca.Text = "Busca";
            BtnTipoBusca.UseVisualStyleBackColor = true;
            BtnTipoBusca.Click += BtnTipoBusca_Click;
            // 
            // BtnTipoSale
            // 
            BtnTipoSale.Location = new Point(10, 480);
            BtnTipoSale.Name = "BtnTipoSale";
            BtnTipoSale.Size = new Size(100, 30);
            BtnTipoSale.TabIndex = 1;
            BtnTipoSale.Text = "Salir";
            BtnTipoSale.UseVisualStyleBackColor = true;
            BtnTipoSale.Click += BtnTipoSale_Click;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(label5);
            groupBox2.Controls.Add(CoEstReg);
            groupBox2.Controls.Add(BtnLoteBusca);
            groupBox2.Controls.Add(label1);
            groupBox2.Controls.Add(cc);
            groupBox2.Controls.Add(CoGrupo);
            groupBox2.Controls.Add(CoModulo);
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
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(440, 16);
            label5.Name = "label5";
            label5.Size = new Size(66, 18);
            label5.TabIndex = 74;
            label5.Text = "Estado:";
            // 
            // CoEstReg
            // 
            CoEstReg.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstReg.FormattingEnabled = true;
            CoEstReg.Location = new Point(440, 41);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(80, 26);
            CoEstReg.TabIndex = 73;
            // 
            // BtnLoteBusca
            // 
            BtnLoteBusca.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnLoteBusca.Location = new Point(1501, 37);
            BtnLoteBusca.Margin = new Padding(4);
            BtnLoteBusca.Name = "BtnLoteBusca";
            BtnLoteBusca.Size = new Size(100, 30);
            BtnLoteBusca.TabIndex = 10;
            BtnLoteBusca.Text = "Busca";
            BtnLoteBusca.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(203, 16);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(52, 18);
            label1.TabIndex = 3;
            label1.Text = "Grupo:";
            // 
            // cc
            // 
            cc.AutoSize = true;
            cc.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            cc.Location = new Point(5, 20);
            cc.Margin = new Padding(4, 0, 4, 0);
            cc.Name = "cc";
            cc.Size = new Size(59, 18);
            cc.TabIndex = 2;
            cc.Text = "Modulo:";
            // 
            // CoGrupo
            // 
            CoGrupo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoGrupo.FormattingEnabled = true;
            CoGrupo.Location = new Point(203, 40);
            CoGrupo.Margin = new Padding(4);
            CoGrupo.Name = "CoGrupo";
            CoGrupo.Size = new Size(230, 26);
            CoGrupo.TabIndex = 1;
            CoGrupo.Tag = "Seleccione la Etapa";
            // 
            // CoModulo
            // 
            CoModulo.DropDownStyle = ComboBoxStyle.DropDownList;
            CoModulo.FormattingEnabled = true;
            CoModulo.Location = new Point(5, 40);
            CoModulo.Margin = new Padding(4);
            CoModulo.Name = "CoModulo";
            CoModulo.Size = new Size(190, 26);
            CoModulo.TabIndex = 0;
            CoModulo.Tag = "Seleccione el Proyecto";
            CoModulo.SelectedIndexChanged += CoModulo_SelectedIndexChanged;
            // 
            // GrdTipo
            // 
            GrdTipo.Location = new Point(0, 77);
            GrdTipo.Margin = new Padding(0);
            GrdTipo.Name = "GrdTipo";
            GrdTipo.SettingMaster = null;
            GrdTipo.Size = new Size(1018, 441);
            GrdTipo.TabIndex = 6;
            // 
            // FrmTipoIndex
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1143, 525);
            Controls.Add(GrdTipo);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmTipoIndex";
            Text = "Tipos";
            Load += FrmTipoIndex_Load;
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ResumeLayout(false);
        }

        #endregion
        private GroupBox groupBox1;
        private Button BtnTipoSale;
        private GroupBox groupBox2;
        private Label label2;
        private ComboBox CoManzana;
        private Button BtnLoteBusca;
        private Label label1;
        private Label cc;
        private ComboBox CoGrupo;
        private ComboBox CoModulo;
        private Button BtnTipoBusca;
        private Label label5;
        private ComboBox CoEstReg;
        private Mozo.Control.MzGridMasterDetail GrdTipo;
    }
}
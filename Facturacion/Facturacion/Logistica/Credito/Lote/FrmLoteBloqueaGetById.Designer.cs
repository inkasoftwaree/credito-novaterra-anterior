namespace Logistica.Credito.Lote
{
    partial class FrmLoteBloqueaGetById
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
            label3 = new Label();
            TxDescripcion = new TextBox();
            groupBox1 = new GroupBox();
            BtnLoteSale = new Button();
            BtnLoteGraba = new Button();
            BtnNuevo = new Button();
            FlBloqueado = new CheckBox();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Tahoma", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(12, 41);
            label3.Margin = new Padding(4, 0, 4, 0);
            label3.Name = "label3";
            label3.Size = new Size(85, 18);
            label3.TabIndex = 3;
            label3.Text = "Descripción:";
            // 
            // TxDescripcion
            // 
            TxDescripcion.Location = new Point(143, 41);
            TxDescripcion.Margin = new Padding(4);
            TxDescripcion.MaxLength = 400;
            TxDescripcion.Multiline = true;
            TxDescripcion.Name = "TxDescripcion";
            TxDescripcion.Size = new Size(350, 52);
            TxDescripcion.TabIndex = 6;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnLoteSale);
            groupBox1.Controls.Add(BtnLoteGraba);
            groupBox1.Controls.Add(BtnNuevo);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(501, 0);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(115, 105);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnLoteSale
            // 
            BtnLoteSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnLoteSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnLoteSale.Location = new Point(7, 67);
            BtnLoteSale.Margin = new Padding(4);
            BtnLoteSale.Name = "BtnLoteSale";
            BtnLoteSale.Size = new Size(100, 30);
            BtnLoteSale.TabIndex = 9;
            BtnLoteSale.Text = "Salir";
            BtnLoteSale.UseVisualStyleBackColor = true;
            BtnLoteSale.Click += BtnLoteSale_Click;
            // 
            // BtnLoteGraba
            // 
            BtnLoteGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnLoteGraba.Location = new Point(8, 24);
            BtnLoteGraba.Margin = new Padding(4);
            BtnLoteGraba.Name = "BtnLoteGraba";
            BtnLoteGraba.Size = new Size(100, 30);
            BtnLoteGraba.TabIndex = 8;
            BtnLoteGraba.Text = "Grabar";
            BtnLoteGraba.UseVisualStyleBackColor = true;
            BtnLoteGraba.Click += BtnLoteGraba_Click;
            // 
            // BtnNuevo
            // 
            BtnNuevo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnNuevo.Location = new Point(-130, 26);
            BtnNuevo.Margin = new Padding(4);
            BtnNuevo.Name = "BtnNuevo";
            BtnNuevo.Size = new Size(96, 28);
            BtnNuevo.TabIndex = 2;
            BtnNuevo.Text = "Nuevo";
            BtnNuevo.UseVisualStyleBackColor = true;
            // 
            // FlBloqueado
            // 
            FlBloqueado.AutoSize = true;
            FlBloqueado.Location = new Point(12, 12);
            FlBloqueado.Name = "FlBloqueado";
            FlBloqueado.Size = new Size(125, 22);
            FlBloqueado.TabIndex = 95;
            FlBloqueado.Text = "Bloquear lote";
            FlBloqueado.UseVisualStyleBackColor = true;
            // 
            // FrmLoteBloqueaGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(616, 105);
            Controls.Add(FlBloqueado);
            Controls.Add(groupBox1);
            Controls.Add(TxDescripcion);
            Controls.Add(label3);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmLoteBloqueaGetById";
            Text = "Lote";
            Load += FrmLoteGetById_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label3;
        private TextBox TxDescripcion;
        private GroupBox groupBox1;
        private Button BtnLoteSale;
        private Button BtnLoteGraba;
        private Button BtnSale;
        private Button BtnNuevo;
        private CheckBox FlBloqueado;
    }
}
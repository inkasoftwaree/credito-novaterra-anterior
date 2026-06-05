namespace Logistica.Credito.Plano
{
    partial class FrmPuntoGetById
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
            BtnPuntoGraba = new Button();
            BtnPuntoSale = new Button();
            label2 = new Label();
            Y = new TextBox();
            X = new TextBox();
            label1 = new Label();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnPuntoGraba);
            groupBox1.Controls.Add(BtnPuntoSale);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(148, 0);
            groupBox1.Margin = new Padding(4);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(4);
            groupBox1.Size = new Size(115, 105);
            groupBox1.TabIndex = 17;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnPuntoGraba
            // 
            BtnPuntoGraba.Location = new Point(8, 27);
            BtnPuntoGraba.Margin = new Padding(4);
            BtnPuntoGraba.Name = "BtnPuntoGraba";
            BtnPuntoGraba.Size = new Size(100, 30);
            BtnPuntoGraba.TabIndex = 3;
            BtnPuntoGraba.Text = "Grabar";
            BtnPuntoGraba.UseVisualStyleBackColor = true;
            BtnPuntoGraba.Click += BtnGraba_Click;
            // 
            // BtnPuntoSale
            // 
            BtnPuntoSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnPuntoSale.Location = new Point(8, 67);
            BtnPuntoSale.Margin = new Padding(4);
            BtnPuntoSale.Name = "BtnPuntoSale";
            BtnPuntoSale.Size = new Size(100, 30);
            BtnPuntoSale.TabIndex = 13;
            BtnPuntoSale.Text = "Salir";
            BtnPuntoSale.UseVisualStyleBackColor = true;
            BtnPuntoSale.Click += BtnSale_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(13, 16);
            label2.Margin = new Padding(4, 0, 4, 0);
            label2.Name = "label2";
            label2.Size = new Size(25, 18);
            label2.TabIndex = 63;
            label2.Text = "X:";
            // 
            // Y
            // 
            Y.Location = new Point(46, 46);
            Y.Margin = new Padding(4);
            Y.Name = "Y";
            Y.Size = new Size(80, 26);
            Y.TabIndex = 2;
            Y.Tag = "";
            Y.Text = "0";
            Y.TextAlign = HorizontalAlignment.Right;
            // 
            // X
            // 
            X.Location = new Point(46, 13);
            X.Margin = new Padding(4);
            X.Name = "X";
            X.Size = new Size(80, 26);
            X.TabIndex = 1;
            X.Tag = "";
            X.Text = "0";
            X.TextAlign = HorizontalAlignment.Right;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(13, 46);
            label1.Margin = new Padding(4, 0, 4, 0);
            label1.Name = "label1";
            label1.Size = new Size(23, 18);
            label1.TabIndex = 64;
            label1.Text = "Y:";
            // 
            // FrmPuntoGetById
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(263, 105);
            Controls.Add(label1);
            Controls.Add(label2);
            Controls.Add(Y);
            Controls.Add(X);
            Controls.Add(groupBox1);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPuntoGetById";
            Text = "Punto";
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private Button BtnPuntoGraba;
        private Button BtnPuntoSale;
        private Label label2;
        private TextBox Y;
        private TextBox X;
        private Label label1;
    }
}
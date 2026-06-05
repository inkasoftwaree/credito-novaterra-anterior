namespace Logistica
{
    partial class FrmCoEstReg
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
            CoEstReg = new ComboBox();
            groupBox1 = new GroupBox();
            BtnSale = new Button();
            BtnGraba = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 19);
            label3.Name = "label3";
            label3.Size = new Size(66, 18);
            label3.TabIndex = 9;
            label3.Text = "Estado:";
            // 
            // CoEstReg
            // 
            CoEstReg.DropDownStyle = ComboBoxStyle.DropDownList;
            CoEstReg.FormattingEnabled = true;
            CoEstReg.Location = new Point(84, 19);
            CoEstReg.Name = "CoEstReg";
            CoEstReg.Size = new Size(120, 26);
            CoEstReg.TabIndex = 8;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnSale);
            groupBox1.Controls.Add(BtnGraba);
            groupBox1.Dock = DockStyle.Right;
            groupBox1.Font = new Font("Verdana", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            groupBox1.Location = new Point(229, 0);
            groupBox1.Margin = new Padding(5);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5);
            groupBox1.Size = new Size(115, 105);
            groupBox1.TabIndex = 10;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnSale
            // 
            BtnSale.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            BtnSale.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnSale.Location = new Point(8, 65);
            BtnSale.Margin = new Padding(5);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(100, 30);
            BtnSale.TabIndex = 8;
            BtnSale.Text = "Cancelar";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // BtnGraba
            // 
            BtnGraba.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            BtnGraba.Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnGraba.Location = new Point(8, 20);
            BtnGraba.Margin = new Padding(0);
            BtnGraba.Name = "BtnGraba";
            BtnGraba.Size = new Size(100, 30);
            BtnGraba.TabIndex = 73;
            BtnGraba.Text = "Graba";
            BtnGraba.UseVisualStyleBackColor = true;
            BtnGraba.Click += BtnGraba_Click;
            // 
            // FrmCoEstReg
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(344, 105);
            Controls.Add(groupBox1);
            Controls.Add(label3);
            Controls.Add(CoEstReg);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmCoEstReg";
            Text = "Cambiar estado";
            Load += FrmCoEstReg_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label3;
        private ComboBox CoEstReg;
        private GroupBox groupBox1;
        private Button BtnSale;
        private Button BtnGraba;
    }
}
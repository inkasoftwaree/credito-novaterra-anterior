namespace Logistica.Credito.Plano
{
    partial class FrmInputLinearArray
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
            Cabcel = new Button();
            Accept = new Button();
            Direction = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            HorizontalQty = new TextBox();
            HorizontalDist = new TextBox();
            label3 = new Label();
            label4 = new Label();
            VerticalDist = new TextBox();
            VerticalQty = new TextBox();
            label5 = new Label();
            SuspendLayout();
            // 
            // Cabcel
            // 
            Cabcel.Location = new Point(271, 181);
            Cabcel.Name = "Cabcel";
            Cabcel.Size = new Size(130, 30);
            Cabcel.TabIndex = 0;
            Cabcel.Text = "Cancel";
            Cabcel.UseVisualStyleBackColor = true;
            Cabcel.Click += Cabcel_Click;
            // 
            // Accept
            // 
            Accept.Location = new Point(98, 181);
            Accept.Name = "Accept";
            Accept.Size = new Size(130, 30);
            Accept.TabIndex = 1;
            Accept.Text = "Accept";
            Accept.UseVisualStyleBackColor = true;
            Accept.Click += Accept_Click;
            // 
            // Direction
            // 
            Direction.DropDownStyle = ComboBoxStyle.DropDownList;
            Direction.FormattingEnabled = true;
            Direction.Items.AddRange(new object[] { "Right - Bottom", "Right - Top", "Left - Bottom", "Left - Top" });
            Direction.Location = new Point(107, 124);
            Direction.Name = "Direction";
            Direction.Size = new Size(121, 26);
            Direction.TabIndex = 2;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(11, 33);
            label1.Name = "label1";
            label1.Size = new Size(99, 18);
            label1.TabIndex = 3;
            label1.Text = "Horizontal:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(11, 124);
            label2.Name = "label2";
            label2.Size = new Size(88, 18);
            label2.TabIndex = 4;
            label2.Text = "Direction:";
            // 
            // HorizontalQty
            // 
            HorizontalQty.Location = new Point(107, 30);
            HorizontalQty.Name = "HorizontalQty";
            HorizontalQty.Size = new Size(100, 27);
            HorizontalQty.TabIndex = 5;
            // 
            // HorizontalDist
            // 
            HorizontalDist.Location = new Point(271, 30);
            HorizontalDist.Name = "HorizontalDist";
            HorizontalDist.Size = new Size(100, 27);
            HorizontalDist.TabIndex = 7;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(271, 9);
            label3.Name = "label3";
            label3.Size = new Size(155, 18);
            label3.TabIndex = 6;
            label3.Text = "Distance of array:";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(107, 9);
            label4.Name = "label4";
            label4.Size = new Size(147, 18);
            label4.TabIndex = 8;
            label4.Text = "Number of array:";
            // 
            // VerticalDist
            // 
            VerticalDist.Location = new Point(271, 73);
            VerticalDist.Name = "VerticalDist";
            VerticalDist.Size = new Size(100, 27);
            VerticalDist.TabIndex = 11;
            // 
            // VerticalQty
            // 
            VerticalQty.Location = new Point(107, 73);
            VerticalQty.Name = "VerticalQty";
            VerticalQty.Size = new Size(100, 27);
            VerticalQty.TabIndex = 10;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(11, 76);
            label5.Name = "label5";
            label5.Size = new Size(76, 18);
            label5.TabIndex = 9;
            label5.Text = "Vertical:";
            // 
            // FrmInputLinearArray
            // 
            AutoScaleDimensions = new SizeF(10F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(434, 219);
            Controls.Add(VerticalDist);
            Controls.Add(VerticalQty);
            Controls.Add(label5);
            Controls.Add(label4);
            Controls.Add(HorizontalDist);
            Controls.Add(label3);
            Controls.Add(HorizontalQty);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Direction);
            Controls.Add(Accept);
            Controls.Add(Cabcel);
            Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmInputLinearArray";
            Text = "FrmInputLinearArray";
            Load += FrmInputLinearArray_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Cabcel;
        private Button Accept;
        private ComboBox Direction;
        private Label label1;
        private Label label2;
        private TextBox HorizontalQty;
        private TextBox HorizontalDist;
        private Label label3;
        private Label label4;
        private TextBox VerticalDist;
        private TextBox VerticalQty;
        private Label label5;
    }
}
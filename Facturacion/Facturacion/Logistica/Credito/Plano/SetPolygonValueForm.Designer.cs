namespace Logistica.Credito.Plano
{
    partial class SetPolygonValueForm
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
            Accept = new Button();
            label1 = new Label();
            label2 = new Label();
            Inscribed2 = new ComboBox();
            Sides = new TextBox();
            Cancel = new Button();
            SuspendLayout();
            // 
            // Accept
            // 
            Accept.Location = new Point(66, 113);
            Accept.Name = "Accept";
            Accept.Size = new Size(120, 30);
            Accept.TabIndex = 0;
            Accept.Text = "Accept";
            Accept.UseVisualStyleBackColor = true;
            Accept.Click += Accept_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 20);
            label1.Name = "label1";
            label1.Size = new Size(52, 18);
            label1.TabIndex = 1;
            label1.Text = "Sides";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 73);
            label2.Name = "label2";
            label2.Size = new Size(68, 18);
            label2.TabIndex = 2;
            label2.Text = "Status:";
            // 
            // Inscribed2
            // 
            Inscribed2.DropDownStyle = ComboBoxStyle.DropDownList;
            Inscribed2.FormattingEnabled = true;
            Inscribed2.Items.AddRange(new object[] { "Inscribed in Circle", "Cicunscribe about circle", "" });
            Inscribed2.Location = new Point(101, 65);
            Inscribed2.Name = "Inscribed2";
            Inscribed2.Size = new Size(228, 26);
            Inscribed2.TabIndex = 3;
            // 
            // Sides
            // 
            Sides.Location = new Point(101, 12);
            Sides.Name = "Sides";
            Sides.Size = new Size(100, 27);
            Sides.TabIndex = 4;
            Sides.Text = "3";
            // 
            // Cancel
            // 
            Cancel.Location = new Point(209, 113);
            Cancel.Name = "Cancel";
            Cancel.Size = new Size(120, 30);
            Cancel.TabIndex = 5;
            Cancel.Text = "Cancel";
            Cancel.UseVisualStyleBackColor = true;
            Cancel.Click += Cancel_Click;
            // 
            // SetPolygonValueForm
            // 
            AutoScaleDimensions = new SizeF(10F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(379, 160);
            Controls.Add(Cancel);
            Controls.Add(Sides);
            Controls.Add(Inscribed2);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Accept);
            Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "SetPolygonValueForm";
            StartPosition = FormStartPosition.Manual;
            Text = "SetPolygonValueForm";
            Load += SetPolygonValueForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Accept;
        private Label label1;
        private Label label2;
        private ComboBox Inscribed2;
        private TextBox Sides;
        private Button Cancel;
    }
}
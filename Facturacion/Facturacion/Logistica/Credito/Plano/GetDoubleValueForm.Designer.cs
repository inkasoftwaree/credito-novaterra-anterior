namespace Logistica.Credito.Plano
{
    partial class GetDoubleValueForm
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
            Value = new TextBox();
            Cancel = new Button();
            SuspendLayout();
            // 
            // Accept
            // 
            Accept.Location = new Point(11, 39);
            Accept.Name = "Accept";
            Accept.Size = new Size(130, 30);
            Accept.TabIndex = 0;
            Accept.Text = "Accept";
            Accept.UseVisualStyleBackColor = true;
            Accept.Click += Accept_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(60, 18);
            label1.TabIndex = 1;
            label1.Text = "Value:";
            // 
            // Value
            // 
            Value.Location = new Point(81, 6);
            Value.Name = "Value";
            Value.Size = new Size(100, 27);
            Value.TabIndex = 2;
            // 
            // Cancel
            // 
            Cancel.Location = new Point(147, 39);
            Cancel.Name = "Cancel";
            Cancel.Size = new Size(130, 30);
            Cancel.TabIndex = 3;
            Cancel.Text = "Cancel";
            Cancel.UseVisualStyleBackColor = true;
            Cancel.Click += Cancel_Click;
            // 
            // GetDoubleValueForm
            // 
            AutoScaleDimensions = new SizeF(10F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(336, 80);
            Controls.Add(Cancel);
            Controls.Add(Value);
            Controls.Add(label1);
            Controls.Add(Accept);
            Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "GetDoubleValueForm";
            StartPosition = FormStartPosition.Manual;
            Text = "GetDoubleValueForm";
            Load += GetDoubleValueForm_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Accept;
        private Label label1;
        private TextBox Value;
        private Button Cancel;
    }
}
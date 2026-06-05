namespace Logistica.Credito.Plano
{
    partial class FrmTextEditor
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
            label1 = new Label();
            label2 = new Label();
            Textt = new TextBox();
            Alignment = new ComboBox();
            FontName = new TextBox();
            label3 = new Label();
            Heightt = new TextBox();
            label4 = new Label();
            Rotation = new ComboBox();
            label5 = new Label();
            Accept = new Button();
            Cancel = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(12, 9);
            label1.Name = "label1";
            label1.Size = new Size(99, 18);
            label1.TabIndex = 0;
            label1.Text = "Input Text:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(12, 91);
            label2.Name = "label2";
            label2.Size = new Size(98, 18);
            label2.TabIndex = 1;
            label2.Text = "Alignment:";
            // 
            // Textt
            // 
            Textt.Location = new Point(122, 6);
            Textt.Name = "Textt";
            Textt.Size = new Size(300, 27);
            Textt.TabIndex = 2;
            Textt.TextChanged += Input_TextChange;
            // 
            // Alignment
            // 
            Alignment.FormattingEnabled = true;
            Alignment.Location = new Point(122, 83);
            Alignment.Name = "Alignment";
            Alignment.Size = new Size(300, 26);
            Alignment.TabIndex = 3;
            Alignment.SelectedIndexChanged += Input_TextChange;
            // 
            // FontName
            // 
            FontName.Location = new Point(122, 46);
            FontName.Name = "FontName";
            FontName.Size = new Size(300, 27);
            FontName.TabIndex = 5;
            FontName.Text = "Calibri";
            FontName.TextChanged += Input_TextChange;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(12, 49);
            label3.Name = "label3";
            label3.Size = new Size(104, 18);
            label3.TabIndex = 4;
            label3.Text = "Font Name:";
            // 
            // Heightt
            // 
            Heightt.Location = new Point(122, 128);
            Heightt.Name = "Heightt";
            Heightt.Size = new Size(100, 27);
            Heightt.TabIndex = 7;
            Heightt.Text = "25";
            Heightt.TextChanged += Input_TextChange;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(12, 128);
            label4.Name = "label4";
            label4.Size = new Size(69, 18);
            label4.TabIndex = 6;
            label4.Text = "Height:";
            // 
            // Rotation
            // 
            Rotation.FormattingEnabled = true;
            Rotation.Location = new Point(328, 129);
            Rotation.Name = "Rotation";
            Rotation.Size = new Size(95, 26);
            Rotation.TabIndex = 9;
            Rotation.Text = "0";
            Rotation.TextChanged += Input_TextChange;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(237, 128);
            label5.Name = "label5";
            label5.Size = new Size(85, 18);
            label5.TabIndex = 8;
            label5.Text = "Rotation:";
            // 
            // Accept
            // 
            Accept.Location = new Point(157, 185);
            Accept.Name = "Accept";
            Accept.Size = new Size(120, 30);
            Accept.TabIndex = 10;
            Accept.Text = "Accept";
            Accept.UseVisualStyleBackColor = true;
            Accept.Click += Accept_Click;
            // 
            // Cancel
            // 
            Cancel.Location = new Point(303, 185);
            Cancel.Name = "Cancel";
            Cancel.Size = new Size(120, 30);
            Cancel.TabIndex = 12;
            Cancel.Text = "Cancel";
            Cancel.UseVisualStyleBackColor = true;
            Cancel.Click += Cancel_Click;
            // 
            // FrmTextEditor
            // 
            AutoScaleDimensions = new SizeF(10F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(433, 230);
            Controls.Add(Cancel);
            Controls.Add(Accept);
            Controls.Add(Rotation);
            Controls.Add(label5);
            Controls.Add(Heightt);
            Controls.Add(label4);
            Controls.Add(FontName);
            Controls.Add(label3);
            Controls.Add(Alignment);
            Controls.Add(Textt);
            Controls.Add(label2);
            Controls.Add(label1);
            Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            Margin = new Padding(4);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FrmTextEditor";
            StartPosition = FormStartPosition.Manual;
            Text = "FrmTextEditor";
            Load += FrmTextEditor_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox Textt;
        private ComboBox Alignment;
        private TextBox FontName;
        private Label label3;
        private TextBox Heightt;
        private Label label4;
        private ComboBox Rotation;
        private Label label5;
        private Button Accept;
        private Button button1;
        private Button Cancel;
    }
}
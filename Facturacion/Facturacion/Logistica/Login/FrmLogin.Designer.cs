namespace Logistica.Login
{
    partial class FrmLogin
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
            BtnAcepta = new Button();
            TxtClave = new TextBox();
            label5 = new Label();
            TxtUsuario = new TextBox();
            label4 = new Label();
            SuspendLayout();
            // 
            // BtnAcepta
            // 
            BtnAcepta.Location = new Point(125, 102);
            BtnAcepta.Margin = new Padding(4);
            BtnAcepta.Name = "BtnAcepta";
            BtnAcepta.Size = new Size(96, 28);
            BtnAcepta.TabIndex = 27;
            BtnAcepta.Text = "Ingresar";
            BtnAcepta.UseVisualStyleBackColor = true;
            BtnAcepta.Click += BtnAcepta_Click;
            // 
            // TxtClave
            // 
            TxtClave.Location = new Point(113, 49);
            TxtClave.Margin = new Padding(4);
            TxtClave.Name = "TxtClave";
            TxtClave.PasswordChar = '*';
            TxtClave.Size = new Size(165, 26);
            TxtClave.TabIndex = 26;
            TxtClave.Text = "46933470";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(14, 49);
            label5.Margin = new Padding(4, 0, 4, 0);
            label5.Name = "label5";
            label5.Size = new Size(54, 18);
            label5.TabIndex = 25;
            label5.Text = "Login:";
            // 
            // TxtUsuario
            // 
            TxtUsuario.Location = new Point(113, 14);
            TxtUsuario.Margin = new Padding(4);
            TxtUsuario.Name = "TxtUsuario";
            TxtUsuario.Size = new Size(165, 26);
            TxtUsuario.TabIndex = 24;
            TxtUsuario.Text = "aescalante";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(13, 14);
            label4.Margin = new Padding(4, 0, 4, 0);
            label4.Name = "label4";
            label4.Size = new Size(71, 18);
            label4.TabIndex = 23;
            label4.Text = "Usuario:";
            // 
            // FrmLogin
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(307, 151);
            Controls.Add(BtnAcepta);
            Controls.Add(TxtClave);
            Controls.Add(label5);
            Controls.Add(TxtUsuario);
            Controls.Add(label4);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnAcepta;
        private TextBox TxtClave;
        private Label label5;
        private TextBox TxtUsuario;
        private Label label4;
    }
}
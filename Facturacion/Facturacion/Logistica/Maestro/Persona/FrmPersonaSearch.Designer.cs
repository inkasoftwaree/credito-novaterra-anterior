namespace Logistica.Maestro.Persona
{
    partial class FrmPersonaSearch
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
            BtnSale = new Button();
            label1 = new Label();
            NoPersona = new TextBox();
            GrdPersona = new Mozo.Control.MzGrid();
            groupBox1 = new GroupBox();
            BtnPersonaNuevo = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // BtnSale
            // 
            BtnSale.Location = new Point(170, 25);
            BtnSale.Name = "BtnSale";
            BtnSale.Size = new Size(75, 29);
            BtnSale.TabIndex = 6;
            BtnSale.Text = "Salir";
            BtnSale.UseVisualStyleBackColor = true;
            BtnSale.Click += BtnSale_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(4, 9);
            label1.Name = "label1";
            label1.Size = new Size(65, 18);
            label1.TabIndex = 5;
            label1.Text = "Buscar:";
            // 
            // NoPersona
            // 
            NoPersona.Location = new Point(75, 12);
            NoPersona.Name = "NoPersona";
            NoPersona.Size = new Size(193, 26);
            NoPersona.TabIndex = 4;
            NoPersona.TextChanged += NoPersona_TextChanged;
            // 
            // GrdPersona
            // 
            GrdPersona.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            GrdPersona.AutoSize = true;
            GrdPersona.Location = new Point(0, 67);
            GrdPersona.Margin = new Padding(2, 1, 2, 1);
            GrdPersona.Name = "GrdPersona";
            GrdPersona.Size = new Size(556, 473);
            GrdPersona.TabIndex = 7;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(BtnPersonaNuevo);
            groupBox1.Controls.Add(BtnSale);
            groupBox1.Location = new Point(280, 0);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(270, 60);
            groupBox1.TabIndex = 8;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // BtnPersonaNuevo
            // 
            BtnPersonaNuevo.Location = new Point(10, 25);
            BtnPersonaNuevo.Name = "BtnPersonaNuevo";
            BtnPersonaNuevo.Size = new Size(75, 29);
            BtnPersonaNuevo.TabIndex = 7;
            BtnPersonaNuevo.Text = "Nuevo";
            BtnPersonaNuevo.UseVisualStyleBackColor = true;
            BtnPersonaNuevo.Click += BtnPersonaNuevo_Click;
            // 
            // FrmPersonaSearch
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(558, 540);
            Controls.Add(groupBox1);
            Controls.Add(GrdPersona);
            Controls.Add(label1);
            Controls.Add(NoPersona);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPersonaSearch";
            Text = "Buscar";
            Load += FrmPersonaSearch_Load;
            groupBox1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button BtnSale;
        private Label label1;
        private TextBox NoPersona;
        private Mozo.Control.MzGrid GrdPersona;
        private GroupBox groupBox1;
        private Button BtnPersonaNuevo;
    }
}
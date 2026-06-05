namespace Logistica.Credito.Plano
{
    partial class FrmPlano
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
            Picture = new PictureBox();
            StatusStrip = new StatusStrip();
            StatusLabelCoordenada = new ToolStripStatusLabel();
            VS = new VScrollBar();
            HS = new HScrollBar();
            BtnZoomIn = new Button();
            BtnZoomOut = new Button();
            groupBox1 = new GroupBox();
            ChkLote = new CheckBox();
            ChkManzana = new CheckBox();
            BtnZoomWin = new Button();
            ((System.ComponentModel.ISupportInitialize)Picture).BeginInit();
            StatusStrip.SuspendLayout();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // Picture
            // 
            Picture.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Picture.Location = new Point(0, 45);
            Picture.Name = "Picture";
            Picture.Size = new Size(1102, 513);
            Picture.TabIndex = 0;
            Picture.TabStop = false;
            // 
            // StatusStrip
            // 
            StatusStrip.Items.AddRange(new ToolStripItem[] { StatusLabelCoordenada });
            StatusStrip.Location = new Point(0, 578);
            StatusStrip.Name = "StatusStrip";
            StatusStrip.Size = new Size(1122, 24);
            StatusStrip.TabIndex = 83;
            // 
            // StatusLabelCoordenada
            // 
            StatusLabelCoordenada.AutoSize = false;
            StatusLabelCoordenada.BorderSides = ToolStripStatusLabelBorderSides.Left | ToolStripStatusLabelBorderSides.Top | ToolStripStatusLabelBorderSides.Right | ToolStripStatusLabelBorderSides.Bottom;
            StatusLabelCoordenada.BorderStyle = Border3DStyle.SunkenOuter;
            StatusLabelCoordenada.Name = "StatusLabelCoordenada";
            StatusLabelCoordenada.Size = new Size(250, 19);
            StatusLabelCoordenada.Text = "0.00 , 0.00";
            // 
            // VS
            // 
            VS.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
            VS.Location = new Point(1105, 45);
            VS.Name = "VS";
            VS.Size = new Size(17, 513);
            VS.TabIndex = 84;
            VS.Scroll += VS_Scroll;
            // 
            // HS
            // 
            HS.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            HS.Location = new Point(0, 561);
            HS.Name = "HS";
            HS.Size = new Size(1102, 17);
            HS.TabIndex = 85;
            HS.Scroll += HS_Scroll;
            // 
            // BtnZoomIn
            // 
            BtnZoomIn.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point);
            BtnZoomIn.Image = Properties.Resources.Search;
            BtnZoomIn.Location = new Point(111, 12);
            BtnZoomIn.Name = "BtnZoomIn";
            BtnZoomIn.Size = new Size(30, 30);
            BtnZoomIn.TabIndex = 87;
            BtnZoomIn.Text = "-";
            BtnZoomIn.UseVisualStyleBackColor = true;
            BtnZoomIn.Click += BtnZoomIn_Click;
            // 
            // BtnZoomOut
            // 
            BtnZoomOut.Font = new Font("Verdana", 12F, FontStyle.Regular, GraphicsUnit.Point);
            BtnZoomOut.Image = Properties.Resources.Search;
            BtnZoomOut.Location = new Point(147, 12);
            BtnZoomOut.Name = "BtnZoomOut";
            BtnZoomOut.Size = new Size(30, 30);
            BtnZoomOut.TabIndex = 88;
            BtnZoomOut.Text = "+";
            BtnZoomOut.UseVisualStyleBackColor = true;
            BtnZoomOut.Click += BtnZoomOut_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(ChkLote);
            groupBox1.Controls.Add(ChkManzana);
            groupBox1.Controls.Add(BtnZoomWin);
            groupBox1.Controls.Add(BtnZoomOut);
            groupBox1.Controls.Add(BtnZoomIn);
            groupBox1.Dock = DockStyle.Top;
            groupBox1.Location = new Point(0, 0);
            groupBox1.Margin = new Padding(0);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(0);
            groupBox1.Size = new Size(1122, 45);
            groupBox1.TabIndex = 89;
            groupBox1.TabStop = false;
            groupBox1.Text = "Opciones";
            // 
            // ChkLote
            // 
            ChkLote.AutoSize = true;
            ChkLote.Checked = true;
            ChkLote.CheckState = CheckState.Checked;
            ChkLote.Location = new Point(363, 17);
            ChkLote.Name = "ChkLote";
            ChkLote.Size = new Size(68, 22);
            ChkLote.TabIndex = 96;
            ChkLote.Text = "Lotes";
            ChkLote.UseVisualStyleBackColor = true;
            ChkLote.CheckedChanged += ChkLote_CheckedChanged;
            // 
            // ChkManzana
            // 
            ChkManzana.AutoSize = true;
            ChkManzana.Checked = true;
            ChkManzana.CheckState = CheckState.Checked;
            ChkManzana.Location = new Point(255, 17);
            ChkManzana.Name = "ChkManzana";
            ChkManzana.Size = new Size(102, 22);
            ChkManzana.TabIndex = 90;
            ChkManzana.Text = "Manzanas";
            ChkManzana.UseVisualStyleBackColor = true;
            ChkManzana.CheckedChanged += ChkManzana_CheckedChanged;
            // 
            // BtnZoomWin
            // 
            BtnZoomWin.Image = Properties.Resources.Search;
            BtnZoomWin.Location = new Point(183, 12);
            BtnZoomWin.Name = "BtnZoomWin";
            BtnZoomWin.Size = new Size(30, 30);
            BtnZoomWin.TabIndex = 89;
            BtnZoomWin.Text = "O";
            BtnZoomWin.UseVisualStyleBackColor = true;
            BtnZoomWin.Click += BtnZoomWin_Click;
            // 
            // FrmPlano
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1122, 602);
            Controls.Add(groupBox1);
            Controls.Add(HS);
            Controls.Add(VS);
            Controls.Add(StatusStrip);
            Controls.Add(Picture);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmPlano";
            Text = "Plano";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)Picture).EndInit();
            StatusStrip.ResumeLayout(false);
            StatusStrip.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Picture;
        private StatusStrip StatusStrip;
        private ToolStripStatusLabel StatusLabelCoordenada;
        private VScrollBar VS;
        private HScrollBar HS;
        private Button BtnZoomIn;
        private Button BtnZoomOut;
        private GroupBox groupBox1;
        private Button BtnZoomWin;
        private CheckBox ChkLote;
        private CheckBox ChkManzana;
    }
}
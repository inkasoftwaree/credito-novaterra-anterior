namespace Mozo.Control.Search
{
    partial class FrmSearch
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
            Dgv = new DataGridView();
            PnHeader = new Panel();
            LblTitulo = new Label();
            PnFooter = new Panel();
            LblRowCount = new Label();
            ((System.ComponentModel.ISupportInitialize)Dgv).BeginInit();
            PnHeader.SuspendLayout();
            PnFooter.SuspendLayout();
            SuspendLayout();
            // 
            // Dgv
            // 
            Dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            Dgv.Location = new Point(0, 55);
            Dgv.Name = "Dgv";
            Dgv.RowTemplate.Height = 25;
            Dgv.Size = new Size(500, 250);
            Dgv.TabIndex = 0;
            // 
            // PnHeader
            // 
            PnHeader.Controls.Add(LblTitulo);
            PnHeader.Dock = DockStyle.Top;
            PnHeader.Location = new Point(0, 0);
            PnHeader.Name = "PnHeader";
            PnHeader.Size = new Size(500, 55);
            PnHeader.TabIndex = 1;
            // 
            // LblTitulo
            // 
            LblTitulo.AutoSize = true;
            LblTitulo.FlatStyle = FlatStyle.Flat;
            LblTitulo.Font = new Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            LblTitulo.ForeColor = Color.Gray;
            LblTitulo.Location = new Point(0, 0);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(26, 18);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "...";
            // 
            // PnFooter
            // 
            PnFooter.Controls.Add(LblRowCount);
            PnFooter.Dock = DockStyle.Bottom;
            PnFooter.Font = new Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);
            PnFooter.Location = new Point(0, 305);
            PnFooter.Name = "PnFooter";
            PnFooter.Size = new Size(500, 30);
            PnFooter.TabIndex = 2;
            // 
            // LblRowCount
            // 
            LblRowCount.AutoSize = false;
            LblRowCount.Font = new System.Drawing.Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);
            LblRowCount.Location = new Point(0, 0);
            LblRowCount.Name = "LblRowCount";
            LblRowCount.Size = new Size(100, 28);
            LblRowCount.TabIndex = 0;
            LblRowCount.Text = "0";
            LblRowCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // FrmSearch
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(500, 335);
            ControlBox = false;
            Controls.Add(PnFooter);
            Controls.Add(PnHeader);
            Controls.Add(Dgv);
            FormBorderStyle = FormBorderStyle.None;
            Name = "FrmSearch";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.Manual;
            Text = "FrmSearch";
            Load += FrmSearch_Load;
            ((System.ComponentModel.ISupportInitialize)Dgv).EndInit();
            PnHeader.ResumeLayout(false);
            PnHeader.PerformLayout();
            PnFooter.ResumeLayout(false);
            PnFooter.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView Dgv;
        private Panel PnHeader;
        private Panel PnFooter;
        private Label LblTitulo;
        private Label LblRowCount;
    }
}
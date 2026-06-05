using DocumentFormat.OpenXml.Wordprocessing;

namespace Mozo.Control
{
    partial class MzGrid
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

        #region Component Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify 
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Dgv = new DataGridView();
            PnHeader = new Panel();
            LblTitulo = new Label();
            LblPage = new Label();
            PnFooter = new Panel();
            BtnActualiza = new Button();
            BtnFirst = new Button();
            BtnPrevius = new Button();
            BtnNext = new Button();
            BtnLast = new Button();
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
            Dgv.Size = new Size(500, 250);
            Dgv.TabIndex = 2;
            Dgv.DataBindingComplete += Dgv_DataBindingComplete;
            // 
            // PnHeader
            // 
            PnHeader.BorderStyle = BorderStyle.FixedSingle;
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
            LblTitulo.Font = new System.Drawing.Font("Verdana", 12F, FontStyle.Bold, GraphicsUnit.Point);
            LblTitulo.ForeColor = System.Drawing.Color.Gray;
            LblTitulo.Location = new Point(0, 0);
            LblTitulo.Name = "LblTitulo";
            LblTitulo.Size = new Size(26, 18);
            LblTitulo.TabIndex = 0;
            LblTitulo.Text = "...";
            // 
            // LblPage
            // 
            LblPage.Font = new System.Drawing.Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);
            LblPage.Location = new Point(240, 0);
            LblPage.Name = "LblPage";
            LblPage.Size = new Size(100, 28);
            LblPage.TabIndex = 0;
            LblPage.Text = "0";
            LblPage.TextAlign = ContentAlignment.MiddleLeft;
            LblPage.Visible = false;
            // 
            // PnFooter
            // 
            PnFooter.BorderStyle = BorderStyle.FixedSingle;
            PnFooter.Controls.Add(BtnActualiza);
            PnFooter.Controls.Add(BtnFirst);
            PnFooter.Controls.Add(BtnPrevius);
            PnFooter.Controls.Add(LblPage);
            PnFooter.Controls.Add(BtnNext);
            PnFooter.Controls.Add(BtnLast);
            PnFooter.Controls.Add(LblRowCount);
            PnFooter.Dock = DockStyle.Bottom;
            PnFooter.Font = new System.Drawing.Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);
            PnFooter.Location = new Point(0, 305);
            PnFooter.Name = "PnFooter";
            PnFooter.Size = new Size(500, 30);
            PnFooter.TabIndex = 0;
            // 
            // BtnActualiza
            // 
            BtnActualiza.BackgroundImage = Properties.Resources.Refresh;
            BtnActualiza.BackgroundImageLayout = ImageLayout.Zoom;
            BtnActualiza.Dock = DockStyle.Right;
            BtnActualiza.Font = new System.Drawing.Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnActualiza.Location = new Point(470, 0);
            BtnActualiza.Margin = new Padding(0);
            BtnActualiza.Name = "BtnActualiza";
            BtnActualiza.Size = new Size(28, 28);
            BtnActualiza.TabIndex = 1000;
            // 
            // BtnFirst
            // 
            BtnFirst.BackgroundImage = Properties.Resources.First;
            BtnFirst.BackgroundImageLayout = ImageLayout.Zoom;
            BtnFirst.Font = new System.Drawing.Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnFirst.Location = new Point(240, 0);
            BtnFirst.Margin = new Padding(0);
            BtnFirst.Name = "BtnFirst";
            BtnFirst.Size = new Size(28, 28);
            BtnFirst.TabIndex = 1001;
            BtnFirst.Visible = false;
            // 
            // BtnPrevius
            // 
            BtnPrevius.BackgroundImage = Properties.Resources.Previus;
            BtnPrevius.BackgroundImageLayout = ImageLayout.Zoom;
            BtnPrevius.Font = new System.Drawing.Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnPrevius.Location = new Point(240, 0);
            BtnPrevius.Margin = new Padding(0);
            BtnPrevius.Name = "BtnPrevius";
            BtnPrevius.Size = new Size(28, 28);
            BtnPrevius.TabIndex = 1002;
            BtnPrevius.Visible = false;
            // 
            // BtnNext
            // 
            BtnNext.BackgroundImage = Properties.Resources.Next;
            BtnNext.BackgroundImageLayout = ImageLayout.Zoom;
            BtnNext.Font = new System.Drawing.Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnNext.Location = new Point(240, 0);
            BtnNext.Margin = new Padding(0);
            BtnNext.Name = "BtnNext";
            BtnNext.Size = new Size(28, 28);
            BtnNext.TabIndex = 1003;
            BtnNext.Visible = false;
            // 
            // BtnLast
            // 
            BtnLast.BackgroundImage = Properties.Resources.Last;
            BtnLast.BackgroundImageLayout = ImageLayout.Zoom;
            BtnLast.Font = new System.Drawing.Font("Tahoma", 8.25F, FontStyle.Regular, GraphicsUnit.Point);
            BtnLast.Location = new Point(240, 0);
            BtnLast.Margin = new Padding(0);
            BtnLast.Name = "BtnLast";
            BtnLast.Size = new Size(28, 28);
            BtnLast.TabIndex = 1004;
            BtnLast.Visible = false;
            // 
            // LblRowCount
            // 
            LblRowCount.Font = new System.Drawing.Font("Tahoma", 9F, FontStyle.Regular, GraphicsUnit.Point);
            LblRowCount.Location = new Point(0, 0);
            LblRowCount.Name = "LblRowCount";
            LblRowCount.Size = new Size(100, 28);
            LblRowCount.TabIndex = 0;
            LblRowCount.Text = "0";
            LblRowCount.TextAlign = ContentAlignment.MiddleLeft;
            // 
            // MzGrid
            // 
            AutoScaleMode = AutoScaleMode.Inherit;
            Controls.Add(PnFooter);
            Controls.Add(PnHeader);
            Controls.Add(Dgv);
            Margin = new Padding(0);
            Name = "MzGrid";
            Size = new Size(500, 335);
            ((System.ComponentModel.ISupportInitialize)Dgv).EndInit();
            PnHeader.ResumeLayout(false);
            PnHeader.PerformLayout();
            PnFooter.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private DataGridView Dgv;
        private Panel PnHeader;
        private Panel PnFooter;
        private Label LblTitulo;
        private Label LblRowCount;
        private Label LblPage;
        private Button BtnActualiza;


        public Button BtnFirst;
        public Button BtnPrevius;
        public Button BtnNext;
        public Button BtnLast;

        //private Button BtnNuevo;
        //private Button BtnBusca;


    }
}
namespace Logistica.Credito.Plano
{
    partial class FrmGraphics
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmGraphics));
            Picture = new PictureBox();
            StatusStrip = new StatusStrip();
            StatusLabelCoordenada = new ToolStripStatusLabel();
            VS = new VScrollBar();
            HS = new HScrollBar();
            popup = new ContextMenuStrip(components);
            cancelToolStripMenuItem = new ToolStripMenuItem();
            CloseBoundary = new ToolStripMenuItem();
            TabCommand = new TabControl();
            TabDrawing = new TabPage();
            TSDrawing = new ToolStrip();
            BtnArc = new ToolStripSplitButton();
            BtnArc1 = new ToolStripMenuItem();
            BtnArc2 = new ToolStripMenuItem();
            BtnArc3 = new ToolStripMenuItem();
            BtnArc4 = new ToolStripMenuItem();
            BtnArc5 = new ToolStripMenuItem();
            BtnArc6 = new ToolStripMenuItem();
            BtnArc7 = new ToolStripMenuItem();
            BtnCircle = new ToolStripSplitButton();
            BtnCircle1 = new ToolStripMenuItem();
            BtnCircle2 = new ToolStripMenuItem();
            BtnCircle3 = new ToolStripMenuItem();
            BtnCircle4 = new ToolStripMenuItem();
            BtnEllipse = new ToolStripSplitButton();
            BtnEllipse1 = new ToolStripMenuItem();
            BtnEllipse2 = new ToolStripMenuItem();
            BtnLine = new ToolStripButton();
            BtnPolyline = new ToolStripButton();
            BtnPoligon = new ToolStripButton();
            BtnPoint = new ToolStripButton();
            BtnRectangle = new ToolStripButton();
            toolStripSeparator1 = new ToolStripSeparator();
            BtnZoomIn = new ToolStripButton();
            BtnZoomOut = new ToolStripButton();
            BtnZoomWin = new ToolStripButton();
            TabModify = new TabPage();
            TSModify = new ToolStrip();
            BtnCopy = new ToolStripButton();
            BtnMove = new ToolStripButton();
            BtnRotate = new ToolStripButton();
            BtnMirror = new ToolStripButton();
            BtnScale = new ToolStripButton();
            BtnDelete = new ToolStripButton();
            TabAnotate = new TabPage();
            TSAnotation = new ToolStrip();
            BtnText = new ToolStripButton();
            ((System.ComponentModel.ISupportInitialize)Picture).BeginInit();
            StatusStrip.SuspendLayout();
            popup.SuspendLayout();
            TabCommand.SuspendLayout();
            TabDrawing.SuspendLayout();
            TSDrawing.SuspendLayout();
            TabModify.SuspendLayout();
            TSModify.SuspendLayout();
            TabAnotate.SuspendLayout();
            TSAnotation.SuspendLayout();
            SuspendLayout();
            // 
            // Picture
            // 
            Picture.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            Picture.Location = new Point(0, 73);
            Picture.Name = "Picture";
            Picture.Size = new Size(1105, 485);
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
            VS.Location = new Point(1108, 73);
            VS.Name = "VS";
            VS.Size = new Size(17, 485);
            VS.TabIndex = 84;
            VS.Scroll += VS_Scroll;
            // 
            // HS
            // 
            HS.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            HS.Location = new Point(0, 561);
            HS.Name = "HS";
            HS.Size = new Size(1105, 17);
            HS.TabIndex = 85;
            HS.Scroll += HS_Scroll;
            // 
            // popup
            // 
            popup.Items.AddRange(new ToolStripItem[] { cancelToolStripMenuItem, CloseBoundary });
            popup.Name = "contextMenuStrip1";
            popup.Size = new Size(111, 48);
            // 
            // cancelToolStripMenuItem
            // 
            cancelToolStripMenuItem.Name = "cancelToolStripMenuItem";
            cancelToolStripMenuItem.Size = new Size(110, 22);
            cancelToolStripMenuItem.Text = "Cancel";
            // 
            // CloseBoundary
            // 
            CloseBoundary.Name = "CloseBoundary";
            CloseBoundary.Size = new Size(110, 22);
            CloseBoundary.Text = "Close";
            CloseBoundary.Click += CloseBoundary_Click;
            // 
            // TabCommand
            // 
            TabCommand.Controls.Add(TabDrawing);
            TabCommand.Controls.Add(TabModify);
            TabCommand.Controls.Add(TabAnotate);
            TabCommand.Location = new Point(0, 0);
            TabCommand.Name = "TabCommand";
            TabCommand.SelectedIndex = 0;
            TabCommand.Size = new Size(1105, 75);
            TabCommand.TabIndex = 91;
            // 
            // TabDrawing
            // 
            TabDrawing.Controls.Add(TSDrawing);
            TabDrawing.Location = new Point(4, 27);
            TabDrawing.Name = "TabDrawing";
            TabDrawing.Padding = new Padding(3);
            TabDrawing.Size = new Size(1097, 44);
            TabDrawing.TabIndex = 0;
            TabDrawing.Text = "Drawing";
            TabDrawing.UseVisualStyleBackColor = true;
            // 
            // TSDrawing
            // 
            TSDrawing.Font = new Font("SansSerif", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point);
            TSDrawing.Items.AddRange(new ToolStripItem[] { BtnArc, BtnCircle, BtnEllipse, BtnLine, BtnPolyline, BtnPoligon, BtnPoint, BtnRectangle, toolStripSeparator1, BtnZoomIn, BtnZoomOut, BtnZoomWin });
            TSDrawing.Location = new Point(3, 3);
            TSDrawing.Name = "TSDrawing";
            TSDrawing.Size = new Size(1091, 40);
            TSDrawing.TabIndex = 91;
            TSDrawing.Text = "Drawing";
            // 
            // BtnArc
            // 
            BtnArc.DropDownItems.AddRange(new ToolStripItem[] { BtnArc1, BtnArc2, BtnArc3, BtnArc4, BtnArc5, BtnArc6, BtnArc7 });
            BtnArc.Font = new Font("SansSerif", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point);
            BtnArc.Image = (Image)resources.GetObject("BtnArc.Image");
            BtnArc.ImageTransparentColor = Color.Magenta;
            BtnArc.Name = "BtnArc";
            BtnArc.Size = new Size(47, 37);
            BtnArc.Text = "Arc";
            BtnArc.TextAlign = ContentAlignment.TopCenter;
            BtnArc.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // BtnArc1
            // 
            BtnArc1.Name = "BtnArc1";
            BtnArc1.Size = new Size(211, 22);
            BtnArc1.Text = "3 Point";
            BtnArc1.Click += BtnArc1_Click;
            // 
            // BtnArc2
            // 
            BtnArc2.Name = "BtnArc2";
            BtnArc2.Size = new Size(211, 22);
            BtnArc2.Text = "Star - Center - End";
            BtnArc2.Click += BtnArc2_Click;
            // 
            // BtnArc3
            // 
            BtnArc3.Name = "BtnArc3";
            BtnArc3.Size = new Size(211, 22);
            BtnArc3.Text = "Center - Star - End";
            BtnArc3.Click += BtnArc3_Click;
            // 
            // BtnArc4
            // 
            BtnArc4.Name = "BtnArc4";
            BtnArc4.Size = new Size(211, 22);
            BtnArc4.Text = "Center, Start, Angle";
            BtnArc4.Click += BtnArc4_Click;
            // 
            // BtnArc5
            // 
            BtnArc5.Name = "BtnArc5";
            BtnArc5.Size = new Size(211, 22);
            BtnArc5.Text = "Center, Start, Length";
            BtnArc5.Click += BtnArc5_Click;
            // 
            // BtnArc6
            // 
            BtnArc6.Name = "BtnArc6";
            BtnArc6.Size = new Size(211, 22);
            BtnArc6.Text = "Start, End, Angle";
            BtnArc6.Click += BtnArc6_Click;
            // 
            // BtnArc7
            // 
            BtnArc7.Name = "BtnArc7";
            BtnArc7.Size = new Size(211, 22);
            BtnArc7.Text = "Start, Center, Length";
            BtnArc7.Click += BtnArc7_Click;
            // 
            // BtnCircle
            // 
            BtnCircle.DropDownItems.AddRange(new ToolStripItem[] { BtnCircle1, BtnCircle2, BtnCircle3, BtnCircle4 });
            BtnCircle.Image = (Image)resources.GetObject("BtnCircle.Image");
            BtnCircle.ImageTransparentColor = Color.Magenta;
            BtnCircle.Name = "BtnCircle";
            BtnCircle.Size = new Size(62, 37);
            BtnCircle.Text = "Circle";
            BtnCircle.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // BtnCircle1
            // 
            BtnCircle1.Name = "BtnCircle1";
            BtnCircle1.Size = new Size(187, 22);
            BtnCircle1.Text = "Center - Radius";
            BtnCircle1.Click += BtnCircle1_Click;
            // 
            // BtnCircle2
            // 
            BtnCircle2.Name = "BtnCircle2";
            BtnCircle2.Size = new Size(187, 22);
            BtnCircle2.Text = "Center, Diameter";
            BtnCircle2.Click += BtnCircle2_Click;
            // 
            // BtnCircle3
            // 
            BtnCircle3.Name = "BtnCircle3";
            BtnCircle3.Size = new Size(187, 22);
            BtnCircle3.Text = "3 Point";
            BtnCircle3.Click += BtnCircle3_Click;
            // 
            // BtnCircle4
            // 
            BtnCircle4.Name = "BtnCircle4";
            BtnCircle4.Size = new Size(187, 22);
            BtnCircle4.Text = "2 Point";
            BtnCircle4.Click += BtnCircle4_Click;
            // 
            // BtnEllipse
            // 
            BtnEllipse.DropDownItems.AddRange(new ToolStripItem[] { BtnEllipse1, BtnEllipse2 });
            BtnEllipse.Image = (Image)resources.GetObject("BtnEllipse.Image");
            BtnEllipse.ImageTransparentColor = Color.Magenta;
            BtnEllipse.Name = "BtnEllipse";
            BtnEllipse.Size = new Size(67, 37);
            BtnEllipse.Text = "Ellipse";
            BtnEllipse.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // BtnEllipse1
            // 
            BtnEllipse1.Name = "BtnEllipse1";
            BtnEllipse1.Size = new Size(156, 22);
            BtnEllipse1.Text = "Full Elipse";
            BtnEllipse1.Click += BtnEllipse1_Click;
            // 
            // BtnEllipse2
            // 
            BtnEllipse2.Name = "BtnEllipse2";
            BtnEllipse2.Size = new Size(156, 22);
            BtnEllipse2.Text = "Elliptical Arc";
            BtnEllipse2.Click += BtnEllipse2_Click;
            // 
            // BtnLine
            // 
            BtnLine.Image = (Image)resources.GetObject("BtnLine.Image");
            BtnLine.ImageTransparentColor = Color.Magenta;
            BtnLine.Name = "BtnLine";
            BtnLine.Size = new Size(39, 37);
            BtnLine.Text = "Line";
            BtnLine.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnLine.Click += BtnLine_Click;
            // 
            // BtnPolyline
            // 
            BtnPolyline.Image = (Image)resources.GetObject("BtnPolyline.Image");
            BtnPolyline.ImageTransparentColor = Color.Magenta;
            BtnPolyline.Name = "BtnPolyline";
            BtnPolyline.Size = new Size(63, 37);
            BtnPolyline.Text = "Polyline";
            BtnPolyline.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnPolyline.Click += BtnPolyline_Click;
            // 
            // BtnPoligon
            // 
            BtnPoligon.Image = (Image)resources.GetObject("BtnPoligon.Image");
            BtnPoligon.ImageTransparentColor = Color.Magenta;
            BtnPoligon.Name = "BtnPoligon";
            BtnPoligon.Size = new Size(60, 37);
            BtnPoligon.Text = "Poligon";
            BtnPoligon.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnPoligon.Click += BtnPoligon_Click;
            // 
            // BtnPoint
            // 
            BtnPoint.Image = (Image)resources.GetObject("BtnPoint.Image");
            BtnPoint.ImageTransparentColor = Color.Magenta;
            BtnPoint.Name = "BtnPoint";
            BtnPoint.Size = new Size(45, 37);
            BtnPoint.Text = "Point";
            BtnPoint.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnPoint.Click += BtnPoint_Click;
            // 
            // BtnRectangle
            // 
            BtnRectangle.Image = (Image)resources.GetObject("BtnRectangle.Image");
            BtnRectangle.ImageTransparentColor = Color.Magenta;
            BtnRectangle.Name = "BtnRectangle";
            BtnRectangle.Size = new Size(78, 37);
            BtnRectangle.Text = "Rectangle";
            BtnRectangle.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnRectangle.Click += BtnRectangle_Click;
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(6, 40);
            // 
            // BtnZoomIn
            // 
            BtnZoomIn.Font = new Font("SansSerif", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point);
            BtnZoomIn.Image = (Image)resources.GetObject("BtnZoomIn.Image");
            BtnZoomIn.ImageTransparentColor = Color.Magenta;
            BtnZoomIn.Name = "BtnZoomIn";
            BtnZoomIn.Size = new Size(65, 37);
            BtnZoomIn.Text = "Zoom In";
            BtnZoomIn.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnZoomIn.Click += BtnZoomIn_Click;
            // 
            // BtnZoomOut
            // 
            BtnZoomOut.Font = new Font("SansSerif", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point);
            BtnZoomOut.Image = (Image)resources.GetObject("BtnZoomOut.Image");
            BtnZoomOut.ImageTransparentColor = Color.Magenta;
            BtnZoomOut.Name = "BtnZoomOut";
            BtnZoomOut.Size = new Size(77, 37);
            BtnZoomOut.Text = "Zoom Out";
            BtnZoomOut.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnZoomOut.Click += BtnZoomOut_Click;
            // 
            // BtnZoomWin
            // 
            BtnZoomWin.Font = new Font("SansSerif", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point);
            BtnZoomWin.Image = (Image)resources.GetObject("BtnZoomWin.Image");
            BtnZoomWin.ImageTransparentColor = Color.Magenta;
            BtnZoomWin.Name = "BtnZoomWin";
            BtnZoomWin.Size = new Size(78, 37);
            BtnZoomWin.Text = "Zoom Win";
            BtnZoomWin.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnZoomWin.Click += BtnZoomWin_Click;
            // 
            // TabModify
            // 
            TabModify.Controls.Add(TSModify);
            TabModify.Location = new Point(4, 24);
            TabModify.Name = "TabModify";
            TabModify.Padding = new Padding(3);
            TabModify.Size = new Size(1097, 47);
            TabModify.TabIndex = 1;
            TabModify.Text = "Modify";
            TabModify.UseVisualStyleBackColor = true;
            // 
            // TSModify
            // 
            TSModify.Font = new Font("SansSerif", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point);
            TSModify.Items.AddRange(new ToolStripItem[] { BtnCopy, BtnMove, BtnRotate, BtnMirror, BtnScale, BtnDelete });
            TSModify.Location = new Point(3, 3);
            TSModify.Name = "TSModify";
            TSModify.Size = new Size(1091, 40);
            TSModify.TabIndex = 92;
            TSModify.Text = "Modify";
            TSModify.Click += BtnCopy_Click;
            // 
            // BtnCopy
            // 
            BtnCopy.Image = (Image)resources.GetObject("BtnCopy.Image");
            BtnCopy.ImageTransparentColor = Color.Magenta;
            BtnCopy.Name = "BtnCopy";
            BtnCopy.Size = new Size(47, 37);
            BtnCopy.Text = "Copy";
            BtnCopy.TextImageRelation = TextImageRelation.ImageAboveText;
            // 
            // BtnMove
            // 
            BtnMove.Image = (Image)resources.GetObject("BtnMove.Image");
            BtnMove.ImageTransparentColor = Color.Magenta;
            BtnMove.Name = "BtnMove";
            BtnMove.Size = new Size(48, 37);
            BtnMove.Text = "Move";
            BtnMove.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnMove.Click += BtnMove_Click;
            // 
            // BtnRotate
            // 
            BtnRotate.Image = (Image)resources.GetObject("BtnRotate.Image");
            BtnRotate.ImageTransparentColor = Color.Magenta;
            BtnRotate.Name = "BtnRotate";
            BtnRotate.Size = new Size(55, 37);
            BtnRotate.Text = "Rotate";
            BtnRotate.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnRotate.Click += BtnRotate_Click;
            // 
            // BtnMirror
            // 
            BtnMirror.Image = (Image)resources.GetObject("BtnMirror.Image");
            BtnMirror.ImageTransparentColor = Color.Magenta;
            BtnMirror.Name = "BtnMirror";
            BtnMirror.Size = new Size(50, 37);
            BtnMirror.Text = "Mirror";
            BtnMirror.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnMirror.Click += BtnMirror_Click;
            // 
            // BtnScale
            // 
            BtnScale.Image = (Image)resources.GetObject("BtnScale.Image");
            BtnScale.ImageTransparentColor = Color.Magenta;
            BtnScale.Name = "BtnScale";
            BtnScale.Size = new Size(49, 37);
            BtnScale.Text = "Scale";
            BtnScale.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnScale.Click += BtnScale_Click;
            // 
            // BtnDelete
            // 
            BtnDelete.Image = (Image)resources.GetObject("BtnDelete.Image");
            BtnDelete.ImageTransparentColor = Color.Magenta;
            BtnDelete.Name = "BtnDelete";
            BtnDelete.Size = new Size(54, 37);
            BtnDelete.Text = "Delete";
            BtnDelete.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnDelete.Click += BtnDelete_Click;
            // 
            // TabAnotate
            // 
            TabAnotate.Controls.Add(TSAnotation);
            TabAnotate.Location = new Point(4, 24);
            TabAnotate.Name = "TabAnotate";
            TabAnotate.Size = new Size(1097, 47);
            TabAnotate.TabIndex = 2;
            TabAnotate.Text = "Anotate";
            TabAnotate.UseVisualStyleBackColor = true;
            // 
            // TSAnotation
            // 
            TSAnotation.Font = new Font("SansSerif", 11.2499981F, FontStyle.Regular, GraphicsUnit.Point);
            TSAnotation.Items.AddRange(new ToolStripItem[] { BtnText });
            TSAnotation.Location = new Point(0, 0);
            TSAnotation.Name = "TSAnotation";
            TSAnotation.Size = new Size(1097, 40);
            TSAnotation.TabIndex = 92;
            TSAnotation.Text = "TSAnotate";
            // 
            // BtnText
            // 
            BtnText.Image = (Image)resources.GetObject("BtnText.Image");
            BtnText.ImageTransparentColor = Color.Magenta;
            BtnText.Name = "BtnText";
            BtnText.Size = new Size(52, 37);
            BtnText.Text = "Single";
            BtnText.TextImageRelation = TextImageRelation.ImageAboveText;
            BtnText.Click += BtnText_Click;
            // 
            // FrmGraphics
            // 
            AutoScaleDimensions = new SizeF(9F, 18F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1122, 602);
            Controls.Add(TabCommand);
            Controls.Add(HS);
            Controls.Add(VS);
            Controls.Add(StatusStrip);
            Controls.Add(Picture);
            Font = new Font("Verdana", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(4);
            Name = "FrmGraphics";
            Text = "Plano";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)Picture).EndInit();
            StatusStrip.ResumeLayout(false);
            StatusStrip.PerformLayout();
            popup.ResumeLayout(false);
            TabCommand.ResumeLayout(false);
            TabDrawing.ResumeLayout(false);
            TabDrawing.PerformLayout();
            TSDrawing.ResumeLayout(false);
            TSDrawing.PerformLayout();
            TabModify.ResumeLayout(false);
            TabModify.PerformLayout();
            TSModify.ResumeLayout(false);
            TSModify.PerformLayout();
            TabAnotate.ResumeLayout(false);
            TabAnotate.PerformLayout();
            TSAnotation.ResumeLayout(false);
            TSAnotation.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox Picture;
        private StatusStrip StatusStrip;
        private ToolStripStatusLabel StatusLabelCoordenada;
        private VScrollBar VS;
        private HScrollBar HS;
        private ContextMenuStrip popup;
        private ToolStripMenuItem cancelToolStripMenuItem;
        private ToolStripMenuItem CloseBoundary;
        private TabControl TabCommand;
        private TabPage TabDrawing;
        private TabPage TabModify;
        private TabPage TabAnotate;
        private ToolStrip TSDrawing;
        private ToolStripSplitButton BtnArc;
        private ToolStripMenuItem BtnArc1;
        private ToolStripMenuItem BtnArc2;
        private ToolStripMenuItem BtnArc3;
        private ToolStripMenuItem BtnArc4;
        private ToolStripMenuItem BtnArc5;
        private ToolStripMenuItem BtnArc6;
        private ToolStripMenuItem BtnArc7;
        private ToolStripSplitButton BtnCircle;
        private ToolStripMenuItem BtnCircle1;
        private ToolStripMenuItem BtnCircle2;
        private ToolStripMenuItem BtnCircle3;
        private ToolStripMenuItem BtnCircle4;
        private ToolStripSplitButton BtnEllipse;
        private ToolStripMenuItem BtnEllipse1;
        private ToolStripMenuItem BtnEllipse2;
        private ToolStripButton BtnLine;
        private ToolStripButton BtnPolyline;
        private ToolStripButton BtnPoligon;
        private ToolStripButton BtnPoint;
        private ToolStripButton BtnRectangle;
        private ToolStripSeparator toolStripSeparator1;
        private ToolStripButton BtnZoomIn;
        private ToolStripButton BtnZoomOut;
        private ToolStripButton BtnZoomWin;
        private ToolStrip TSModify;
        private ToolStripSplitButton toolStripSplitButton1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem toolStripMenuItem2;
        private ToolStripMenuItem toolStripMenuItem3;
        private ToolStripMenuItem toolStripMenuItem4;
        private ToolStripMenuItem toolStripMenuItem5;
        private ToolStripMenuItem toolStripMenuItem6;
        private ToolStripMenuItem toolStripMenuItem7;
        private ToolStripSplitButton toolStripSplitButton2;
        private ToolStripMenuItem toolStripMenuItem8;
        private ToolStripMenuItem toolStripMenuItem9;
        private ToolStripMenuItem toolStripMenuItem10;
        private ToolStripMenuItem toolStripMenuItem11;
        private ToolStripSplitButton toolStripSplitButton3;
        private ToolStripMenuItem toolStripMenuItem12;
        private ToolStripMenuItem toolStripMenuItem13;
        private ToolStripButton BtnScale;
        private ToolStripButton toolStripButton2;
        private ToolStripButton toolStripButton3;
        private ToolStripButton toolStripButton4;
        private ToolStripButton toolStripButton5;
        private ToolStripSeparator toolStripSeparator3;
        private ToolStripButton toolStripButton6;
        private ToolStripButton toolStripButton7;
        private ToolStripButton toolStripButton8;
        private ToolStripSeparator toolStripSeparator4;
        private ToolStripButton toolStripButton9;
        private ToolStripButton toolStripButton10;
        private ToolStripButton toolStripButton11;
        private ToolStripButton toolStripButton12;
        private ToolStrip TSAnotation;
        private ToolStripSplitButton toolStripSplitButton4;
        private ToolStripMenuItem toolStripMenuItem14;
        private ToolStripMenuItem toolStripMenuItem15;
        private ToolStripMenuItem toolStripMenuItem16;
        private ToolStripMenuItem toolStripMenuItem17;
        private ToolStripMenuItem toolStripMenuItem18;
        private ToolStripMenuItem toolStripMenuItem19;
        private ToolStripMenuItem toolStripMenuItem20;
        private ToolStripSplitButton toolStripSplitButton5;
        private ToolStripMenuItem toolStripMenuItem21;
        private ToolStripMenuItem toolStripMenuItem22;
        private ToolStripMenuItem toolStripMenuItem23;
        private ToolStripMenuItem toolStripMenuItem24;
        private ToolStripSplitButton toolStripSplitButton6;
        private ToolStripMenuItem toolStripMenuItem25;
        private ToolStripMenuItem toolStripMenuItem26;
        private ToolStripButton toolStripButton14;
        private ToolStripButton toolStripButton15;
        private ToolStripButton toolStripButton16;
        private ToolStripButton toolStripButton17;
        private ToolStripButton toolStripButton18;
        private ToolStripSeparator toolStripSeparator5;
        private ToolStripButton toolStripButton19;
        private ToolStripButton toolStripButton20;
        private ToolStripButton toolStripButton21;
        private ToolStripSeparator toolStripSeparator6;
        private ToolStripButton toolStripButton22;
        private ToolStripButton toolStripButton23;
        private ToolStripButton toolStripButton24;
        private ToolStripButton toolStripButton25;
        private ToolStripButton BtnText;
        private ToolStripButton BtnCopy;
        private ToolStripButton BtnMove;
        private ToolStripButton BtnRotate;
        private ToolStripButton BtnMirror;
        private ToolStripButton BtnDelete;
    }
}
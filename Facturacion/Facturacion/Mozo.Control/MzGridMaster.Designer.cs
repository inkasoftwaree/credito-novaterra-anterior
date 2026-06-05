namespace Mozo.Control
{
    partial class MzGridMaster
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MzGridMaster));
            RowHeaderIconList = new ImageList(components);
            ((System.ComponentModel.ISupportInitialize)this).BeginInit();
            SuspendLayout();
            // 
            // RowHeaderIconList
            // 
            RowHeaderIconList.ColorDepth = ColorDepth.Depth8Bit;
            RowHeaderIconList.ImageStream = (ImageListStreamer)resources.GetObject("RowHeaderIconList.ImageStream");
            RowHeaderIconList.TransparentColor = Color.Transparent;
            RowHeaderIconList.Images.SetKeyName(0, "expand.png");
            RowHeaderIconList.Images.SetKeyName(1, "collapse.png");
            // 
            // MzGridMaster
            // 
            RowTemplate.Height = 25;
            Margin = new Padding(0);
            
            ((System.ComponentModel.ISupportInitialize)this).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private ImageList RowHeaderIconList;
    }
}

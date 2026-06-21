namespace CryptoMonitor
{
    partial class ImagePreviewForm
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
            pctImage = new PictureBox();
            ((System.ComponentModel.ISupportInitialize)pctImage).BeginInit();
            SuspendLayout();
            // 
            // pctImage
            // 
            pctImage.Dock = DockStyle.Fill;
            pctImage.Location = new Point(0, 0);
            pctImage.Name = "pctImage";
            pctImage.Size = new Size(800, 450);
            pctImage.SizeMode = PictureBoxSizeMode.Zoom;
            pctImage.TabIndex = 0;
            pctImage.TabStop = false;
            pctImage.DoubleClick += pctImage_DoubleClick;
            // 
            // ImagePreviewForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(pctImage);
            MinimizeBox = false;
            Name = "ImagePreviewForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "ImagePreviwForm";
            WindowState = FormWindowState.Maximized;
            ((System.ComponentModel.ISupportInitialize)pctImage).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pctImage;
    }
}
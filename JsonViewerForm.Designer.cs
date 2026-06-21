namespace CryptoMonitor
{
    partial class JsonViewerForm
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
            txtJson = new TextBox();
            SuspendLayout();
            // 
            // txtJson
            // 
            txtJson.Dock = DockStyle.Fill;
            txtJson.Font = new Font("Consolas", 10.125F, FontStyle.Regular, GraphicsUnit.Point, 204);
            txtJson.Location = new Point(0, 0);
            txtJson.Multiline = true;
            txtJson.Name = "txtJson";
            txtJson.ReadOnly = true;
            txtJson.ScrollBars = ScrollBars.Both;
            txtJson.Size = new Size(774, 629);
            txtJson.TabIndex = 0;
            txtJson.WordWrap = false;
            // 
            // JsonViewerForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(774, 629);
            Controls.Add(txtJson);
            MinimizeBox = false;
            Name = "JsonViewerForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "JsonViewerForm";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtJson;
    }
}
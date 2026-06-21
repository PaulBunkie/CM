namespace CryptoMonitor
{
    partial class CoinEditForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(CoinEditForm));
            pnlTop = new Panel();
            btnGetPrice = new Button();
            gbDate = new GroupBox();
            txtCreatedDate = new TextBox();
            lblCreatedDate = new Label();
            txtLastDate = new TextBox();
            lblLastDate = new Label();
            txtAlertDate = new TextBox();
            lblAlertDate = new Label();
            cmbStatus = new ComboBox();
            lblStatus = new Label();
            cmbType = new ComboBox();
            lblType = new Label();
            cmbDirection = new ComboBox();
            lblDirection = new Label();
            txtPrice = new TextBox();
            lblPrice = new Label();
            txtAlertPrice = new TextBox();
            lblAlertPrice = new Label();
            txtDescription = new TextBox();
            lblDescription = new Label();
            txtSymbol = new TextBox();
            lblSymbol = new Label();
            cmbExchange = new ComboBox();
            lblExchange = new Label();
            txtID = new TextBox();
            lblId = new Label();
            pnlBottom = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            pnlCentral = new Panel();
            tabControl = new TabControl();
            tbpComment = new TabPage();
            txtComment = new TextBox();
            tbpImage = new TabPage();
            pctImage = new PictureBox();
            tsImage = new ToolStrip();
            tsbtpImageFile = new ToolStripButton();
            tsbtpImageBuffer = new ToolStripButton();
            tsbtpPreview = new ToolStripButton();
            tsbtpImageClear = new ToolStripButton();
            toolStripSeparator = new ToolStripSeparator();
            tlCaptionImagePath = new ToolStripLabel();
            tlImagePath = new ToolStripLabel();
            pnlTop.SuspendLayout();
            gbDate.SuspendLayout();
            pnlBottom.SuspendLayout();
            pnlCentral.SuspendLayout();
            tabControl.SuspendLayout();
            tbpComment.SuspendLayout();
            tbpImage.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pctImage).BeginInit();
            tsImage.SuspendLayout();
            SuspendLayout();
            // 
            // pnlTop
            // 
            pnlTop.Controls.Add(btnGetPrice);
            pnlTop.Controls.Add(gbDate);
            pnlTop.Controls.Add(cmbStatus);
            pnlTop.Controls.Add(lblStatus);
            pnlTop.Controls.Add(cmbType);
            pnlTop.Controls.Add(lblType);
            pnlTop.Controls.Add(cmbDirection);
            pnlTop.Controls.Add(lblDirection);
            pnlTop.Controls.Add(txtPrice);
            pnlTop.Controls.Add(lblPrice);
            pnlTop.Controls.Add(txtAlertPrice);
            pnlTop.Controls.Add(lblAlertPrice);
            pnlTop.Controls.Add(txtDescription);
            pnlTop.Controls.Add(lblDescription);
            pnlTop.Controls.Add(txtSymbol);
            pnlTop.Controls.Add(lblSymbol);
            pnlTop.Controls.Add(cmbExchange);
            pnlTop.Controls.Add(lblExchange);
            pnlTop.Controls.Add(txtID);
            pnlTop.Controls.Add(lblId);
            pnlTop.Dock = DockStyle.Top;
            pnlTop.Location = new Point(0, 0);
            pnlTop.Name = "pnlTop";
            pnlTop.Size = new Size(1174, 394);
            pnlTop.TabIndex = 0;
            // 
            // btnGetPrice
            // 
            btnGetPrice.Location = new Point(772, 125);
            btnGetPrice.Name = "btnGetPrice";
            btnGetPrice.Size = new Size(155, 46);
            btnGetPrice.TabIndex = 19;
            btnGetPrice.Text = "Обновить";
            btnGetPrice.UseVisualStyleBackColor = true;
            btnGetPrice.Click += btnGetPrice_Click;
            // 
            // gbDate
            // 
            gbDate.Controls.Add(txtCreatedDate);
            gbDate.Controls.Add(lblCreatedDate);
            gbDate.Controls.Add(txtLastDate);
            gbDate.Controls.Add(lblLastDate);
            gbDate.Controls.Add(txtAlertDate);
            gbDate.Controls.Add(lblAlertDate);
            gbDate.Dock = DockStyle.Bottom;
            gbDate.Location = new Point(0, 290);
            gbDate.Name = "gbDate";
            gbDate.Size = new Size(1174, 104);
            gbDate.TabIndex = 18;
            gbDate.TabStop = false;
            gbDate.Text = "Даты";
            // 
            // txtCreatedDate
            // 
            txtCreatedDate.Location = new Point(915, 41);
            txtCreatedDate.Name = "txtCreatedDate";
            txtCreatedDate.ReadOnly = true;
            txtCreatedDate.Size = new Size(235, 39);
            txtCreatedDate.TabIndex = 7;
            txtCreatedDate.TabStop = false;
            txtCreatedDate.Text = "2026-08-26 24:22:23";
            txtCreatedDate.TextAlign = HorizontalAlignment.Right;
            // 
            // lblCreatedDate
            // 
            lblCreatedDate.AutoSize = true;
            lblCreatedDate.Location = new Point(795, 41);
            lblCreatedDate.Name = "lblCreatedDate";
            lblCreatedDate.Size = new Size(120, 32);
            lblCreatedDate.TabIndex = 6;
            lblCreatedDate.Text = "создания:";
            // 
            // txtLastDate
            // 
            txtLastDate.Location = new Point(554, 37);
            txtLastDate.Name = "txtLastDate";
            txtLastDate.ReadOnly = true;
            txtLastDate.Size = new Size(235, 39);
            txtLastDate.TabIndex = 5;
            txtLastDate.TabStop = false;
            txtLastDate.Text = "2026-08-26 24:22:23";
            txtLastDate.TextAlign = HorizontalAlignment.Right;
            // 
            // lblLastDate
            // 
            lblLastDate.AutoSize = true;
            lblLastDate.Location = new Point(397, 41);
            lblLastDate.Name = "lblLastDate";
            lblLastDate.Size = new Size(154, 32);
            lblLastDate.TabIndex = 4;
            lblLastDate.Text = "обновления:";
            // 
            // txtAlertDate
            // 
            txtAlertDate.Location = new Point(149, 38);
            txtAlertDate.Name = "txtAlertDate";
            txtAlertDate.ReadOnly = true;
            txtAlertDate.Size = new Size(235, 39);
            txtAlertDate.TabIndex = 3;
            txtAlertDate.TabStop = false;
            txtAlertDate.Text = "2026-08-26 24:22:23";
            txtAlertDate.TextAlign = HorizontalAlignment.Right;
            // 
            // lblAlertDate
            // 
            lblAlertDate.AutoSize = true;
            lblAlertDate.Location = new Point(6, 41);
            lblAlertDate.Name = "lblAlertDate";
            lblAlertDate.Size = new Size(133, 32);
            lblAlertDate.TabIndex = 2;
            lblAlertDate.Text = "отработки:";
            // 
            // cmbStatus
            // 
            cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbStatus.Location = new Point(137, 248);
            cmbStatus.Name = "cmbStatus";
            cmbStatus.Size = new Size(250, 40);
            cmbStatus.TabIndex = 17;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(19, 248);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(89, 32);
            lblStatus.TabIndex = 16;
            lblStatus.Text = "Статус:";
            // 
            // cmbType
            // 
            cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbType.Location = new Point(592, 186);
            cmbType.Name = "cmbType";
            cmbType.Size = new Size(250, 40);
            cmbType.TabIndex = 15;
            // 
            // lblType
            // 
            lblType.AutoSize = true;
            lblType.Location = new Point(504, 189);
            lblType.Name = "lblType";
            lblType.Size = new Size(60, 32);
            lblType.TabIndex = 14;
            lblType.Text = "Тип:";
            // 
            // cmbDirection
            // 
            cmbDirection.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDirection.Location = new Point(190, 183);
            cmbDirection.Name = "cmbDirection";
            cmbDirection.Size = new Size(250, 40);
            cmbDirection.TabIndex = 13;
            // 
            // lblDirection
            // 
            lblDirection.AutoSize = true;
            lblDirection.Location = new Point(16, 186);
            lblDirection.Name = "lblDirection";
            lblDirection.Size = new Size(168, 32);
            lblDirection.TabIndex = 12;
            lblDirection.Text = "Направление:";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(554, 122);
            txtPrice.Name = "txtPrice";
            txtPrice.ReadOnly = true;
            txtPrice.Size = new Size(200, 39);
            txtPrice.TabIndex = 11;
            txtPrice.TabStop = false;
            // 
            // lblPrice
            // 
            lblPrice.AutoSize = true;
            lblPrice.Location = new Point(454, 128);
            lblPrice.Name = "lblPrice";
            lblPrice.Size = new Size(76, 32);
            lblPrice.TabIndex = 10;
            lblPrice.Text = "Цена:";
            // 
            // txtAlertPrice
            // 
            txtAlertPrice.Location = new Point(240, 122);
            txtAlertPrice.Name = "txtAlertPrice";
            txtAlertPrice.Size = new Size(200, 39);
            txtAlertPrice.TabIndex = 9;
            txtAlertPrice.TextChanged += txtAlertPrice_TextChanged;
            txtAlertPrice.KeyPress += txtAlertPrice_KeyPress;
            // 
            // lblAlertPrice
            // 
            lblAlertPrice.AutoSize = true;
            lblAlertPrice.Location = new Point(12, 125);
            lblAlertPrice.Name = "lblAlertPrice";
            lblAlertPrice.Size = new Size(173, 32);
            lblAlertPrice.TabIndex = 8;
            lblAlertPrice.Text = "Целевая цена:";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(504, 70);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(437, 39);
            txtDescription.TabIndex = 7;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Location = new Point(345, 70);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new Size(129, 32);
            lblDescription.TabIndex = 6;
            lblDescription.Text = "Описание:";
            // 
            // txtSymbol
            // 
            txtSymbol.CharacterCasing = CharacterCasing.Upper;
            txtSymbol.Location = new Point(122, 70);
            txtSymbol.Name = "txtSymbol";
            txtSymbol.Size = new Size(200, 39);
            txtSymbol.TabIndex = 5;
            txtSymbol.Leave += txtSymbol_Leave;
            // 
            // lblSymbol
            // 
            lblSymbol.AutoSize = true;
            lblSymbol.Location = new Point(12, 70);
            lblSymbol.Name = "lblSymbol";
            lblSymbol.Size = new Size(104, 32);
            lblSymbol.TabIndex = 4;
            lblSymbol.Text = "Монета:";
            // 
            // cmbExchange
            // 
            cmbExchange.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbExchange.Location = new Point(504, 12);
            cmbExchange.Name = "cmbExchange";
            cmbExchange.Size = new Size(250, 40);
            cmbExchange.TabIndex = 3;
            // 
            // lblExchange
            // 
            lblExchange.AutoSize = true;
            lblExchange.Location = new Point(345, 9);
            lblExchange.Name = "lblExchange";
            lblExchange.Size = new Size(91, 32);
            lblExchange.TabIndex = 2;
            lblExchange.Text = "Биржа:";
            // 
            // txtID
            // 
            txtID.Location = new Point(122, 6);
            txtID.Name = "txtID";
            txtID.ReadOnly = true;
            txtID.Size = new Size(200, 39);
            txtID.TabIndex = 1;
            txtID.TabStop = false;
            txtID.TextAlign = HorizontalAlignment.Right;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(12, 9);
            lblId.Name = "lblId";
            lblId.Size = new Size(42, 32);
            lblId.TabIndex = 0;
            lblId.Text = "ID:";
            // 
            // pnlBottom
            // 
            pnlBottom.Controls.Add(btnCancel);
            pnlBottom.Controls.Add(btnSave);
            pnlBottom.Dock = DockStyle.Bottom;
            pnlBottom.Location = new Point(0, 716);
            pnlBottom.Name = "pnlBottom";
            pnlBottom.Size = new Size(1174, 63);
            pnlBottom.TabIndex = 3;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(1001, 5);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 46);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(827, 5);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 46);
            btnSave.TabIndex = 2;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // pnlCentral
            // 
            pnlCentral.Controls.Add(tabControl);
            pnlCentral.Dock = DockStyle.Fill;
            pnlCentral.Location = new Point(0, 394);
            pnlCentral.Name = "pnlCentral";
            pnlCentral.Size = new Size(1174, 322);
            pnlCentral.TabIndex = 2;
            // 
            // tabControl
            // 
            tabControl.Controls.Add(tbpComment);
            tabControl.Controls.Add(tbpImage);
            tabControl.Dock = DockStyle.Fill;
            tabControl.Location = new Point(0, 0);
            tabControl.Name = "tabControl";
            tabControl.SelectedIndex = 0;
            tabControl.Size = new Size(1174, 322);
            tabControl.TabIndex = 0;
            // 
            // tbpComment
            // 
            tbpComment.Controls.Add(txtComment);
            tbpComment.Location = new Point(8, 46);
            tbpComment.Name = "tbpComment";
            tbpComment.Padding = new Padding(3);
            tbpComment.Size = new Size(1158, 268);
            tbpComment.TabIndex = 0;
            tbpComment.Text = "Комментарий";
            tbpComment.UseVisualStyleBackColor = true;
            // 
            // txtComment
            // 
            txtComment.Dock = DockStyle.Fill;
            txtComment.Location = new Point(3, 3);
            txtComment.Multiline = true;
            txtComment.Name = "txtComment";
            txtComment.Size = new Size(1152, 262);
            txtComment.TabIndex = 0;
            // 
            // tbpImage
            // 
            tbpImage.Controls.Add(pctImage);
            tbpImage.Controls.Add(tsImage);
            tbpImage.Location = new Point(8, 46);
            tbpImage.Name = "tbpImage";
            tbpImage.Padding = new Padding(3);
            tbpImage.Size = new Size(1158, 268);
            tbpImage.TabIndex = 1;
            tbpImage.Text = "Изображение";
            tbpImage.UseVisualStyleBackColor = true;
            // 
            // pctImage
            // 
            pctImage.Dock = DockStyle.Fill;
            pctImage.Location = new Point(3, 45);
            pctImage.Name = "pctImage";
            pctImage.Size = new Size(1152, 220);
            pctImage.SizeMode = PictureBoxSizeMode.Zoom;
            pctImage.TabIndex = 1;
            pctImage.TabStop = false;
            pctImage.DoubleClick += tsbtpPreview_Click;
            // 
            // tsImage
            // 
            tsImage.ImageScalingSize = new Size(32, 32);
            tsImage.Items.AddRange(new ToolStripItem[] { tsbtpImageFile, tsbtpImageBuffer, tsbtpPreview, tsbtpImageClear, toolStripSeparator, tlCaptionImagePath, tlImagePath });
            tsImage.Location = new Point(3, 3);
            tsImage.Name = "tsImage";
            tsImage.Size = new Size(1152, 42);
            tsImage.TabIndex = 0;
            tsImage.Text = "tsImage";
            // 
            // tsbtpImageFile
            // 
            tsbtpImageFile.BackColor = Color.Transparent;
            tsbtpImageFile.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbtpImageFile.Image = (Image)resources.GetObject("tsbtpImageFile.Image");
            tsbtpImageFile.ImageTransparentColor = Color.Magenta;
            tsbtpImageFile.Name = "tsbtpImageFile";
            tsbtpImageFile.Size = new Size(121, 36);
            tsbtpImageFile.Text = "Из файла";
            tsbtpImageFile.Click += tsbtpImageFile_Click;
            // 
            // tsbtpImageBuffer
            // 
            tsbtpImageBuffer.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbtpImageBuffer.Image = (Image)resources.GetObject("tsbtpImageBuffer.Image");
            tsbtpImageBuffer.ImageTransparentColor = Color.Magenta;
            tsbtpImageBuffer.Name = "tsbtpImageBuffer";
            tsbtpImageBuffer.Size = new Size(135, 36);
            tsbtpImageBuffer.Text = "Из буфера";
            tsbtpImageBuffer.Click += tsbtpImageBuffer_Click;
            // 
            // tsbtpPreview
            // 
            tsbtpPreview.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbtpPreview.Image = (Image)resources.GetObject("tsbtpPreview.Image");
            tsbtpPreview.ImageTransparentColor = Color.Magenta;
            tsbtpPreview.Name = "tsbtpPreview";
            tsbtpPreview.Size = new Size(129, 36);
            tsbtpPreview.Text = "Просмотр";
            tsbtpPreview.Click += tsbtpPreview_Click;
            // 
            // tsbtpImageClear
            // 
            tsbtpImageClear.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbtpImageClear.Image = (Image)resources.GetObject("tsbtpImageClear.Image");
            tsbtpImageClear.ImageTransparentColor = Color.Magenta;
            tsbtpImageClear.Name = "tsbtpImageClear";
            tsbtpImageClear.Size = new Size(121, 36);
            tsbtpImageClear.Text = "Очистить";
            tsbtpImageClear.Click += tsbtpImageClear_Click;
            // 
            // toolStripSeparator
            // 
            toolStripSeparator.Name = "toolStripSeparator";
            toolStripSeparator.Size = new Size(6, 42);
            // 
            // tlCaptionImagePath
            // 
            tlCaptionImagePath.Name = "tlCaptionImagePath";
            tlCaptionImagePath.Size = new Size(75, 36);
            tlCaptionImagePath.Text = "Файл:";
            // 
            // tlImagePath
            // 
            tlImagePath.AutoToolTip = true;
            tlImagePath.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tlImagePath.Font = new Font("Segoe UI", 9F, FontStyle.Underline);
            tlImagePath.IsLink = true;
            tlImagePath.Name = "tlImagePath";
            tlImagePath.Size = new Size(140, 36);
            tlImagePath.Text = "tlImagePath";
            tlImagePath.Click += tlImagePath_Click;
            // 
            // CoinEditForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 779);
            Controls.Add(pnlCentral);
            Controls.Add(pnlBottom);
            Controls.Add(pnlTop);
            MinimizeBox = false;
            Name = "CoinEditForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "CoinEditForm";
            FormClosing += CoinEditForm_FormClosing;
            FormClosed += CoinEditForm_FormClosed;
            pnlTop.ResumeLayout(false);
            pnlTop.PerformLayout();
            gbDate.ResumeLayout(false);
            gbDate.PerformLayout();
            pnlBottom.ResumeLayout(false);
            pnlCentral.ResumeLayout(false);
            tabControl.ResumeLayout(false);
            tbpComment.ResumeLayout(false);
            tbpComment.PerformLayout();
            tbpImage.ResumeLayout(false);
            tbpImage.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pctImage).EndInit();
            tsImage.ResumeLayout(false);
            tsImage.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel pnlTop;
        private TextBox txtID;
        private Label lblId;
        private ComboBox cmbExchange;
        private Label lblExchange;
        private Label lblSymbol;
        private TextBox txtSymbol;
        private Label lblDescription;
        private TextBox txtDescription;
        private Label lblAlertPrice;
        private TextBox txtPrice;
        private Label lblPrice;
        private TextBox txtAlertPrice;
        private ComboBox cmbDirection;
        private Label lblDirection;
        private ComboBox cmbType;
        private Label lblType;
        private ComboBox cmbStatus;
        private Label lblStatus;
        private GroupBox gbDate;
        private TextBox txtAlertDate;
        private Label lblAlertDate;
        private TextBox txtLastDate;
        private Label lblLastDate;
        private TextBox txtCreatedDate;
        private Label lblCreatedDate;
        private Panel pnlBottom;
        private Panel pnlCentral;
        private TabControl tabControl;
        private TabPage tbpComment;
        private TabPage tbpImage;
        private TextBox txtComment;
        private Button btnCancel;
        private Button btnSave;
        private PictureBox pctImage;
        private ToolStrip tsImage;
        private ToolStripButton tsbtpImageFile;
        private ToolStripButton tsbtpImageBuffer;
        private Button btnGetPrice;
        private ToolStripSeparator toolStripSeparator;
        private ToolStripLabel tlCaptionImagePath;
        private ToolStripButton tsbtpPreview;
        private ToolStripButton tsbtpImageClear;
        private ToolStripLabel tlImagePath;
    }
}
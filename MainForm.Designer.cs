namespace CryptoMonitor
{
    partial class MainForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(MainForm));
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle10 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle11 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle12 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle13 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle14 = new DataGridViewCellStyle();
            notifyIcon = new NotifyIcon(components);
            trayContextMenuStrip = new ContextMenuStrip(components);
            openToolStripMenuItem = new ToolStripMenuItem();
            exitTrayToolStripMenuItem = new ToolStripMenuItem();
            menuStrip = new MenuStrip();
            fileToolStripMenuItem = new ToolStripMenuItem();
            settingsToolStripMenuItem = new ToolStripMenuItem();
            exitToolStripMenuItem = new ToolStripMenuItem();
            testToolStripMenuItem = new ToolStripMenuItem();
            statusStrip = new StatusStrip();
            tsMain = new ToolStrip();
            tsbtpAdd = new ToolStripButton();
            tsbtpEdit = new ToolStripButton();
            tsbtpCopy = new ToolStripButton();
            tsbtpDelete = new ToolStripButton();
            tsbtpRefresh = new ToolStripButton();
            tcMain = new TabControl();
            tpAlert = new TabPage();
            dgvAlerts = new DataGridView();
            clmnId = new DataGridViewTextBoxColumn();
            clmnSymbol = new DataGridViewTextBoxColumn();
            clmnExchange = new DataGridViewComboBoxColumn();
            clmnDescription = new DataGridViewTextBoxColumn();
            clmnAlertPrice = new DataGridViewTextBoxColumn();
            clmnPrice = new DataGridViewTextBoxColumn();
            clmnDirection = new DataGridViewTextBoxColumn();
            clmnType = new DataGridViewTextBoxColumn();
            clmnAlertDate = new DataGridViewTextBoxColumn();
            pnlAlert = new Panel();
            tpAll = new TabPage();
            dgvAll = new DataGridView();
            clmId = new DataGridViewTextBoxColumn();
            clmSymbol = new DataGridViewTextBoxColumn();
            clmExchange = new DataGridViewComboBoxColumn();
            clmDescription = new DataGridViewTextBoxColumn();
            clmDirection = new DataGridViewTextBoxColumn();
            clmType = new DataGridViewTextBoxColumn();
            clmStatus = new DataGridViewTextBoxColumn();
            clmAlertPrice = new DataGridViewTextBoxColumn();
            clmPrice = new DataGridViewTextBoxColumn();
            pnlFindAll = new Panel();
            txtSymbol = new TextBox();
            lblSymbol = new Label();
            txtId = new TextBox();
            lblId = new Label();
            notifyIconError = new NotifyIcon(components);
            trayContextMenuStrip.SuspendLayout();
            menuStrip.SuspendLayout();
            tsMain.SuspendLayout();
            tcMain.SuspendLayout();
            tpAlert.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAlerts).BeginInit();
            tpAll.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAll).BeginInit();
            pnlFindAll.SuspendLayout();
            SuspendLayout();
            // 
            // notifyIcon
            // 
            notifyIcon.BalloonTipIcon = ToolTipIcon.Info;
            notifyIcon.ContextMenuStrip = trayContextMenuStrip;
            notifyIcon.Icon = (Icon)resources.GetObject("notifyIcon.Icon");
            notifyIcon.Text = "CryptoMonitor";
            notifyIcon.Visible = true;
            notifyIcon.MouseClick += notifyIcon_MouseClick;
            notifyIcon.MouseDoubleClick += notifyIcon_MouseDoubleClick;
            // 
            // trayContextMenuStrip
            // 
            trayContextMenuStrip.ImageScalingSize = new Size(32, 32);
            trayContextMenuStrip.Items.AddRange(new ToolStripItem[] { openToolStripMenuItem, exitTrayToolStripMenuItem });
            trayContextMenuStrip.Name = "trayContextMenuStrip";
            trayContextMenuStrip.Size = new Size(148, 80);
            // 
            // openToolStripMenuItem
            // 
            openToolStripMenuItem.Name = "openToolStripMenuItem";
            openToolStripMenuItem.Size = new Size(147, 38);
            openToolStripMenuItem.Text = "&Open";
            openToolStripMenuItem.Click += openToolStripMenuItem_Click;
            // 
            // exitTrayToolStripMenuItem
            // 
            exitTrayToolStripMenuItem.Name = "exitTrayToolStripMenuItem";
            exitTrayToolStripMenuItem.Size = new Size(147, 38);
            exitTrayToolStripMenuItem.Text = "&Exit";
            exitTrayToolStripMenuItem.Click += exitTrayToolStripMenuItem_Click;
            // 
            // menuStrip
            // 
            menuStrip.ImageScalingSize = new Size(32, 32);
            menuStrip.Items.AddRange(new ToolStripItem[] { fileToolStripMenuItem, testToolStripMenuItem });
            menuStrip.Location = new Point(0, 0);
            menuStrip.Name = "menuStrip";
            menuStrip.Size = new Size(1174, 40);
            menuStrip.TabIndex = 0;
            // 
            // fileToolStripMenuItem
            // 
            fileToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { settingsToolStripMenuItem, exitToolStripMenuItem });
            fileToolStripMenuItem.Name = "fileToolStripMenuItem";
            fileToolStripMenuItem.Size = new Size(71, 36);
            fileToolStripMenuItem.Text = "&File";
            // 
            // settingsToolStripMenuItem
            // 
            settingsToolStripMenuItem.Name = "settingsToolStripMenuItem";
            settingsToolStripMenuItem.Size = new Size(233, 44);
            settingsToolStripMenuItem.Text = "&Settings";
            settingsToolStripMenuItem.Click += settingsToolStripMenuItem_Click;
            // 
            // exitToolStripMenuItem
            // 
            exitToolStripMenuItem.Name = "exitToolStripMenuItem";
            exitToolStripMenuItem.Size = new Size(233, 44);
            exitToolStripMenuItem.Text = "&Exit";
            exitToolStripMenuItem.Click += exitToolStripMenuItem_Click;
            // 
            // testToolStripMenuItem
            // 
            testToolStripMenuItem.Name = "testToolStripMenuItem";
            testToolStripMenuItem.Size = new Size(73, 36);
            testToolStripMenuItem.Text = "test";
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new Size(32, 32);
            statusStrip.Location = new Point(0, 707);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new Size(1174, 22);
            statusStrip.TabIndex = 1;
            statusStrip.Text = "statusStrip1";
            // 
            // tsMain
            // 
            tsMain.ImageScalingSize = new Size(32, 32);
            tsMain.Items.AddRange(new ToolStripItem[] { tsbtpAdd, tsbtpEdit, tsbtpCopy, tsbtpDelete, tsbtpRefresh });
            tsMain.Location = new Point(0, 40);
            tsMain.Name = "tsMain";
            tsMain.Size = new Size(1174, 42);
            tsMain.TabIndex = 2;
            tsMain.Text = "tsMain";
            // 
            // tsbtpAdd
            // 
            tsbtpAdd.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbtpAdd.Image = (Image)resources.GetObject("tsbtpAdd.Image");
            tsbtpAdd.ImageTransparentColor = Color.Magenta;
            tsbtpAdd.Name = "tsbtpAdd";
            tsbtpAdd.Size = new Size(124, 36);
            tsbtpAdd.Text = "Добавить";
            tsbtpAdd.Click += tsbtpAdd_Click;
            // 
            // tsbtpEdit
            // 
            tsbtpEdit.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbtpEdit.Image = (Image)resources.GetObject("tsbtpEdit.Image");
            tsbtpEdit.ImageTransparentColor = Color.Magenta;
            tsbtpEdit.Name = "tsbtpEdit";
            tsbtpEdit.Size = new Size(180, 36);
            tsbtpEdit.Text = "Редактировать";
            tsbtpEdit.Click += tsbtpEdit_Click;
            // 
            // tsbtpCopy
            // 
            tsbtpCopy.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbtpCopy.Image = (Image)resources.GetObject("tsbtpCopy.Image");
            tsbtpCopy.ImageTransparentColor = Color.Magenta;
            tsbtpCopy.Name = "tsbtpCopy";
            tsbtpCopy.Size = new Size(149, 36);
            tsbtpCopy.Text = "Копировать";
            tsbtpCopy.Click += tsbtpCopy_Click;
            // 
            // tsbtpDelete
            // 
            tsbtpDelete.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbtpDelete.Image = (Image)resources.GetObject("tsbtpDelete.Image");
            tsbtpDelete.ImageTransparentColor = Color.Magenta;
            tsbtpDelete.Name = "tsbtpDelete";
            tsbtpDelete.Size = new Size(106, 36);
            tsbtpDelete.Text = "Удалить";
            // 
            // tsbtpRefresh
            // 
            tsbtpRefresh.DisplayStyle = ToolStripItemDisplayStyle.Text;
            tsbtpRefresh.Image = (Image)resources.GetObject("tsbtpRefresh.Image");
            tsbtpRefresh.ImageTransparentColor = Color.Magenta;
            tsbtpRefresh.Name = "tsbtpRefresh";
            tsbtpRefresh.Size = new Size(127, 36);
            tsbtpRefresh.Text = "Обновить";
            tsbtpRefresh.Click += tsbtpRefresh_Click;
            // 
            // tcMain
            // 
            tcMain.Controls.Add(tpAlert);
            tcMain.Controls.Add(tpAll);
            tcMain.Dock = DockStyle.Fill;
            tcMain.Location = new Point(0, 82);
            tcMain.Name = "tcMain";
            tcMain.SelectedIndex = 0;
            tcMain.Size = new Size(1174, 625);
            tcMain.TabIndex = 3;
            // 
            // tpAlert
            // 
            tpAlert.Controls.Add(dgvAlerts);
            tpAlert.Controls.Add(pnlAlert);
            tpAlert.Location = new Point(8, 46);
            tpAlert.Name = "tpAlert";
            tpAlert.Padding = new Padding(3);
            tpAlert.Size = new Size(1158, 571);
            tpAlert.TabIndex = 0;
            tpAlert.Text = "Текущие";
            tpAlert.UseVisualStyleBackColor = true;
            // 
            // dgvAlerts
            // 
            dgvAlerts.AllowUserToAddRows = false;
            dgvAlerts.AllowUserToDeleteRows = false;
            dgvAlerts.ColumnHeadersHeight = 46;
            dgvAlerts.Columns.AddRange(new DataGridViewColumn[] { clmnId, clmnSymbol, clmnExchange, clmnDescription, clmnAlertPrice, clmnPrice, clmnDirection, clmnType, clmnAlertDate });
            dgvAlerts.Dock = DockStyle.Fill;
            dgvAlerts.Location = new Point(3, 78);
            dgvAlerts.Name = "dgvAlerts";
            dgvAlerts.ReadOnly = true;
            dgvAlerts.RowHeadersWidth = 50;
            dgvAlerts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAlerts.Size = new Size(1152, 490);
            dgvAlerts.TabIndex = 1;
            dgvAlerts.CellFormatting += dgvAlerts_CellFormatting;
            // 
            // clmnId
            // 
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleRight;
            clmnId.DefaultCellStyle = dataGridViewCellStyle8;
            clmnId.HeaderText = "ID";
            clmnId.MinimumWidth = 10;
            clmnId.Name = "clmnId";
            clmnId.ReadOnly = true;
            clmnId.Width = 70;
            // 
            // clmnSymbol
            // 
            clmnSymbol.HeaderText = "Монета";
            clmnSymbol.MinimumWidth = 10;
            clmnSymbol.Name = "clmnSymbol";
            clmnSymbol.ReadOnly = true;
            clmnSymbol.Width = 150;
            // 
            // clmnExchange
            // 
            clmnExchange.FlatStyle = FlatStyle.Flat;
            clmnExchange.HeaderText = "Биржа";
            clmnExchange.MinimumWidth = 10;
            clmnExchange.Name = "clmnExchange";
            clmnExchange.ReadOnly = true;
            clmnExchange.Width = 150;
            // 
            // clmnDescription
            // 
            clmnDescription.HeaderText = "Описание";
            clmnDescription.MinimumWidth = 10;
            clmnDescription.Name = "clmnDescription";
            clmnDescription.ReadOnly = true;
            clmnDescription.Width = 250;
            // 
            // clmnAlertPrice
            // 
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleRight;
            clmnAlertPrice.DefaultCellStyle = dataGridViewCellStyle9;
            clmnAlertPrice.HeaderText = "Целевая цена";
            clmnAlertPrice.MinimumWidth = 10;
            clmnAlertPrice.Name = "clmnAlertPrice";
            clmnAlertPrice.ReadOnly = true;
            clmnAlertPrice.Width = 180;
            // 
            // clmnPrice
            // 
            dataGridViewCellStyle10.Alignment = DataGridViewContentAlignment.MiddleRight;
            clmnPrice.DefaultCellStyle = dataGridViewCellStyle10;
            clmnPrice.HeaderText = "Цена";
            clmnPrice.MinimumWidth = 10;
            clmnPrice.Name = "clmnPrice";
            clmnPrice.ReadOnly = true;
            clmnPrice.Width = 150;
            // 
            // clmnDirection
            // 
            clmnDirection.HeaderText = "Направление";
            clmnDirection.MinimumWidth = 10;
            clmnDirection.Name = "clmnDirection";
            clmnDirection.ReadOnly = true;
            clmnDirection.Width = 170;
            // 
            // clmnType
            // 
            clmnType.HeaderText = "Тип";
            clmnType.MinimumWidth = 10;
            clmnType.Name = "clmnType";
            clmnType.ReadOnly = true;
            clmnType.Width = 125;
            // 
            // clmnAlertDate
            // 
            dataGridViewCellStyle11.Alignment = DataGridViewContentAlignment.MiddleCenter;
            clmnAlertDate.DefaultCellStyle = dataGridViewCellStyle11;
            clmnAlertDate.HeaderText = "Дата обработки";
            clmnAlertDate.MinimumWidth = 10;
            clmnAlertDate.Name = "clmnAlertDate";
            clmnAlertDate.ReadOnly = true;
            clmnAlertDate.Width = 250;
            // 
            // pnlAlert
            // 
            pnlAlert.Dock = DockStyle.Top;
            pnlAlert.Location = new Point(3, 3);
            pnlAlert.Name = "pnlAlert";
            pnlAlert.Size = new Size(1152, 75);
            pnlAlert.TabIndex = 0;
            // 
            // tpAll
            // 
            tpAll.Controls.Add(dgvAll);
            tpAll.Controls.Add(pnlFindAll);
            tpAll.Location = new Point(8, 46);
            tpAll.Name = "tpAll";
            tpAll.Padding = new Padding(3);
            tpAll.Size = new Size(1158, 571);
            tpAll.TabIndex = 1;
            tpAll.Text = "Все";
            tpAll.UseVisualStyleBackColor = true;
            // 
            // dgvAll
            // 
            dgvAll.ColumnHeadersHeight = 46;
            dgvAll.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvAll.Columns.AddRange(new DataGridViewColumn[] { clmId, clmSymbol, clmExchange, clmDescription, clmDirection, clmType, clmStatus, clmAlertPrice, clmPrice });
            dgvAll.Dock = DockStyle.Fill;
            dgvAll.Location = new Point(3, 123);
            dgvAll.Name = "dgvAll";
            dgvAll.ReadOnly = true;
            dgvAll.RowHeadersWidth = 50;
            dgvAll.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvAll.Size = new Size(1152, 445);
            dgvAll.TabIndex = 1;
            dgvAll.CellDoubleClick += tsbtpEdit_Click;
            dgvAll.CellFormatting += dgvAll_CellFormatting;
            // 
            // clmId
            // 
            dataGridViewCellStyle12.Alignment = DataGridViewContentAlignment.MiddleRight;
            clmId.DefaultCellStyle = dataGridViewCellStyle12;
            clmId.HeaderText = "ID";
            clmId.MinimumWidth = 10;
            clmId.Name = "clmId";
            clmId.ReadOnly = true;
            clmId.Width = 70;
            // 
            // clmSymbol
            // 
            clmSymbol.HeaderText = "Монета";
            clmSymbol.MinimumWidth = 10;
            clmSymbol.Name = "clmSymbol";
            clmSymbol.ReadOnly = true;
            clmSymbol.Width = 150;
            // 
            // clmExchange
            // 
            clmExchange.FlatStyle = FlatStyle.Flat;
            clmExchange.HeaderText = "Биржа";
            clmExchange.MinimumWidth = 10;
            clmExchange.Name = "clmExchange";
            clmExchange.ReadOnly = true;
            clmExchange.Width = 150;
            // 
            // clmDescription
            // 
            clmDescription.HeaderText = "Описание";
            clmDescription.MinimumWidth = 10;
            clmDescription.Name = "clmDescription";
            clmDescription.ReadOnly = true;
            clmDescription.Width = 250;
            // 
            // clmDirection
            // 
            clmDirection.HeaderText = "Направление";
            clmDirection.MinimumWidth = 10;
            clmDirection.Name = "clmDirection";
            clmDirection.ReadOnly = true;
            clmDirection.Resizable = DataGridViewTriState.True;
            clmDirection.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmDirection.Width = 170;
            // 
            // clmType
            // 
            clmType.HeaderText = "Тип";
            clmType.MinimumWidth = 10;
            clmType.Name = "clmType";
            clmType.ReadOnly = true;
            clmType.Width = 125;
            // 
            // clmStatus
            // 
            clmStatus.HeaderText = "Статус";
            clmStatus.MinimumWidth = 10;
            clmStatus.Name = "clmStatus";
            clmStatus.ReadOnly = true;
            clmStatus.Resizable = DataGridViewTriState.True;
            clmStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
            clmStatus.Width = 120;
            // 
            // clmAlertPrice
            // 
            dataGridViewCellStyle13.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle13.Format = "0.################";
            dataGridViewCellStyle13.NullValue = null;
            clmAlertPrice.DefaultCellStyle = dataGridViewCellStyle13;
            clmAlertPrice.HeaderText = "Целевая цена";
            clmAlertPrice.MinimumWidth = 10;
            clmAlertPrice.Name = "clmAlertPrice";
            clmAlertPrice.ReadOnly = true;
            clmAlertPrice.Width = 180;
            // 
            // clmPrice
            // 
            dataGridViewCellStyle14.Alignment = DataGridViewContentAlignment.MiddleRight;
            dataGridViewCellStyle14.Format = "0.################";
            clmPrice.DefaultCellStyle = dataGridViewCellStyle14;
            clmPrice.HeaderText = "Цена";
            clmPrice.MinimumWidth = 10;
            clmPrice.Name = "clmPrice";
            clmPrice.ReadOnly = true;
            clmPrice.Width = 150;
            // 
            // pnlFindAll
            // 
            pnlFindAll.Controls.Add(txtSymbol);
            pnlFindAll.Controls.Add(lblSymbol);
            pnlFindAll.Controls.Add(txtId);
            pnlFindAll.Controls.Add(lblId);
            pnlFindAll.Dock = DockStyle.Top;
            pnlFindAll.Location = new Point(3, 3);
            pnlFindAll.Name = "pnlFindAll";
            pnlFindAll.Size = new Size(1152, 120);
            pnlFindAll.TabIndex = 0;
            // 
            // txtSymbol
            // 
            txtSymbol.CharacterCasing = CharacterCasing.Upper;
            txtSymbol.Location = new Point(298, 15);
            txtSymbol.Name = "txtSymbol";
            txtSymbol.Size = new Size(150, 39);
            txtSymbol.TabIndex = 3;
            // 
            // lblSymbol
            // 
            lblSymbol.AutoSize = true;
            lblSymbol.Location = new Point(188, 15);
            lblSymbol.Name = "lblSymbol";
            lblSymbol.Size = new Size(104, 32);
            lblSymbol.TabIndex = 2;
            lblSymbol.Text = "Монета:";
            // 
            // txtId
            // 
            txtId.Location = new Point(62, 15);
            txtId.Name = "txtId";
            txtId.Size = new Size(100, 39);
            txtId.TabIndex = 1;
            txtId.TextAlign = HorizontalAlignment.Right;
            // 
            // lblId
            // 
            lblId.AutoSize = true;
            lblId.Location = new Point(14, 15);
            lblId.Name = "lblId";
            lblId.Size = new Size(42, 32);
            lblId.TabIndex = 0;
            lblId.Text = "ID:";
            // 
            // notifyIconError
            // 
            notifyIconError.BalloonTipIcon = ToolTipIcon.Error;
            notifyIconError.Icon = (Icon)resources.GetObject("notifyIconError.Icon");
            notifyIconError.Text = "CryptoMonitor";
            notifyIconError.Visible = true;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 729);
            Controls.Add(tcMain);
            Controls.Add(tsMain);
            Controls.Add(statusStrip);
            Controls.Add(menuStrip);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MainMenuStrip = menuStrip;
            Name = "MainForm";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Crypto Monitor";
            FormClosing += MainForm_FormClosing;
            trayContextMenuStrip.ResumeLayout(false);
            menuStrip.ResumeLayout(false);
            menuStrip.PerformLayout();
            tsMain.ResumeLayout(false);
            tsMain.PerformLayout();
            tcMain.ResumeLayout(false);
            tpAlert.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAlerts).EndInit();
            tpAll.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgvAll).EndInit();
            pnlFindAll.ResumeLayout(false);
            pnlFindAll.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private NotifyIcon notifyIcon;
        private MenuStrip menuStrip;
        private ToolStripMenuItem fileToolStripMenuItem;
        private ToolStripMenuItem exitToolStripMenuItem;
        private ContextMenuStrip trayContextMenuStrip;
        private ToolStripMenuItem openToolStripMenuItem;
        private ToolStripMenuItem exitTrayToolStripMenuItem;
        private ToolStripMenuItem settingsToolStripMenuItem;
        private ToolStripMenuItem testToolStripMenuItem;
        private StatusStrip statusStrip;
        private ToolStrip tsMain;
        private ToolStripButton tsbtpAdd;
        private ToolStripButton tsbtpEdit;
        private ToolStripButton tsbtpDelete;
        private ToolStripButton tsbtpRefresh;
        private TabControl tcMain;
        private TabPage tpAlert;
        private TabPage tpAll;
        private ToolStripButton tsbtpCopy;
        private DataGridView dgvAll;
        private Panel pnlFindAll;
        private DataGridViewTextBoxColumn clmId;
        private DataGridViewTextBoxColumn clmSymbol;
        private DataGridViewComboBoxColumn clmExchange;
        private DataGridViewTextBoxColumn clmDescription;
        private DataGridViewTextBoxColumn clmDirection;
        private DataGridViewTextBoxColumn clmType;
        private DataGridViewTextBoxColumn clmStatus;
        private DataGridViewTextBoxColumn clmAlertPrice;
        private DataGridViewTextBoxColumn clmPrice;
        private TextBox txtId;
        private Label lblId;
        private TextBox txtSymbol;
        private Label lblSymbol;
        private DataGridView dgvAlerts;
        private Panel pnlAlert;
        private DataGridViewTextBoxColumn clmnId;
        private DataGridViewTextBoxColumn clmnSymbol;
        private DataGridViewComboBoxColumn clmnExchange;
        private DataGridViewTextBoxColumn clmnDescription;
        private DataGridViewTextBoxColumn clmnAlertPrice;
        private DataGridViewTextBoxColumn clmnPrice;
        private DataGridViewTextBoxColumn clmnDirection;
        private DataGridViewTextBoxColumn clmnType;
        private DataGridViewTextBoxColumn clmnAlertDate;
        private NotifyIcon notifyIconError;
    }
}

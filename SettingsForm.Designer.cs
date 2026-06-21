namespace CryptoMonitor
{
    partial class SettingsForm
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(SettingsForm));
            panelUp = new Panel();
            numInterval = new NumericUpDown();
            lblInterval = new Label();
            dgvExchanges = new DataGridView();
            colId = new DataGridViewTextBoxColumn();
            colName = new DataGridViewTextBoxColumn();
            colApiUrl = new DataGridViewTextBoxColumn();
            colSingleApiUrl = new DataGridViewTextBoxColumn();
            colEnabled = new DataGridViewCheckBoxColumn();
            colTest = new DataGridViewButtonColumn();
            panelBottom = new Panel();
            btnCancel = new Button();
            btnSave = new Button();
            panelUp.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numInterval).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvExchanges).BeginInit();
            panelBottom.SuspendLayout();
            SuspendLayout();
            // 
            // panelUp
            // 
            panelUp.Controls.Add(numInterval);
            panelUp.Controls.Add(lblInterval);
            panelUp.Dock = DockStyle.Top;
            panelUp.Location = new Point(0, 0);
            panelUp.Name = "panelUp";
            panelUp.Size = new Size(1174, 92);
            panelUp.TabIndex = 0;
            // 
            // numInterval
            // 
            numInterval.Location = new Point(360, 28);
            numInterval.Maximum = new decimal(new int[] { 86400, 0, 0, 0 });
            numInterval.Minimum = new decimal(new int[] { 3, 0, 0, 0 });
            numInterval.Name = "numInterval";
            numInterval.Size = new Size(150, 39);
            numInterval.TabIndex = 1;
            numInterval.Value = new decimal(new int[] { 5, 0, 0, 0 });
            // 
            // lblInterval
            // 
            lblInterval.AutoSize = true;
            lblInterval.Location = new Point(29, 30);
            lblInterval.Name = "lblInterval";
            lblInterval.Size = new Size(325, 32);
            lblInterval.TabIndex = 0;
            lblInterval.Text = "Интервал обновления (сек):";
            // 
            // dgvExchanges
            // 
            dgvExchanges.AllowUserToAddRows = false;
            dgvExchanges.ColumnHeadersHeight = 46;
            dgvExchanges.Columns.AddRange(new DataGridViewColumn[] { colId, colName, colApiUrl, colSingleApiUrl, colEnabled, colTest });
            dgvExchanges.Dock = DockStyle.Fill;
            dgvExchanges.Location = new Point(0, 92);
            dgvExchanges.Name = "dgvExchanges";
            dgvExchanges.RowHeadersWidth = 82;
            dgvExchanges.Size = new Size(1174, 637);
            dgvExchanges.TabIndex = 1;
            dgvExchanges.CellContentClick += dgvExchanges_CellContentClick;
            // 
            // colId
            // 
            colId.Frozen = true;
            colId.HeaderText = "ID";
            colId.MinimumWidth = 10;
            colId.Name = "colId";
            colId.ReadOnly = true;
            colId.Width = 60;
            // 
            // colName
            // 
            colName.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colName.FillWeight = 115.023941F;
            colName.Frozen = true;
            colName.HeaderText = "Биржа";
            colName.MinimumWidth = 10;
            colName.Name = "colName";
            colName.Width = 120;
            // 
            // colApiUrl
            // 
            colApiUrl.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colApiUrl.FillWeight = 121.925392F;
            colApiUrl.Frozen = true;
            colApiUrl.HeaderText = "API URL";
            colApiUrl.MinimumWidth = 10;
            colApiUrl.Name = "colApiUrl";
            colApiUrl.Width = 300;
            // 
            // colSingleApiUrl
            // 
            colSingleApiUrl.Frozen = true;
            colSingleApiUrl.HeaderText = "API URL для одной позиции";
            colSingleApiUrl.MinimumWidth = 10;
            colSingleApiUrl.Name = "colSingleApiUrl";
            colSingleApiUrl.Width = 350;
            // 
            // colEnabled
            // 
            colEnabled.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colEnabled.FillWeight = 34.8454933F;
            colEnabled.Frozen = true;
            colEnabled.HeaderText = "Вкл.";
            colEnabled.MinimumWidth = 10;
            colEnabled.Name = "colEnabled";
            colEnabled.Resizable = DataGridViewTriState.False;
            colEnabled.Width = 78;
            // 
            // colTest
            // 
            colTest.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            colTest.FillWeight = 128.205109F;
            colTest.FlatStyle = FlatStyle.Popup;
            colTest.Frozen = true;
            colTest.HeaderText = "Тест";
            colTest.MinimumWidth = 10;
            colTest.Name = "colTest";
            colTest.Resizable = DataGridViewTriState.False;
            colTest.Text = "ТЕСТ";
            colTest.UseColumnTextForButtonValue = true;
            colTest.Width = 80;
            // 
            // panelBottom
            // 
            panelBottom.Controls.Add(btnCancel);
            panelBottom.Controls.Add(btnSave);
            panelBottom.Dock = DockStyle.Bottom;
            panelBottom.Location = new Point(0, 635);
            panelBottom.Name = "panelBottom";
            panelBottom.Size = new Size(1174, 94);
            panelBottom.TabIndex = 2;
            // 
            // btnCancel
            // 
            btnCancel.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnCancel.Location = new Point(983, 27);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(150, 46);
            btnCancel.TabIndex = 1;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += btnCancel_Click;
            // 
            // btnSave
            // 
            btnSave.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            btnSave.Location = new Point(809, 27);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(150, 46);
            btnSave.TabIndex = 0;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += btnSave_Click;
            // 
            // SettingsForm
            // 
            AutoScaleDimensions = new SizeF(13F, 32F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1174, 729);
            Controls.Add(panelBottom);
            Controls.Add(dgvExchanges);
            Controls.Add(panelUp);
            Icon = (Icon)resources.GetObject("$this.Icon");
            MinimizeBox = false;
            MinimumSize = new Size(500, 400);
            Name = "SettingsForm";
            ShowInTaskbar = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Settings";
            panelUp.ResumeLayout(false);
            panelUp.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numInterval).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvExchanges).EndInit();
            panelBottom.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panelUp;
        private Label lblInterval;
        private DataGridView dgvExchanges;
        private Panel panelBottom;
        private NumericUpDown numInterval;
        private Button btnCancel;
        private Button btnSave;
        private DataGridViewTextBoxColumn colId;
        private DataGridViewTextBoxColumn colName;
        private DataGridViewTextBoxColumn colApiUrl;
        private DataGridViewTextBoxColumn colSingleApiUrl;
        private DataGridViewCheckBoxColumn colEnabled;
        private DataGridViewButtonColumn colTest;
    }
}
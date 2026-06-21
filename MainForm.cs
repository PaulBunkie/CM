using CryptoMonitor.db;
using CryptoMonitor.Exchange;
using Microsoft.VisualBasic.ApplicationServices;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;
using System.Xml.Linq;

namespace CryptoMonitor
{
    public partial class MainForm : Form
    {

        private CoinRepository _coinRepository = new CoinRepository(new Database());

        private System.Windows.Forms.Timer _timer = new System.Windows.Forms.Timer();

        public MainForm()
        {
            InitializeComponent();

            _timer.Tick += Timer_Tick;
            _timer.Interval = 3000;
            _timer.Start();
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (e.CloseReason == CloseReason.UserClosing)
            {
                e.Cancel = true;
                this.Hide();
                notifyIcon.Visible = true;
            }
        }

        private void notifyIcon_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            notifyIcon.Visible = false;
            this.tcMain.SelectedIndex = 0; // Переключаемся на первую вкладку
        }

        private void notifyIcon_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                RestoreWindow();
            }
            else
            {
                trayContextMenuStrip.Show(Cursor.Position);
            }
        }

        private void exitToolStripMenuItem_Click(object sender, EventArgs e)
        {
            notifyIcon.Visible = false;
            Application.Exit();
        }

        private void settingsToolStripMenuItem_Click(object sender, EventArgs e)
        {
            new SettingsForm().ShowDialog();
        }

        private void exitTrayToolStripMenuItem_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void openToolStripMenuItem_Click(object sender, EventArgs e)
        {
            RestoreWindow();
        }

        private void RestoreWindow()
        {
            this.Show();
            this.WindowState = FormWindowState.Normal;
            this.Activate();
            notifyIcon.Visible = false;
        }

        private void tsbtpRefresh_Click(object sender, EventArgs e)
        {

            if (tcMain.SelectedTab == tpAll)
            {
                FindAll();
            }
        }

        private void FindAll()
        {
            dgvAll.DataSource = null;
            clmExchange.DataSource = null;
            List<CoinModel> listAll = _coinRepository.GetAllCoins();


            // перенести
            dgvAll.AutoGenerateColumns = false;


            dgvAll.Columns["clmId"].DataPropertyName = "Id";
            dgvAll.Columns["clmSymbol"].DataPropertyName = "Symbol";

            // 1. Очищаем старые текстовые элементы, чтобы не было конфликтов
            clmExchange.Items.Clear();

            // 2. Загружаем в выпадающий список весь объект биржи целиком
            clmExchange.DataSource = ExchangeFactory.GetAll().ToList();

            // 3. Указываем, какое свойство показывать (текст)
            clmExchange.DisplayMember = "Name";

            // 4. Указываем, какое свойство скрыто внутри (числовой ID)
            clmExchange.ValueMember = "Id"; // Проверьте, чтобы в IExchange свойство Id называлось именно так

            // 5. Связываем ComboBox с ID биржи в вашей модели монеты
            clmExchange.DataPropertyName = "ExchangeId";

            dgvAll.Columns["clmDescription"].DataPropertyName = "Description";

            dgvAll.Columns["clmDirection"].DataPropertyName = "Direction";

            dgvAll.Columns["clmType"].DataPropertyName = "Type";

            dgvAll.Columns["clmStatus"].DataPropertyName = "Status";

            dgvAll.Columns["clmAlertPrice"].DataPropertyName = "AlertPrice";
            dgvAll.Columns["clmAlertPrice"].DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;
            dgvAll.Columns["clmPrice"].DataPropertyName = "Price";
            dgvAll.Columns["clmPrice"].DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;

            dgvAll.DataSource = FilterCoins(listAll);

        }

        private List<CoinModel> FilterCoins(List<CoinModel> originalList)
        {
            // Создаем базовый запрос на основе исходного списка
            IEnumerable<CoinModel> query = originalList;

            if (!string.IsNullOrEmpty(txtId.Text))
            {
                if (long.TryParse(txtId.Text, out long id))
                {
                    query = query.Where(c => c.Id == id);
                    return query.ToList();
                }
                else
                {
                    MessageBox.Show("Некорректный ID. Пожалуйста, введите число.");
                    txtId.Focus();
                    return originalList;
                }
            }
            if (!string.IsNullOrEmpty(txtSymbol.Text))
            {
                query = query.Where(c => c.Symbol.Contains(txtSymbol.Text, StringComparison.OrdinalIgnoreCase));
            }

            // В самом конце выполняем собранный запрос и возвращаем готовый отфильтрованный список
            return query.ToList();
        }

        private void dgvAll_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (tcMain.SelectedTab != tpAll)
                return;

            // Проверяем, что это не строка заголовка
            if (e.RowIndex < 0)
                return;

            // Получаем объект данных, привязанный к текущей строке
            var row = dgvAll.Rows[e.RowIndex];
            var coin = row.DataBoundItem as CoinModel;

            if (coin == null)
                return;

            if (coin.Status == AlertStatus.Active)
            {
                row.DefaultCellStyle.BackColor = Color.LightGreen;
                row.DefaultCellStyle.ForeColor = Color.Black;

            }
            else if (coin.Status == AlertStatus.Inactive)
            {
                row.DefaultCellStyle.BackColor = Color.Yellow;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
            else if (coin.Status == AlertStatus.Deleted)
            {
                row.DefaultCellStyle.BackColor = Color.IndianRed;
                row.DefaultCellStyle.ForeColor = Color.Black;
            }
        }

        private void tsbtpEdit_Click(object sender, EventArgs e)
        {
            if (tcMain.SelectedTab == tpAll)
            {
                if (dgvAll.CurrentRow == null)
                    return;

                var coin = dgvAll.CurrentRow.DataBoundItem as CoinModel;
                if (coin == null)
                    return;

                new CoinEditForm(coin, State.Edit).ShowDialog();
            }

        }

        private void tsbtpAdd_Click(object sender, EventArgs e)
        {
            AddCoin(null, State.Add);
        }

        private void tsbtpCopy_Click(object sender, EventArgs e)
        {
            if (tcMain.SelectedTab == tpAll)
            {
                if (dgvAll.CurrentRow == null)
                    return;

                var coin = dgvAll.CurrentRow.DataBoundItem as CoinModel;
                if (coin == null)
                    return;

                AddCoin(coin, State.Copy);

            }
        }

        private void AddCoin(CoinModel coin, State state)
        {
            if (tcMain.SelectedTab == tpAll)
            {
                CoinEditForm form = new CoinEditForm(coin, state);
                if (form.ShowDialog() == DialogResult.OK)
                {
                    long? newId = form.NewId;
                    if (newId != null)
                    {
                        FindAll();
                        // Выделяем созданную запись по её ID
                        foreach (DataGridViewRow row in dgvAll.Rows)
                        {
                            var item = row.DataBoundItem as CoinModel;
                            if (item != null && item.Id == newId)
                            {
                                dgvAll.ClearSelection();
                                dgvAll.CurrentCell = row.Cells[0]; // Переносим фокус на первую ячейку строки
                                row.Selected = true;               // Подсвечиваем строку
                                dgvAll.FirstDisplayedScrollingRowIndex = row.Index; // Скроллим к ней
                                break;
                            }
                        }
                    }

                }
            }
        }

        private async void Timer_Tick(object sender, EventArgs e)
        {
            _timer.Stop();
            // Интервал в миллисекундах
            _timer.Interval = 1000 * SettingsManager.GetUpdateInterval();

            try
            {
                List<CoinModel> alerts = await GetAlerts();

                dgvAlerts.DataSource = null;
                clmnExchange.DataSource = null;

                dgvAlerts.AutoGenerateColumns = false;
                dgvAlerts.Columns["clmnId"].DataPropertyName = "Id";
                dgvAlerts.Columns["clmnSymbol"].DataPropertyName = "Symbol";

                // 1. Очищаем старые текстовые элементы, чтобы не было конфликтов
                clmnExchange.Items.Clear();
                // 2. Загружаем в выпадающий список весь объект биржи целиком
                clmnExchange.DataSource = ExchangeFactory.GetAll().ToList();
                // 3. Указываем, какое свойство показывать (текст)
                clmnExchange.DisplayMember = "Name";
                // 4. Указываем, какое свойство скрыто внутри (числовой ID)
                clmnExchange.ValueMember = "Id";
                // 5. Связываем ComboBox с ID биржи в вашей модели монеты
                clmnExchange.DataPropertyName = "ExchangeId";

                dgvAlerts.Columns["clmnDescription"].DataPropertyName = "Description";

                dgvAlerts.Columns["clmnAlertPrice"].DataPropertyName = "AlertPrice";
                dgvAlerts.Columns["clmnAlertPrice"].DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;

                dgvAlerts.Columns["clmnPrice"].DataPropertyName = "Price";
                dgvAlerts.Columns["clmnPrice"].DefaultCellStyle.FormatProvider = CultureInfo.InvariantCulture;

                dgvAlerts.Columns["clmnDirection"].DataPropertyName = "Direction";

                dgvAlerts.Columns["clmnType"].DataPropertyName = "Type";

                dgvAlerts.Columns["clmnAlertDate"].DataPropertyName = "AlertDate";

                dgvAlerts.DataSource = alerts.OrderByDescending(c => c.AlertDate).ToList();

                if (alerts.Count > 0)
                {
                    notifyIcon.ShowBalloonTip(
                        3000,
                        "Уведомление",
                        string.Join(", ", alerts.OrderBy(c => c.Symbol).Select(c => c.Symbol).Distinct<string>()),
                        ToolTipIcon.Info);
                }

            }
            finally
            {
                _timer.Start();
            }

        }


        private async Task<List<CoinModel>> GetAlerts()
        {
            List<CoinModel> originalList = _coinRepository.GetAllCoins()
                .Where(c => c.Status == AlertStatus.Active)
                .ToList();

            if (originalList.Count == 0)
                return originalList;

            List<CoinModel> result = new List<CoinModel>();

            foreach (var ex in ExchangeFactory.GetAll())
            {
                if (!ex.ShouldMonitor())
                    continue;

                List<CoinModel> exchangeCoinList = originalList
                    .Where(c => c.ExchangeId == ex.Id)
                    .ToList();

                if (exchangeCoinList.Count == 0)
                    continue;

                try
                {
                    List<CoinModel> alerts = await GetAlerts(ex, exchangeCoinList);
                    if (alerts.Count == 0)
                        continue;
                    result.AddRange(alerts);
                }
                catch (Exception e)
                {
                    notifyIconError.ShowBalloonTip(
                        3000,
                        ex.Name,
                        "Ошибка:\n" + e.Message,
                        ToolTipIcon.Error);
                }
            }

            return result;

        }

        private async Task<List<CoinModel>> GetAlerts(IExchange exchange, List<CoinModel> exchangeCoinList)
        {
            List<CoinModel> result = new List<CoinModel>();
            List<PriceResult> prices = await exchange.LoadPrices();
            foreach (var coin in exchangeCoinList)
            {
                var priceResult = prices.FirstOrDefault(p => p.Symbol.Equals(coin.Symbol, StringComparison.OrdinalIgnoreCase));
                if (priceResult != null)
                {
                    string now = DateHelper.GetNowUtcString();
                    coin.LastDate = now;
                    coin.Price = priceResult.Price;
                    if (AlertLogic.IsAlertTriggered(coin))
                    {
                        coin.AlertDate = now;
                        result.Add(coin);
                    }

                    _coinRepository.UpdateCoin(coin);
                }
            }
            return result;
        }

        private void dgvAlerts_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            // Проверяем, что это нужный столбец
            if (dgvAlerts.Columns[e.ColumnIndex].Name == "clmnAlertDate" && e.Value != null)
            {
                e.Value = DateHelper.ToLocalDisplay(e.Value?.ToString());
                e.FormattingApplied = true; // Указываем, что форматирование успешно применено
            }
        }
    }
}

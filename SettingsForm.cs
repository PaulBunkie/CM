using CryptoMonitor.Exchange;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CryptoMonitor
{
    public partial class SettingsForm : Form
    {

        public SettingsForm()
        {
            InitializeComponent();
            LoadSettings();
        }


        private void LoadSettings()
        {
            numInterval.Value = SettingsManager.GetUpdateInterval();

            dgvExchanges.Rows.Clear();

            foreach (var ex in ExchangeFactory.GetAll())
            {
                var s = SettingsManager.GetExchange(ex.Id);

                dgvExchanges.Rows.Add(
                    ex.Id,
                    s?.Name ?? ex.Name,
                    s?.ApiUrl,
                    s?.SingleSymbolApiUrl,
                    s?.Enabled ?? false);
            }
        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            SettingsManager.SetUpdateInterval((int)numInterval.Value);

            var newArray = new JArray();

            foreach (DataGridViewRow row in dgvExchanges.Rows)
            {
                if (row.IsNewRow) continue;

                int id = Convert.ToInt32(row.Cells["colId"].Value);
                string name = row.Cells["colName"].Value?.ToString() ?? "";
                string apiUrl = row.Cells["colApiUrl"].Value?.ToString() ?? "";
                string singleSymbolApiUrl = row.Cells["colSingleApiUrl"].Value?.ToString() ?? "";
                bool enabled = Convert.ToBoolean(row.Cells["colEnabled"].Value);

                SettingsManager.SetExchangeName(id, name);
                SettingsManager.SetExchangeApiUrl(id, apiUrl);
                SettingsManager.SetExchangeSingleSymbolApiUrl(id, singleSymbolApiUrl);
                SettingsManager.SetExchangeEnabled(id, enabled);
            }
            MessageBox.Show("Настройки сохранены!", "ОК", MessageBoxButtons.OK, MessageBoxIcon.Information);
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }

        private async void dgvExchanges_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || dgvExchanges.Columns[e.ColumnIndex].Name != "colTest")
                return;

            var row = dgvExchanges.Rows[e.RowIndex];

            string apiUrl = row.Cells["colApiUrl"].Value?.ToString();
            string singleApiUrl = row.Cells["colSingleApiUrl"].Value?.ToString();

            var menu = new ContextMenuStrip();
            
            menu.Items.Add("Тест ApiUrl (все монеты)", null, async (s, ev) =>
            {
                await TestApi(apiUrl);
            });

            menu.Items.Add("Тест ApiUrl для одной позиции", null, async (s, ev) =>
            {
                // тестируем на BTCUSDT
                await TestApi(singleApiUrl + "BTCUSDT");
            });

            var cellRect = dgvExchanges.GetCellDisplayRectangle(e.ColumnIndex, e.RowIndex, true);
            var location = dgvExchanges.PointToScreen(new Point(cellRect.Left, cellRect.Bottom));
            menu.Show(location);
        }

        private async Task TestApi(string url)
        {
            if (string.IsNullOrWhiteSpace(url))
            {
                MessageBox.Show("URL не указан!", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return; 
            }
            try
            {
                using var client = new HttpClient();
                client.Timeout = TimeSpan.FromSeconds(30);

                var sw = System.Diagnostics.Stopwatch.StartNew();

                var response = await client.GetAsync(url);


                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show($"Ошибка: {response.StatusCode}\nВремя выполнения: {sw.ElapsedMilliseconds} мс", "API недоступна", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                var text = await response.Content.ReadAsStringAsync();
                new JsonViewerForm(text, $"Время выполнения: { sw.ElapsedMilliseconds } мс").ShowDialog();

            } catch (Exception ex)
            {
                MessageBox.Show($"Ошибка: {ex.Message}", "API недоступна", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
           
        }
    }
}

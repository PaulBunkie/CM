using CryptoMonitor.db;
using CryptoMonitor.Exchange;
using System.Data;
using System.Diagnostics;
using System.Drawing.Imaging;
using System.Globalization;
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.AxHost;

namespace CryptoMonitor
{
    public partial class CoinEditForm : Form
    {
        private CoinModel _coin;
        private bool _isNew;
        private State _state;
        private bool _isSaving = false;
        private bool _isChangedImage = false;
        private CancellationTokenSource _cts;
        private CoinRepository _coinRepository = new CoinRepository(new Database());
        private readonly string _imageFolder = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "images");

        public long? NewId { get; private set; }

        public CoinEditForm(CoinModel coin, State state)
        {
            InitializeComponent();

            if (!Directory.Exists(_imageFolder))
                Directory.CreateDirectory(_imageFolder);

            _state = state;
            _isNew = state == State.Add || state == State.Copy;
            _coin = coin ?? new CoinModel();

            LoadExchages();
            LoadEnums();
            LoadData();
        }

        private void LoadExchages()
        {
            cmbExchange.Items.Clear();
            cmbExchange.DisplayMember = "Name";
            foreach (var ex in ExchangeFactory.GetAll())
                cmbExchange.Items.Add(ex);
            cmbExchange.SelectedIndex = 0;
        }

        private void LoadEnums()
        {
            cmbDirection.Items.Clear();
            cmbDirection.Items.Add(AlertDirection.Long);
            cmbDirection.Items.Add(AlertDirection.Short);
            cmbDirection.SelectedIndex = 0;

            cmbStatus.Items.Clear();
            cmbStatus.Items.Add(AlertStatus.Active);
            cmbStatus.Items.Add(AlertStatus.Inactive);
            cmbStatus.Items.Add(AlertStatus.Deleted);
            cmbStatus.SelectedIndex = 0;

            cmbType.Items.Clear();
            cmbType.Items.Add(AlertType.Trigger);
            cmbType.Items.Add(AlertType.Limit);
            cmbType.SelectedIndex = 0;
        }

        private void LoadData()
        {
            if (_state == State.Add)
            {
                txtCreatedDate.Text = "";
                txtLastDate.Text = "";
                txtAlertDate.Text = "";
                tlImagePath.Text = "";
            }
            else
            {
                if (_state == State.Edit)
                {
                    txtID.Text = _coin.Id.ToString();
                    txtCreatedDate.Text = DateHelper.ToLocalDisplay(_coin.CreatedDate);
                    txtLastDate.Text = DateHelper.ToLocalDisplay(_coin.LastDate);
                    tlImagePath.Text = _coin.ImagePath;
                }
                else
                {
                    txtCreatedDate.Text = "";
                    txtLastDate.Text = "";
                    tlImagePath.Text = "";
                }

                cmbExchange.SelectedItem = ExchangeFactory.GetById(_coin.ExchangeId);
                txtSymbol.Text = _coin.Symbol;
                txtDescription.Text = _coin.Description;
                txtComment.Text = _coin.Comment;
                txtAlertPrice.Text = _coin.AlertPrice.ToString("0.################", CultureInfo.InvariantCulture);
                txtPrice.Text = _coin.Price.ToString("0.################", CultureInfo.InvariantCulture);

                cmbDirection.SelectedItem = _coin.Direction;
                cmbStatus.SelectedItem = _coin.Status;
                cmbType.SelectedItem = _coin.Type;

                txtAlertDate.Text = DateHelper.ToLocalDisplay(_coin.AlertDate);


                if (!string.IsNullOrEmpty(_coin.ImagePath))
                {
                    if (File.Exists(_imageFolder + "\\" + _coin.ImagePath))
                        pctImage.Image = LoadImageCopy(_imageFolder + "\\" + _coin.ImagePath);

                    if (_state == State.Copy)
                        _isChangedImage = true;

                }

            }
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }



        private void txtAlertPrice_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (Control.ModifierKeys == Keys.Control)
                return;

            if (e.KeyChar == ',')
                e.KeyChar = '.';

            char ch = e.KeyChar;

            if (char.IsDigit(ch) || ch == '.' || ch == (char)Keys.Back)
                return;

            e.Handled = true;

        }

        private void txtAlertPrice_TextChanged(object sender, EventArgs e)
        {
            string text = txtAlertPrice.Text;

            if (text.Contains(","))
                text = text.Replace(',', '.');

            // Удаляем все символы кроме цифр и точки
            text = new string(text.Where(c => char.IsDigit(c) || c == '.').ToArray());

            // Оставляем только одну точку
            int firstDot = text.IndexOf('.');
            if (firstDot != -1)
            {
                // Удаляем все последующие точки
                text = text.Substring(0, firstDot + 1)
                    + text.Substring(firstDot + 1).Replace(".", "");
            }

            if (text != txtAlertPrice.Text)
            {
                int pos = txtAlertPrice.SelectionStart;
                txtAlertPrice.Text = text;
                txtAlertPrice.SelectionStart = Math.Min(pos, text.Length);
            }
        }

        private void txtSymbol_Leave(object sender, EventArgs e)
        {
            string t = txtSymbol.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(t) || t.EndsWith("USDT"))
                return;
            txtSymbol.Text = t + "USDT";
        }

        private async void btnGetPrice_Click(object sender, EventArgs e)
        {
            string t = txtSymbol.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(t))
            {
                MessageBox.Show("Введите монету", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSymbol.Focus();
                return;
            }

            if (!t.EndsWith("USDT"))
                t += "USDT";

            btnGetPrice.Enabled = false;
            try
            {
                var exchange = (IExchange)cmbExchange.SelectedItem;
                decimal? price = await exchange.LoadSinglePrice(t);
                if (price.HasValue)
                {
                    decimal d = (decimal)price;
                    txtPrice.Text = d.ToString("0.################", CultureInfo.InvariantCulture);
                }
                else
                {
                    txtPrice.Text = "<ошибка>";
                }
            }
            finally
            {
                btnGetPrice.Enabled = true;
            }
        }

        private async void btnSave_Click(object sender, EventArgs e)
        {
            if (_isSaving)
                return;

            string symbol = txtSymbol.Text.Trim().ToUpper();
            if (string.IsNullOrEmpty(symbol))
            {
                MessageBox.Show("Введите монету", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtSymbol.Focus();
                return;
            }

            decimal alertPrice;
            if (!decimal.TryParse(txtAlertPrice.Text,
                    NumberStyles.Any,
                    CultureInfo.InvariantCulture,
                    out alertPrice))
            {
                MessageBox.Show("Введите корректное число для <Триггерная цена>", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtAlertPrice.Focus();
                return;
            }

            bool isOk = false;
            try
            {
                _isSaving = true;
                _cts = new CancellationTokenSource();
                btnSave.Enabled = false;
                btnCancel.Enabled = false;
                this.Cursor = Cursors.WaitCursor;

                string now = DateHelper.GetNowUtcString();

                var exchange = (IExchange)cmbExchange.SelectedItem;
                decimal? price = await exchange.LoadSinglePrice(symbol);
                if (!price.HasValue)
                {
                    MessageBox.Show("Ошибочная монета или нет доступа к бирже", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtSymbol.Focus();
                    return;
                }


                if (!CheckPrice(alertPrice, price.Value, (AlertDirection)cmbDirection.SelectedItem, (AlertType)cmbType.SelectedItem))
                {
                    txtAlertPrice.Focus();
                    return;
                }

                if (_state == State.Copy)
                    _coin = new CoinModel();

                _coin.Symbol = symbol;
                _coin.Description = txtDescription.Text.Trim();
                _coin.AlertPrice = alertPrice;
                _coin.Price = price.Value;
                _coin.Description = txtDescription.Text;
                _coin.Comment = txtComment.Text.Trim();
                _coin.ExchangeId = ((IExchange)cmbExchange.SelectedItem).Id;
                _coin.Direction = (AlertDirection)cmbDirection.SelectedItem;
                _coin.Type = (AlertType)cmbType.SelectedItem;
                _coin.Status = (AlertStatus)cmbStatus.SelectedItem;
                _coin.LastDate = now;

                if (_isChangedImage)
                    _coin.ImagePath = SaveFile();

                if (_isNew)
                {
                    _coin.CreatedDate = now;
                    NewId = _coinRepository.AddCoin(_coin);
                }
                else
                {
                    _coinRepository.UpdateCoin(_coin);
                }

                isOk = true;

            }
            catch (OperationCanceledException)
            {
                // Если форма закрылась - запрос отменен, молча выходим
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка: " + ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                _isSaving = false;
                btnSave.Enabled = true;
                btnCancel.Enabled = true;
                Cursor = Cursors.Default;
            }

            if (isOk)
            {
                DialogResult = DialogResult.OK;
                Close();
            }
        }

        private void CoinEditForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (_isSaving)
            {
                MessageBox.Show("Идет сохранение, подождите...");
                e.Cancel = true;
            }
        }

        private void CoinEditForm_FormClosed(object sender, FormClosedEventArgs e)
        {
            _cts?.Cancel();
        }

        private void tsbtpImageFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dlg = new OpenFileDialog())
            {
                dlg.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (dlg.ShowDialog() == DialogResult.OK)
                {
                    pctImage.Image = LoadImageCopy(dlg.FileName);
                    _isChangedImage = true;
                }
            }
        }

        private void tsbtpImageBuffer_Click(object sender, EventArgs e)
        {
            if (!Clipboard.ContainsImage())
            {
                MessageBox.Show("В буфере нет изображения!");
                return;
            }

            if (pctImage.Image != null)
                if (MessageBox.Show("Заменить изображение?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.No)
                    return;

            pctImage.Image = Clipboard.GetImage();
            _isChangedImage = true;
        }

        private void tsbtpImageClear_Click(object sender, EventArgs e)
        {
            if (pctImage.Image == null)
                return;

            if (MessageBox.Show("Очистить изображение?", "", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                pctImage.Image = null;
                _isChangedImage = true;
                tlImagePath.Text = "";
            }
        }

        private void tsbtpPreview_Click(object sender, EventArgs e)
        {
            if (pctImage.Image != null)
                new ImagePreviewForm(pctImage.Image, tlImagePath.Text).ShowDialog();
        }

        private string? SaveFile()
        {
            if (!_isChangedImage)
                return null;

            if (_isNew)
            {
                if (pctImage.Image == null)
                    return null;

                string fileName = Guid.NewGuid().ToString() + ".jpg";
                string fullPath = Path.Combine(_imageFolder, fileName);
                pctImage.Image.Save(fullPath, ImageFormat.Jpeg);
                return fileName;
            }
            else
            {
                if (pctImage.Image != null && string.IsNullOrEmpty(_coin.ImagePath))
                {
                    string fileName = Guid.NewGuid().ToString() + ".jpg";
                    string fullPath = Path.Combine(_imageFolder, fileName);
                    pctImage.Image.Save(fullPath, ImageFormat.Jpeg);
                    return fileName;
                }
                else if (pctImage.Image == null && !string.IsNullOrEmpty(_coin.ImagePath))
                {
                    if (File.Exists(_imageFolder + "\\" + _coin.ImagePath))
                    {
                        //Удаляем файл (Надо подумать, пытаться удалить после сохранения в БД)
                        //TODO  думать при State.Copy
                        File.Delete(_imageFolder + "\\" + _coin.ImagePath);
                    }
                    return null;
                }
                else if (pctImage.Image != null && !string.IsNullOrEmpty(_coin.ImagePath))
                {
                    string fullPath = Path.Combine(_imageFolder, _coin.ImagePath);
                    pctImage.Image.Save(fullPath, ImageFormat.Jpeg);
                    return _coin.ImagePath;
                }
            }
            return null;
        }

        public static Image LoadImageCopy(string filePath)
        {
            using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                // 1. Загружаем временное изображение из потока
                using (var tempImage = Image.FromStream(stream))
                {
                    // 2. Создаем чистую, глубокую копию в памяти в виде Bitmap
                    // Это полностью отвязывает изображение от файла и потока
                    return new Bitmap(tempImage);
                }
            } // Здесь поток безопасно закрывается, но возвращенный Bitmap работает идеально!

            /*using (var stream = new FileStream(filePath, FileMode.Open, FileAccess.Read))
            {
                return Image.FromStream(stream);
            }*/
        }

        private void tlImagePath_Click(object sender, EventArgs e)
        {
            string filePath = _imageFolder + "\\" + _coin.ImagePath;
            // Проверяем, существует ли файл, чтобы избежать ошибки проводника
            if (!File.Exists(filePath))
            {
                MessageBox.Show("Указанный файл не найден:" + filePath, "Файл не найден", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // Обязательно берем полный абсолютный путь
            string fullPath = Path.GetFullPath(filePath);

            // Запускаем проводник с флагом /select
            Process.Start("explorer.exe", $"/select,\"{fullPath}\"");
        }


        private bool CheckPrice(decimal alertPrice, decimal price, AlertDirection direction, AlertType alertType)
        {
            bool isConditionMet = false;

            // LONG
            if (direction == AlertDirection.Long)
            {
                isConditionMet = alertType switch
                {
                    AlertType.Trigger => price <= alertPrice,
                    AlertType.Limit => price >= alertPrice,
                    _ => false
                };
            }
            // SHORT
            else if (direction == AlertDirection.Short)
            {
                isConditionMet = alertType switch
                {
                    AlertType.Trigger => price >= alertPrice,
                    AlertType.Limit => price <= alertPrice,
                    _ => false
                };
            }

            // Если условия СОВПАЛИ, сразу возвращаем true
            if (isConditionMet)
            {
                return true;
            }

            // Если условия НЕ совпали, спрашиваем пользователя через MessageBox
            DialogResult result = MessageBox.Show(
                $"Условия для {txtSymbol.Text} не выполнены. Текущая цена: {price}, Целевая цена: {alertPrice}.\n"
                 + $"Продолжить сохранение?",
                "Подтверждение",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            // Если нажали Yes -> вернет true, если No -> вернет false
            return result == DialogResult.Yes;
        }
    }

    public enum State
    {
        Edit,
        Add,
        Copy
    }
}

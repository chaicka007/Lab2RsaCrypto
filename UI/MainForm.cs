using RsaCrypto.Models;
using RsaCrypto.Services;

namespace RsaCrypto.UI;

public partial class MainForm : Form
{
    // Текущая пара ключей (сгенерированная или импортированная)
    private RsaKeyInfo _keys = new();

    // Внешний открытый ключ (ключ партнёра) для вкладки шифрования
    private string? _externalPublicKey;

    // Внешний закрытый ключ для вкладки дешифрования
    private string? _externalPrivateKey;

    public MainForm()
    {
        InitializeComponent();
        Log("Программа запущена. Для начала работы сгенерируйте ключи на вкладке «Управление ключами».");
    }

    // ================================================================
    //  ВКЛАДКА: УПРАВЛЕНИЕ КЛЮЧАМИ
    // ================================================================

    // ── Генерация новой пары ключей ──────────────────────────────────
    private async void BtnGenerate_Click(object sender, EventArgs e)
    {
        int keySize = cmbKeySize.SelectedIndex switch
        {
            0 => 1024,
            2 => 4096,
            _ => 2048
        };

        btnGenerate.Enabled = false;
        lblKeyStatus.Text   = "Генерация…";
        lblKeyStatus.ForeColor = System.Drawing.Color.Orange;

        Log($"Генерация ключей RSA-{keySize}…");

        // Генерация ключей — вычислительно тяжёлая операция (особенно 4096),
        // поэтому выполняем в фоновом потоке чтобы не заморозить UI
        try
        {
            _keys = await Task.Run(() => RsaService.GenerateKeys(keySize));

            lblKeyStatus.Text      = $"✓  RSA-{_keys.KeySize} — ключи готовы";
            lblKeyStatus.ForeColor = System.Drawing.Color.DarkGreen;
            lblKeyCreated.Text     = $"Создано: {_keys.CreatedAt:dd.MM.yyyy HH:mm:ss}";

            btnExportPublic.Enabled  = true;
            btnExportPrivate.Enabled = true;

            // Показываем открытый ключ в текстовом поле
            txtPublicKeyPreview.Text = FormatXml(_keys.PublicKeyXml ?? "");

            Log($"✓ Ключи RSA-{_keys.KeySize} успешно сгенерированы.");
            Log($"  Открытый ключ готов к экспорту и передаче партнёру.");
        }
        catch (Exception ex)
        {
            Log($"✗ Ошибка генерации: {ex.Message}");
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            btnGenerate.Enabled = true;
        }
    }

    // ── Экспорт открытого ключа ──────────────────────────────────────
    private void BtnExportPublic_Click(object sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Title      = "Сохранить открытый ключ",
            Filter     = "XML-ключ RSA|*.xml|Все файлы|*.*",
            FileName   = $"rsa_public_{_keys.KeySize}bit.xml",
            DefaultExt = "xml"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            RsaService.ExportPublicKey(_keys, dlg.FileName);
            Log($"✓ Открытый ключ сохранён: {dlg.FileName}");
            MessageBox.Show($"Открытый ключ сохранён:\n{dlg.FileName}\n\nПередайте этот файл партнёру для шифрования.",
                "Экспорт выполнен", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Log($"✗ Ошибка экспорта: {ex.Message}");
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Экспорт закрытого ключа ──────────────────────────────────────
    private void BtnExportPrivate_Click(object sender, EventArgs e)
    {
        // Предупреждаем пользователя о важности защиты закрытого ключа
        var confirm = MessageBox.Show(
            "Закрытый ключ содержит секретные параметры.\n" +
            "Храните файл в надёжном месте и никому не передавайте!\n\n" +
            "Продолжить сохранение?",
            "Внимание — закрытый ключ",
            MessageBoxButtons.YesNo,
            MessageBoxIcon.Warning);

        if (confirm != DialogResult.Yes) return;

        using var dlg = new SaveFileDialog
        {
            Title      = "Сохранить закрытый ключ",
            Filter     = "XML-ключ RSA|*.xml|Все файлы|*.*",
            FileName   = $"rsa_private_{_keys.KeySize}bit.xml",
            DefaultExt = "xml"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            RsaService.ExportPrivateKey(_keys, dlg.FileName);
            Log($"✓ Закрытый ключ сохранён: {dlg.FileName}");
        }
        catch (Exception ex)
        {
            Log($"✗ Ошибка экспорта: {ex.Message}");
            MessageBox.Show(ex.Message, "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ── Импорт закрытого ключа ───────────────────────────────────────
    private void BtnImportPrivate_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title  = "Загрузить закрытый ключ RSA",
            Filter = "XML-ключ RSA|*.xml|Все файлы|*.*"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            _keys = RsaService.ImportPrivateKey(dlg.FileName);

            lblImportedKey.Text      = Path.GetFileName(dlg.FileName);
            lblImportedKey.ForeColor = System.Drawing.Color.DarkGreen;
            lblKeyStatus.Text        = $"✓  RSA-{_keys.KeySize} — загружен из файла";
            lblKeyStatus.ForeColor   = System.Drawing.Color.DarkGreen;
            lblKeyCreated.Text       = $"Загружен: {dlg.FileName}";

            btnExportPublic.Enabled  = true;
            btnExportPrivate.Enabled = true;
            txtPublicKeyPreview.Text = FormatXml(_keys.PublicKeyXml ?? "");

            Log($"✓ Закрытый ключ RSA-{_keys.KeySize} загружен из: {dlg.FileName}");
        }
        catch (Exception ex)
        {
            Log($"✗ Ошибка импорта ключа: {ex.Message}");
            MessageBox.Show($"Ошибка загрузки ключа:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // ================================================================
    //  ВКЛАДКА: ШИФРОВАНИЕ
    // ================================================================

    private void BtnEncBrowseInput_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog { Title = "Выберите файл для шифрования", Filter = "Все файлы|*.*" };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        txtEncInputFile.Text = dlg.FileName;

        // Автоматически предлагаем имя выходного файла
        if (string.IsNullOrEmpty(txtEncOutputFile.Text))
            txtEncOutputFile.Text = dlg.FileName + ".enc";
    }

    private void BtnEncBrowseOutput_Click(object sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Title      = "Сохранить зашифрованный файл",
            Filter     = "Зашифрованный файл|*.enc|Все файлы|*.*",
            FileName   = Path.GetFileName(txtEncInputFile.Text) + ".enc",
            DefaultExt = "enc"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        txtEncOutputFile.Text = dlg.FileName;
    }

    // Переключение источника ключа
    private void RdoEncKey_Changed(object sender, EventArgs e)
    {
        bool external = rdoEncExternal.Checked;
        txtEncExternalKey.Enabled = external;
        btnEncBrowseKey.Enabled   = external;
        lblEncKeyInfo.Text = "";
    }

    // Загрузка внешнего открытого ключа (ключ партнёра)
    private void BtnEncBrowseKey_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title  = "Загрузить открытый ключ партнёра",
            Filter = "XML-ключ RSA|*.xml|Все файлы|*.*"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            _externalPublicKey       = RsaService.ImportPublicKey(dlg.FileName);
            txtEncExternalKey.Text   = dlg.FileName;
            int keySize              = RsaService.GetKeySizeFromXml(_externalPublicKey);
            lblEncKeyInfo.Text       = $"Загружен: RSA-{keySize}";
            lblEncKeyInfo.ForeColor  = System.Drawing.Color.DarkGreen;
            Log($"✓ Открытый ключ партнёра загружен (RSA-{keySize}): {dlg.FileName}");
        }
        catch (Exception ex)
        {
            Log($"✗ Ошибка загрузки ключа: {ex.Message}");
            MessageBox.Show($"Ошибка загрузки ключа:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnEncrypt_Click(object sender, EventArgs e)
    {
        // Валидация
        if (string.IsNullOrEmpty(txtEncInputFile.Text) || !File.Exists(txtEncInputFile.Text))
        { MessageBox.Show("Выберите исходный файл.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (string.IsNullOrEmpty(txtEncOutputFile.Text))
        { MessageBox.Show("Укажите файл для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        // Определяем ключ
        string? publicKey = null;
        if (rdoEncOwnPublic.Checked)
        {
            if (!_keys.HasKeys)
            { MessageBox.Show("Сначала сгенерируйте ключи на вкладке «Управление ключами».", "Нет ключей", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            publicKey = _keys.PublicKeyXml;
        }
        else
        {
            if (_externalPublicKey == null)
            { MessageBox.Show("Загрузите открытый ключ партнёра.", "Нет ключа", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            publicKey = _externalPublicKey;
        }

        SetBusy(btnEncrypt, pbEncrypt, true);
        int keySize = RsaService.GetKeySizeFromXml(publicKey!);
        int maxBytes = keySize / 8 - 66;
        Log($"Шифрование файла (только RSA-{keySize}, лимит {maxBytes} байт): {txtEncInputFile.Text}");

        try
        {
            string input  = txtEncInputFile.Text;
            string output = txtEncOutputFile.Text;
            string key    = publicKey!;

            await Task.Run(() => RsaService.EncryptFile(input, output, key));

            long inSize  = new FileInfo(input).Length;
            long outSize = new FileInfo(output).Length;
            Log($"✓ Файл зашифрован успешно.");
            Log($"  Исходный размер: {FormatSize(inSize)}, зашифрованный: {FormatSize(outSize)}");
            Log($"  Сохранён: {output}");

            MessageBox.Show($"Файл успешно зашифрован!\n\nСохранён: {output}\nРазмер: {FormatSize(outSize)}",
                "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Log($"✗ Ошибка шифрования: {ex.Message}");
            MessageBox.Show($"Ошибка шифрования:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(btnEncrypt, pbEncrypt, false);
        }
    }

    // ================================================================
    //  ВКЛАДКА: ДЕШИФРОВАНИЕ
    // ================================================================

    private void BtnDecBrowseInput_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title  = "Выберите зашифрованный файл",
            Filter = "Зашифрованный файл|*.enc|Все файлы|*.*"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        txtDecInputFile.Text = dlg.FileName;

        // Автоматически убираем расширение .enc из имени выходного файла
        if (string.IsNullOrEmpty(txtDecOutputFile.Text))
        {
            string suggested = dlg.FileName.EndsWith(".enc", StringComparison.OrdinalIgnoreCase)
                ? dlg.FileName[..^4]
                : dlg.FileName + ".dec";
            txtDecOutputFile.Text = suggested;
        }
    }

    private void BtnDecBrowseOutput_Click(object sender, EventArgs e)
    {
        using var dlg = new SaveFileDialog
        {
            Title  = "Сохранить расшифрованный файл",
            Filter = "Все файлы|*.*"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;
        txtDecOutputFile.Text = dlg.FileName;
    }

    private void RdoDecKey_Changed(object sender, EventArgs e)
    {
        bool external = rdoDecExternal.Checked;
        txtDecExternalKey.Enabled = external;
        btnDecBrowseKey.Enabled   = external;
    }

    private void BtnDecBrowseKey_Click(object sender, EventArgs e)
    {
        using var dlg = new OpenFileDialog
        {
            Title  = "Загрузить закрытый ключ",
            Filter = "XML-ключ RSA|*.xml|Все файлы|*.*"
        };
        if (dlg.ShowDialog() != DialogResult.OK) return;

        try
        {
            var imported        = RsaService.ImportPrivateKey(dlg.FileName);
            _externalPrivateKey = imported.PrivateKeyXml;
            txtDecExternalKey.Text = dlg.FileName;
            Log($"✓ Закрытый ключ загружен (RSA-{imported.KeySize}): {dlg.FileName}");
        }
        catch (Exception ex)
        {
            Log($"✗ Ошибка загрузки ключа: {ex.Message}");
            MessageBox.Show($"Ошибка загрузки ключа:\n{ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private async void BtnDecrypt_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrEmpty(txtDecInputFile.Text) || !File.Exists(txtDecInputFile.Text))
        { MessageBox.Show("Выберите зашифрованный файл.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (string.IsNullOrEmpty(txtDecOutputFile.Text))
        { MessageBox.Show("Укажите файл для сохранения.", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        string? privateKey = null;
        if (rdoDecOwnPrivate.Checked)
        {
            if (!_keys.HasKeys)
            { MessageBox.Show("Сначала сгенерируйте или загрузите закрытый ключ.", "Нет ключа", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            privateKey = _keys.PrivateKeyXml;
        }
        else
        {
            if (_externalPrivateKey == null)
            { MessageBox.Show("Загрузите закрытый ключ из файла.", "Нет ключа", MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            privateKey = _externalPrivateKey;
        }

        SetBusy(btnDecrypt, pbDecrypt, true);
        Log($"Дешифрование файла: {txtDecInputFile.Text}");

        try
        {
            string input    = txtDecInputFile.Text;
            string output   = txtDecOutputFile.Text;
            string key      = privateKey!;

            await Task.Run(() => RsaService.DecryptFile(input, output, key));

            long outSize = new FileInfo(output).Length;
            Log($"✓ Файл дешифрован успешно.");
            Log($"  Восстановленный размер: {FormatSize(outSize)}");
            Log($"  Сохранён: {output}");

            MessageBox.Show($"Файл успешно дешифрован!\n\nСохранён: {output}\nРазмер: {FormatSize(outSize)}",
                "Готово", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            Log($"✗ Ошибка дешифрования: {ex.Message}");
            MessageBox.Show($"Ошибка дешифрования:\n{ex.Message}\n\nУбедитесь, что используется правильный закрытый ключ.",
                "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(btnDecrypt, pbDecrypt, false);
        }
    }

    // ================================================================
    //  ЛОГ
    // ================================================================

    private void BtnClearLog_Click(object sender, EventArgs e) => txtLog.Clear();

    // ================================================================
    //  ВСПОМОГАТЕЛЬНЫЕ МЕТОДЫ
    // ================================================================

    /// <summary>Добавляет строку в лог с временной меткой.</summary>
    private void Log(string message)
    {
        string line = $"[{DateTime.Now:HH:mm:ss}] {message}";
        if (txtLog.InvokeRequired)
            txtLog.Invoke(() => AppendLog(line));
        else
            AppendLog(line);
    }

    private void AppendLog(string line)
    {
        txtLog.AppendText(line + Environment.NewLine);
        txtLog.ScrollToCaret();
    }

    /// <summary>Включает/выключает анимацию прогресс-бара и кнопку.</summary>
    private static void SetBusy(Button btn, ProgressBar pb, bool busy)
    {
        btn.Enabled = !busy;
        pb.MarqueeAnimationSpeed = busy ? 30 : 0;
        if (!busy) pb.Value = 0;
    }

    /// <summary>Форматирует XML с переносами строк для читаемости.</summary>
    private static string FormatXml(string xml)
    {
        try
        {
            var doc = new System.Xml.XmlDocument();
            doc.LoadXml(xml);
            var sb  = new System.Text.StringBuilder();
            var settings = new System.Xml.XmlWriterSettings { Indent = true, IndentChars = "  " };
            using var writer = System.Xml.XmlWriter.Create(sb, settings);
            doc.Save(writer);
            return sb.ToString();
        }
        catch { return xml; }
    }

    private static string FormatSize(long bytes) => bytes switch
    {
        < 1024        => $"{bytes} Б",
        < 1024 * 1024 => $"{bytes / 1024.0:F1} КБ",
        _             => $"{bytes / 1024.0 / 1024.0:F1} МБ"
    };
}

namespace RsaCrypto.UI
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.tabControl         = new System.Windows.Forms.TabControl();
            this.tabKeys            = new System.Windows.Forms.TabPage();
            this.tabEncrypt         = new System.Windows.Forms.TabPage();
            this.tabDecrypt         = new System.Windows.Forms.TabPage();
            this.tabLog             = new System.Windows.Forms.TabPage();

            // ── Вкладка «Управление ключами» ──
            this.grpGenerate        = new System.Windows.Forms.GroupBox();
            this.lblKeySize         = new System.Windows.Forms.Label();
            this.cmbKeySize         = new System.Windows.Forms.ComboBox();
            this.btnGenerate        = new System.Windows.Forms.Button();
            this.grpKeyStatus       = new System.Windows.Forms.GroupBox();
            this.lblStatusTitle     = new System.Windows.Forms.Label();
            this.lblKeyStatus       = new System.Windows.Forms.Label();
            this.lblKeyCreated      = new System.Windows.Forms.Label();
            this.grpExport          = new System.Windows.Forms.GroupBox();
            this.btnExportPublic    = new System.Windows.Forms.Button();
            this.btnExportPrivate   = new System.Windows.Forms.Button();
            this.grpImport          = new System.Windows.Forms.GroupBox();
            this.btnImportPrivate   = new System.Windows.Forms.Button();
            this.lblImportedKey     = new System.Windows.Forms.Label();
            this.txtPublicKeyPreview= new System.Windows.Forms.TextBox();
            this.lblPublicKeyLabel  = new System.Windows.Forms.Label();

            // ── Вкладка «Шифрование» ──
            this.grpEncInput        = new System.Windows.Forms.GroupBox();
            this.lblEncFile         = new System.Windows.Forms.Label();
            this.txtEncInputFile    = new System.Windows.Forms.TextBox();
            this.btnEncBrowseInput  = new System.Windows.Forms.Button();
            this.lblEncOutput       = new System.Windows.Forms.Label();
            this.txtEncOutputFile   = new System.Windows.Forms.TextBox();
            this.btnEncBrowseOutput = new System.Windows.Forms.Button();
            this.grpEncKey          = new System.Windows.Forms.GroupBox();
            this.rdoEncOwnPublic    = new System.Windows.Forms.RadioButton();
            this.rdoEncExternal     = new System.Windows.Forms.RadioButton();
            this.txtEncExternalKey  = new System.Windows.Forms.TextBox();
            this.btnEncBrowseKey    = new System.Windows.Forms.Button();
            this.lblEncKeyInfo      = new System.Windows.Forms.Label();
            this.btnEncrypt         = new System.Windows.Forms.Button();
            this.pbEncrypt          = new System.Windows.Forms.ProgressBar();

            // ── Вкладка «Дешифрование» ──
            this.grpDecInput        = new System.Windows.Forms.GroupBox();
            this.lblDecFile         = new System.Windows.Forms.Label();
            this.txtDecInputFile    = new System.Windows.Forms.TextBox();
            this.btnDecBrowseInput  = new System.Windows.Forms.Button();
            this.lblDecOutput       = new System.Windows.Forms.Label();
            this.txtDecOutputFile   = new System.Windows.Forms.TextBox();
            this.btnDecBrowseOutput = new System.Windows.Forms.Button();
            this.grpDecKey          = new System.Windows.Forms.GroupBox();
            this.rdoDecOwnPrivate   = new System.Windows.Forms.RadioButton();
            this.rdoDecExternal     = new System.Windows.Forms.RadioButton();
            this.txtDecExternalKey  = new System.Windows.Forms.TextBox();
            this.btnDecBrowseKey    = new System.Windows.Forms.Button();
            this.btnDecrypt         = new System.Windows.Forms.Button();
            this.pbDecrypt          = new System.Windows.Forms.ProgressBar();

            // ── Лог ──
            this.txtLog             = new System.Windows.Forms.TextBox();
            this.btnClearLog        = new System.Windows.Forms.Button();

            this.tabControl.SuspendLayout();
            this.tabKeys.SuspendLayout();
            this.tabEncrypt.SuspendLayout();
            this.tabDecrypt.SuspendLayout();
            this.tabLog.SuspendLayout();
            this.grpGenerate.SuspendLayout();
            this.grpKeyStatus.SuspendLayout();
            this.grpExport.SuspendLayout();
            this.grpImport.SuspendLayout();
            this.grpEncInput.SuspendLayout();
            this.grpEncKey.SuspendLayout();
            this.grpDecInput.SuspendLayout();
            this.grpDecKey.SuspendLayout();
            this.SuspendLayout();

            // ── tabControl ──────────────────────────────────────────
            this.tabControl.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.tabControl.Controls.Add(this.tabKeys);
            this.tabControl.Controls.Add(this.tabEncrypt);
            this.tabControl.Controls.Add(this.tabDecrypt);
            this.tabControl.Controls.Add(this.tabLog);
            this.tabControl.Location = new System.Drawing.Point(12, 12);
            this.tabControl.Name = "tabControl";
            this.tabControl.SelectedIndex = 0;
            this.tabControl.Size = new System.Drawing.Size(860, 590);
            this.tabControl.TabIndex = 0;

            // ── tabKeys ─────────────────────────────────────────────
            this.tabKeys.Controls.Add(this.grpGenerate);
            this.tabKeys.Controls.Add(this.grpKeyStatus);
            this.tabKeys.Controls.Add(this.grpExport);
            this.tabKeys.Controls.Add(this.grpImport);
            this.tabKeys.Controls.Add(this.lblPublicKeyLabel);
            this.tabKeys.Controls.Add(this.txtPublicKeyPreview);
            this.tabKeys.Location = new System.Drawing.Point(4, 24);
            this.tabKeys.Name = "tabKeys";
            this.tabKeys.Size = new System.Drawing.Size(852, 562);
            this.tabKeys.TabIndex = 0;
            this.tabKeys.Text = "  🔑 Управление ключами  ";
            this.tabKeys.UseVisualStyleBackColor = true;

            // grpGenerate
            this.grpGenerate.Location = new System.Drawing.Point(12, 12);
            this.grpGenerate.Name = "grpGenerate";
            this.grpGenerate.Size = new System.Drawing.Size(280, 80);
            this.grpGenerate.TabIndex = 0;
            this.grpGenerate.TabStop = false;
            this.grpGenerate.Text = "Генерация ключей";
            this.grpGenerate.Controls.Add(this.lblKeySize);
            this.grpGenerate.Controls.Add(this.cmbKeySize);
            this.grpGenerate.Controls.Add(this.btnGenerate);

            this.lblKeySize.AutoSize = true;
            this.lblKeySize.Location = new System.Drawing.Point(12, 32);
            this.lblKeySize.Name = "lblKeySize";
            this.lblKeySize.Text = "Размер ключа:";

            this.cmbKeySize.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbKeySize.Items.AddRange(new object[] { "1024 бит", "2048 бит", "4096 бит" });
            this.cmbKeySize.SelectedIndex = 1;
            this.cmbKeySize.Location = new System.Drawing.Point(110, 28);
            this.cmbKeySize.Name = "cmbKeySize";
            this.cmbKeySize.Size = new System.Drawing.Size(90, 23);
            this.cmbKeySize.TabIndex = 1;

            this.btnGenerate.Location = new System.Drawing.Point(210, 26);
            this.btnGenerate.Name = "btnGenerate";
            this.btnGenerate.Size = new System.Drawing.Size(58, 28);
            this.btnGenerate.TabIndex = 2;
            this.btnGenerate.Text = "Создать";
            this.btnGenerate.UseVisualStyleBackColor = true;
            this.btnGenerate.Click += new System.EventHandler(this.BtnGenerate_Click);

            // grpKeyStatus
            this.grpKeyStatus.Location = new System.Drawing.Point(304, 12);
            this.grpKeyStatus.Name = "grpKeyStatus";
            this.grpKeyStatus.Size = new System.Drawing.Size(530, 80);
            this.grpKeyStatus.TabIndex = 1;
            this.grpKeyStatus.TabStop = false;
            this.grpKeyStatus.Text = "Статус текущих ключей";
            this.grpKeyStatus.Controls.Add(this.lblStatusTitle);
            this.grpKeyStatus.Controls.Add(this.lblKeyStatus);
            this.grpKeyStatus.Controls.Add(this.lblKeyCreated);

            this.lblStatusTitle.AutoSize = true;
            this.lblStatusTitle.Location = new System.Drawing.Point(12, 28);
            this.lblStatusTitle.Name = "lblStatusTitle";
            this.lblStatusTitle.Text = "Состояние:";

            this.lblKeyStatus.AutoSize = true;
            this.lblKeyStatus.Font = new System.Drawing.Font("Segoe UI", 9.5f, System.Drawing.FontStyle.Bold);
            this.lblKeyStatus.ForeColor = System.Drawing.Color.Gray;
            this.lblKeyStatus.Location = new System.Drawing.Point(90, 28);
            this.lblKeyStatus.Name = "lblKeyStatus";
            this.lblKeyStatus.Text = "Ключи не сгенерированы";

            this.lblKeyCreated.AutoSize = true;
            this.lblKeyCreated.ForeColor = System.Drawing.Color.Gray;
            this.lblKeyCreated.Location = new System.Drawing.Point(12, 52);
            this.lblKeyCreated.Name = "lblKeyCreated";
            this.lblKeyCreated.Text = "";

            // grpExport
            this.grpExport.Location = new System.Drawing.Point(12, 104);
            this.grpExport.Name = "grpExport";
            this.grpExport.Size = new System.Drawing.Size(280, 80);
            this.grpExport.TabIndex = 2;
            this.grpExport.TabStop = false;
            this.grpExport.Text = "Экспорт ключей в XML";
            this.grpExport.Controls.Add(this.btnExportPublic);
            this.grpExport.Controls.Add(this.btnExportPrivate);

            this.btnExportPublic.Enabled = false;
            this.btnExportPublic.Location = new System.Drawing.Point(12, 30);
            this.btnExportPublic.Name = "btnExportPublic";
            this.btnExportPublic.Size = new System.Drawing.Size(120, 32);
            this.btnExportPublic.TabIndex = 0;
            this.btnExportPublic.Text = "💾 Открытый ключ";
            this.btnExportPublic.UseVisualStyleBackColor = true;
            this.btnExportPublic.Click += new System.EventHandler(this.BtnExportPublic_Click);

            this.btnExportPrivate.Enabled = false;
            this.btnExportPrivate.Location = new System.Drawing.Point(146, 30);
            this.btnExportPrivate.Name = "btnExportPrivate";
            this.btnExportPrivate.Size = new System.Drawing.Size(120, 32);
            this.btnExportPrivate.TabIndex = 1;
            this.btnExportPrivate.Text = "💾 Закрытый ключ";
            this.btnExportPrivate.UseVisualStyleBackColor = true;
            this.btnExportPrivate.Click += new System.EventHandler(this.BtnExportPrivate_Click);

            // grpImport
            this.grpImport.Location = new System.Drawing.Point(304, 104);
            this.grpImport.Name = "grpImport";
            this.grpImport.Size = new System.Drawing.Size(530, 80);
            this.grpImport.TabIndex = 3;
            this.grpImport.TabStop = false;
            this.grpImport.Text = "Импорт закрытого ключа (для дешифрования)";
            this.grpImport.Controls.Add(this.btnImportPrivate);
            this.grpImport.Controls.Add(this.lblImportedKey);

            this.btnImportPrivate.Location = new System.Drawing.Point(12, 30);
            this.btnImportPrivate.Name = "btnImportPrivate";
            this.btnImportPrivate.Size = new System.Drawing.Size(160, 32);
            this.btnImportPrivate.TabIndex = 0;
            this.btnImportPrivate.Text = "📂 Загрузить ключ (.xml)";
            this.btnImportPrivate.UseVisualStyleBackColor = true;
            this.btnImportPrivate.Click += new System.EventHandler(this.BtnImportPrivate_Click);

            this.lblImportedKey.AutoSize = true;
            this.lblImportedKey.ForeColor = System.Drawing.Color.Gray;
            this.lblImportedKey.Location = new System.Drawing.Point(182, 37);
            this.lblImportedKey.Name = "lblImportedKey";
            this.lblImportedKey.Text = "Ключ не загружен";

            // Превью открытого ключа
            this.lblPublicKeyLabel.AutoSize = true;
            this.lblPublicKeyLabel.Location = new System.Drawing.Point(12, 198);
            this.lblPublicKeyLabel.Name = "lblPublicKeyLabel";
            this.lblPublicKeyLabel.Text = "Открытый ключ (XML) — для передачи партнёру:";
            this.lblPublicKeyLabel.Font = new System.Drawing.Font("Segoe UI", 9f, System.Drawing.FontStyle.Bold);

            this.txtPublicKeyPreview.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtPublicKeyPreview.BackColor = System.Drawing.Color.FromArgb(245, 245, 250);
            this.txtPublicKeyPreview.Font = new System.Drawing.Font("Consolas", 8.5f);
            this.txtPublicKeyPreview.Location = new System.Drawing.Point(12, 218);
            this.txtPublicKeyPreview.Multiline = true;
            this.txtPublicKeyPreview.Name = "txtPublicKeyPreview";
            this.txtPublicKeyPreview.ReadOnly = true;
            this.txtPublicKeyPreview.ScrollBars = System.Windows.Forms.ScrollBars.Both;
            this.txtPublicKeyPreview.Size = new System.Drawing.Size(822, 328);
            this.txtPublicKeyPreview.TabIndex = 10;
            this.txtPublicKeyPreview.WordWrap = false;

            // ── tabEncrypt ──────────────────────────────────────────
            this.tabEncrypt.Controls.Add(this.grpEncInput);
            this.tabEncrypt.Controls.Add(this.grpEncKey);
            this.tabEncrypt.Controls.Add(this.btnEncrypt);
            this.tabEncrypt.Controls.Add(this.pbEncrypt);
            this.tabEncrypt.Location = new System.Drawing.Point(4, 24);
            this.tabEncrypt.Name = "tabEncrypt";
            this.tabEncrypt.Size = new System.Drawing.Size(852, 562);
            this.tabEncrypt.TabIndex = 1;
            this.tabEncrypt.Text = "  🔒 Шифрование  ";
            this.tabEncrypt.UseVisualStyleBackColor = true;

            // grpEncInput
            this.grpEncInput.Location = new System.Drawing.Point(12, 12);
            this.grpEncInput.Name = "grpEncInput";
            this.grpEncInput.Size = new System.Drawing.Size(822, 110);
            this.grpEncInput.TabIndex = 0;
            this.grpEncInput.TabStop = false;
            this.grpEncInput.Text = "Файлы";
            this.grpEncInput.Controls.Add(this.lblEncFile);
            this.grpEncInput.Controls.Add(this.txtEncInputFile);
            this.grpEncInput.Controls.Add(this.btnEncBrowseInput);
            this.grpEncInput.Controls.Add(this.lblEncOutput);
            this.grpEncInput.Controls.Add(this.txtEncOutputFile);
            this.grpEncInput.Controls.Add(this.btnEncBrowseOutput);

            this.lblEncFile.AutoSize = true;
            this.lblEncFile.Location = new System.Drawing.Point(12, 28);
            this.lblEncFile.Name = "lblEncFile";
            this.lblEncFile.Text = "Исходный файл:";

            this.txtEncInputFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEncInputFile.Location = new System.Drawing.Point(120, 24);
            this.txtEncInputFile.Name = "txtEncInputFile";
            this.txtEncInputFile.ReadOnly = true;
            this.txtEncInputFile.Size = new System.Drawing.Size(590, 23);
            this.txtEncInputFile.TabIndex = 1;

            this.btnEncBrowseInput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEncBrowseInput.Location = new System.Drawing.Point(720, 22);
            this.btnEncBrowseInput.Name = "btnEncBrowseInput";
            this.btnEncBrowseInput.Size = new System.Drawing.Size(86, 28);
            this.btnEncBrowseInput.TabIndex = 2;
            this.btnEncBrowseInput.Text = "Обзор…";
            this.btnEncBrowseInput.UseVisualStyleBackColor = true;
            this.btnEncBrowseInput.Click += new System.EventHandler(this.BtnEncBrowseInput_Click);

            this.lblEncOutput.AutoSize = true;
            this.lblEncOutput.Location = new System.Drawing.Point(12, 68);
            this.lblEncOutput.Name = "lblEncOutput";
            this.lblEncOutput.Text = "Сохранить как:";

            this.txtEncOutputFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEncOutputFile.Location = new System.Drawing.Point(120, 64);
            this.txtEncOutputFile.Name = "txtEncOutputFile";
            this.txtEncOutputFile.ReadOnly = true;
            this.txtEncOutputFile.Size = new System.Drawing.Size(590, 23);
            this.txtEncOutputFile.TabIndex = 4;

            this.btnEncBrowseOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEncBrowseOutput.Location = new System.Drawing.Point(720, 62);
            this.btnEncBrowseOutput.Name = "btnEncBrowseOutput";
            this.btnEncBrowseOutput.Size = new System.Drawing.Size(86, 28);
            this.btnEncBrowseOutput.TabIndex = 5;
            this.btnEncBrowseOutput.Text = "Обзор…";
            this.btnEncBrowseOutput.UseVisualStyleBackColor = true;
            this.btnEncBrowseOutput.Click += new System.EventHandler(this.BtnEncBrowseOutput_Click);

            // grpEncKey
            this.grpEncKey.Location = new System.Drawing.Point(12, 134);
            this.grpEncKey.Name = "grpEncKey";
            this.grpEncKey.Size = new System.Drawing.Size(822, 120);
            this.grpEncKey.TabIndex = 1;
            this.grpEncKey.TabStop = false;
            this.grpEncKey.Text = "Открытый ключ для шифрования";
            this.grpEncKey.Controls.Add(this.rdoEncOwnPublic);
            this.grpEncKey.Controls.Add(this.rdoEncExternal);
            this.grpEncKey.Controls.Add(this.txtEncExternalKey);
            this.grpEncKey.Controls.Add(this.btnEncBrowseKey);
            this.grpEncKey.Controls.Add(this.lblEncKeyInfo);

            this.rdoEncOwnPublic.AutoSize = true;
            this.rdoEncOwnPublic.Checked = true;
            this.rdoEncOwnPublic.Location = new System.Drawing.Point(12, 28);
            this.rdoEncOwnPublic.Name = "rdoEncOwnPublic";
            this.rdoEncOwnPublic.Text = "Использовать свой сгенерированный открытый ключ";
            this.rdoEncOwnPublic.TabIndex = 0;
            this.rdoEncOwnPublic.CheckedChanged += new System.EventHandler(this.RdoEncKey_Changed);

            this.rdoEncExternal.AutoSize = true;
            this.rdoEncExternal.Location = new System.Drawing.Point(12, 58);
            this.rdoEncExternal.Name = "rdoEncExternal";
            this.rdoEncExternal.Text = "Загрузить открытый ключ из файла (ключ партнёра):";
            this.rdoEncExternal.TabIndex = 1;
            this.rdoEncExternal.CheckedChanged += new System.EventHandler(this.RdoEncKey_Changed);

            this.txtEncExternalKey.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtEncExternalKey.Enabled = false;
            this.txtEncExternalKey.Location = new System.Drawing.Point(30, 84);
            this.txtEncExternalKey.Name = "txtEncExternalKey";
            this.txtEncExternalKey.ReadOnly = true;
            this.txtEncExternalKey.Size = new System.Drawing.Size(670, 23);
            this.txtEncExternalKey.TabIndex = 2;

            this.btnEncBrowseKey.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnEncBrowseKey.Enabled = false;
            this.btnEncBrowseKey.Location = new System.Drawing.Point(710, 82);
            this.btnEncBrowseKey.Name = "btnEncBrowseKey";
            this.btnEncBrowseKey.Size = new System.Drawing.Size(96, 28);
            this.btnEncBrowseKey.TabIndex = 3;
            this.btnEncBrowseKey.Text = "Выбрать…";
            this.btnEncBrowseKey.UseVisualStyleBackColor = true;
            this.btnEncBrowseKey.Click += new System.EventHandler(this.BtnEncBrowseKey_Click);

            this.lblEncKeyInfo.AutoSize = true;
            this.lblEncKeyInfo.ForeColor = System.Drawing.Color.Gray;
            this.lblEncKeyInfo.Location = new System.Drawing.Point(12, 100);
            this.lblEncKeyInfo.Name = "lblEncKeyInfo";
            this.lblEncKeyInfo.Text = "";

            this.btnEncrypt.Location = new System.Drawing.Point(12, 270);
            this.btnEncrypt.Name = "btnEncrypt";
            this.btnEncrypt.Size = new System.Drawing.Size(200, 40);
            this.btnEncrypt.TabIndex = 2;
            this.btnEncrypt.Text = "🔒  Зашифровать файл";
            this.btnEncrypt.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.btnEncrypt.UseVisualStyleBackColor = true;
            this.btnEncrypt.Click += new System.EventHandler(this.BtnEncrypt_Click);

            this.pbEncrypt.Location = new System.Drawing.Point(12, 322);
            this.pbEncrypt.Name = "pbEncrypt";
            this.pbEncrypt.Size = new System.Drawing.Size(822, 18);
            this.pbEncrypt.TabIndex = 3;
            this.pbEncrypt.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.pbEncrypt.MarqueeAnimationSpeed = 0;

            // ── tabDecrypt ──────────────────────────────────────────
            this.tabDecrypt.Controls.Add(this.grpDecInput);
            this.tabDecrypt.Controls.Add(this.grpDecKey);
            this.tabDecrypt.Controls.Add(this.btnDecrypt);
            this.tabDecrypt.Controls.Add(this.pbDecrypt);
            this.tabDecrypt.Location = new System.Drawing.Point(4, 24);
            this.tabDecrypt.Name = "tabDecrypt";
            this.tabDecrypt.Size = new System.Drawing.Size(852, 562);
            this.tabDecrypt.TabIndex = 2;
            this.tabDecrypt.Text = "  🔓 Дешифрование  ";
            this.tabDecrypt.UseVisualStyleBackColor = true;

            // grpDecInput
            this.grpDecInput.Location = new System.Drawing.Point(12, 12);
            this.grpDecInput.Name = "grpDecInput";
            this.grpDecInput.Size = new System.Drawing.Size(822, 110);
            this.grpDecInput.TabIndex = 0;
            this.grpDecInput.TabStop = false;
            this.grpDecInput.Text = "Файлы";
            this.grpDecInput.Controls.Add(this.lblDecFile);
            this.grpDecInput.Controls.Add(this.txtDecInputFile);
            this.grpDecInput.Controls.Add(this.btnDecBrowseInput);
            this.grpDecInput.Controls.Add(this.lblDecOutput);
            this.grpDecInput.Controls.Add(this.txtDecOutputFile);
            this.grpDecInput.Controls.Add(this.btnDecBrowseOutput);

            this.lblDecFile.AutoSize = true;
            this.lblDecFile.Location = new System.Drawing.Point(12, 28);
            this.lblDecFile.Name = "lblDecFile";
            this.lblDecFile.Text = "Зашифрованный файл:";

            this.txtDecInputFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDecInputFile.Location = new System.Drawing.Point(148, 24);
            this.txtDecInputFile.Name = "txtDecInputFile";
            this.txtDecInputFile.ReadOnly = true;
            this.txtDecInputFile.Size = new System.Drawing.Size(562, 23);
            this.txtDecInputFile.TabIndex = 1;

            this.btnDecBrowseInput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDecBrowseInput.Location = new System.Drawing.Point(720, 22);
            this.btnDecBrowseInput.Name = "btnDecBrowseInput";
            this.btnDecBrowseInput.Size = new System.Drawing.Size(86, 28);
            this.btnDecBrowseInput.TabIndex = 2;
            this.btnDecBrowseInput.Text = "Обзор…";
            this.btnDecBrowseInput.UseVisualStyleBackColor = true;
            this.btnDecBrowseInput.Click += new System.EventHandler(this.BtnDecBrowseInput_Click);

            this.lblDecOutput.AutoSize = true;
            this.lblDecOutput.Location = new System.Drawing.Point(12, 68);
            this.lblDecOutput.Name = "lblDecOutput";
            this.lblDecOutput.Text = "Сохранить как:";

            this.txtDecOutputFile.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDecOutputFile.Location = new System.Drawing.Point(148, 64);
            this.txtDecOutputFile.Name = "txtDecOutputFile";
            this.txtDecOutputFile.ReadOnly = true;
            this.txtDecOutputFile.Size = new System.Drawing.Size(562, 23);
            this.txtDecOutputFile.TabIndex = 4;

            this.btnDecBrowseOutput.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDecBrowseOutput.Location = new System.Drawing.Point(720, 62);
            this.btnDecBrowseOutput.Name = "btnDecBrowseOutput";
            this.btnDecBrowseOutput.Size = new System.Drawing.Size(86, 28);
            this.btnDecBrowseOutput.TabIndex = 5;
            this.btnDecBrowseOutput.Text = "Обзор…";
            this.btnDecBrowseOutput.UseVisualStyleBackColor = true;
            this.btnDecBrowseOutput.Click += new System.EventHandler(this.BtnDecBrowseOutput_Click);

            // grpDecKey
            this.grpDecKey.Location = new System.Drawing.Point(12, 134);
            this.grpDecKey.Name = "grpDecKey";
            this.grpDecKey.Size = new System.Drawing.Size(822, 110);
            this.grpDecKey.TabIndex = 1;
            this.grpDecKey.TabStop = false;
            this.grpDecKey.Text = "Закрытый ключ для дешифрования";
            this.grpDecKey.Controls.Add(this.rdoDecOwnPrivate);
            this.grpDecKey.Controls.Add(this.rdoDecExternal);
            this.grpDecKey.Controls.Add(this.txtDecExternalKey);
            this.grpDecKey.Controls.Add(this.btnDecBrowseKey);

            this.rdoDecOwnPrivate.AutoSize = true;
            this.rdoDecOwnPrivate.Checked = true;
            this.rdoDecOwnPrivate.Location = new System.Drawing.Point(12, 28);
            this.rdoDecOwnPrivate.Name = "rdoDecOwnPrivate";
            this.rdoDecOwnPrivate.Text = "Использовать свой сгенерированный закрытый ключ";
            this.rdoDecOwnPrivate.TabIndex = 0;
            this.rdoDecOwnPrivate.CheckedChanged += new System.EventHandler(this.RdoDecKey_Changed);

            this.rdoDecExternal.AutoSize = true;
            this.rdoDecExternal.Location = new System.Drawing.Point(12, 58);
            this.rdoDecExternal.Name = "rdoDecExternal";
            this.rdoDecExternal.Text = "Загрузить закрытый ключ из файла:";
            this.rdoDecExternal.TabIndex = 1;
            this.rdoDecExternal.CheckedChanged += new System.EventHandler(this.RdoDecKey_Changed);

            this.txtDecExternalKey.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtDecExternalKey.Enabled = false;
            this.txtDecExternalKey.Location = new System.Drawing.Point(30, 82);
            this.txtDecExternalKey.Name = "txtDecExternalKey";
            this.txtDecExternalKey.ReadOnly = true;
            this.txtDecExternalKey.Size = new System.Drawing.Size(670, 23);
            this.txtDecExternalKey.TabIndex = 2;

            this.btnDecBrowseKey.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.btnDecBrowseKey.Enabled = false;
            this.btnDecBrowseKey.Location = new System.Drawing.Point(710, 80);
            this.btnDecBrowseKey.Name = "btnDecBrowseKey";
            this.btnDecBrowseKey.Size = new System.Drawing.Size(96, 28);
            this.btnDecBrowseKey.TabIndex = 3;
            this.btnDecBrowseKey.Text = "Выбрать…";
            this.btnDecBrowseKey.UseVisualStyleBackColor = true;
            this.btnDecBrowseKey.Click += new System.EventHandler(this.BtnDecBrowseKey_Click);

            this.btnDecrypt.Location = new System.Drawing.Point(12, 260);
            this.btnDecrypt.Name = "btnDecrypt";
            this.btnDecrypt.Size = new System.Drawing.Size(200, 40);
            this.btnDecrypt.TabIndex = 2;
            this.btnDecrypt.Text = "🔓  Дешифровать файл";
            this.btnDecrypt.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            this.btnDecrypt.UseVisualStyleBackColor = true;
            this.btnDecrypt.Click += new System.EventHandler(this.BtnDecrypt_Click);

            this.pbDecrypt.Location = new System.Drawing.Point(12, 312);
            this.pbDecrypt.Name = "pbDecrypt";
            this.pbDecrypt.Size = new System.Drawing.Size(822, 18);
            this.pbDecrypt.TabIndex = 3;
            this.pbDecrypt.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.pbDecrypt.MarqueeAnimationSpeed = 0;

            // ── tabLog ──────────────────────────────────────────────
            this.tabLog.Controls.Add(this.txtLog);
            this.tabLog.Controls.Add(this.btnClearLog);
            this.tabLog.Location = new System.Drawing.Point(4, 24);
            this.tabLog.Name = "tabLog";
            this.tabLog.Size = new System.Drawing.Size(852, 562);
            this.tabLog.TabIndex = 3;
            this.tabLog.Text = "  📋 Журнал  ";
            this.tabLog.UseVisualStyleBackColor = true;

            this.txtLog.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) | System.Windows.Forms.AnchorStyles.Left) | System.Windows.Forms.AnchorStyles.Right)));
            this.txtLog.BackColor = System.Drawing.Color.FromArgb(245, 245, 250);
            this.txtLog.Font = new System.Drawing.Font("Consolas", 9f);
            this.txtLog.Location = new System.Drawing.Point(12, 12);
            this.txtLog.Multiline = true;
            this.txtLog.Name = "txtLog";
            this.txtLog.ReadOnly = true;
            this.txtLog.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtLog.Size = new System.Drawing.Size(822, 500);
            this.txtLog.TabIndex = 0;

            this.btnClearLog.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnClearLog.Location = new System.Drawing.Point(734, 520);
            this.btnClearLog.Name = "btnClearLog";
            this.btnClearLog.Size = new System.Drawing.Size(100, 28);
            this.btnClearLog.TabIndex = 1;
            this.btnClearLog.Text = "Очистить";
            this.btnClearLog.UseVisualStyleBackColor = true;
            this.btnClearLog.Click += new System.EventHandler(this.BtnClearLog_Click);

            // ── MainForm ────────────────────────────────────────────
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(884, 614);
            this.Controls.Add(this.tabControl);
            this.MinimumSize = new System.Drawing.Size(760, 560);
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "RSA Шифрование — .NET 8";

            this.tabControl.ResumeLayout(false);
            this.tabKeys.ResumeLayout(false);
            this.tabKeys.PerformLayout();
            this.tabEncrypt.ResumeLayout(false);
            this.tabDecrypt.ResumeLayout(false);
            this.tabLog.ResumeLayout(false);
            this.tabLog.PerformLayout();
            this.grpGenerate.ResumeLayout(false);
            this.grpGenerate.PerformLayout();
            this.grpKeyStatus.ResumeLayout(false);
            this.grpKeyStatus.PerformLayout();
            this.grpExport.ResumeLayout(false);
            this.grpImport.ResumeLayout(false);
            this.grpImport.PerformLayout();
            this.grpEncInput.ResumeLayout(false);
            this.grpEncInput.PerformLayout();
            this.grpEncKey.ResumeLayout(false);
            this.grpEncKey.PerformLayout();
            this.grpDecInput.ResumeLayout(false);
            this.grpDecInput.PerformLayout();
            this.grpDecKey.ResumeLayout(false);
            this.grpDecKey.PerformLayout();
            this.ResumeLayout(false);
        }

        // Объявления полей
        private System.Windows.Forms.TabControl   tabControl;
        private System.Windows.Forms.TabPage      tabKeys;
        private System.Windows.Forms.TabPage      tabEncrypt;
        private System.Windows.Forms.TabPage      tabDecrypt;
        private System.Windows.Forms.TabPage      tabLog;

        private System.Windows.Forms.GroupBox     grpGenerate;
        private System.Windows.Forms.Label        lblKeySize;
        private System.Windows.Forms.ComboBox     cmbKeySize;
        private System.Windows.Forms.Button       btnGenerate;
        private System.Windows.Forms.GroupBox     grpKeyStatus;
        private System.Windows.Forms.Label        lblStatusTitle;
        private System.Windows.Forms.Label        lblKeyStatus;
        private System.Windows.Forms.Label        lblKeyCreated;
        private System.Windows.Forms.GroupBox     grpExport;
        private System.Windows.Forms.Button       btnExportPublic;
        private System.Windows.Forms.Button       btnExportPrivate;
        private System.Windows.Forms.GroupBox     grpImport;
        private System.Windows.Forms.Button       btnImportPrivate;
        private System.Windows.Forms.Label        lblImportedKey;
        private System.Windows.Forms.Label        lblPublicKeyLabel;
        private System.Windows.Forms.TextBox      txtPublicKeyPreview;

        private System.Windows.Forms.GroupBox     grpEncInput;
        private System.Windows.Forms.Label        lblEncFile;
        private System.Windows.Forms.TextBox      txtEncInputFile;
        private System.Windows.Forms.Button       btnEncBrowseInput;
        private System.Windows.Forms.Label        lblEncOutput;
        private System.Windows.Forms.TextBox      txtEncOutputFile;
        private System.Windows.Forms.Button       btnEncBrowseOutput;
        private System.Windows.Forms.GroupBox     grpEncKey;
        private System.Windows.Forms.RadioButton  rdoEncOwnPublic;
        private System.Windows.Forms.RadioButton  rdoEncExternal;
        private System.Windows.Forms.TextBox      txtEncExternalKey;
        private System.Windows.Forms.Button       btnEncBrowseKey;
        private System.Windows.Forms.Label        lblEncKeyInfo;
        private System.Windows.Forms.Button       btnEncrypt;
        private System.Windows.Forms.ProgressBar  pbEncrypt;

        private System.Windows.Forms.GroupBox     grpDecInput;
        private System.Windows.Forms.Label        lblDecFile;
        private System.Windows.Forms.TextBox      txtDecInputFile;
        private System.Windows.Forms.Button       btnDecBrowseInput;
        private System.Windows.Forms.Label        lblDecOutput;
        private System.Windows.Forms.TextBox      txtDecOutputFile;
        private System.Windows.Forms.Button       btnDecBrowseOutput;
        private System.Windows.Forms.GroupBox     grpDecKey;
        private System.Windows.Forms.RadioButton  rdoDecOwnPrivate;
        private System.Windows.Forms.RadioButton  rdoDecExternal;
        private System.Windows.Forms.TextBox      txtDecExternalKey;
        private System.Windows.Forms.Button       btnDecBrowseKey;
        private System.Windows.Forms.Button       btnDecrypt;
        private System.Windows.Forms.ProgressBar  pbDecrypt;

        private System.Windows.Forms.TextBox      txtLog;
        private System.Windows.Forms.Button       btnClearLog;
    }
}

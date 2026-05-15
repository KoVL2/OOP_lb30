using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Windows.Forms;

namespace FtpClient
{
    public partial class Form1 : Form
    {
        private NetworkCredential credentials;
        private string currentDir = "/";
        private string ftpHost = "";
        private bool isConnected = false;
        private string settingsFile = "ftp_settings.txt";

        // Елементи керування
        private TextBox txtHost, txtUser, txtPass, txtCurrentDir, txtNewDir, txtRename;
        private Button btnConnect, btnDisconnect, btnUp, btnRefresh, btnSettings;
        private Button btnUploadFile, btnUploadFolder, btnDownload, btnDelete, btnRename, btnCreateDir;
        private Button btnSize, btnNList, btnMDTM, btnAppend, btnStou;
        private TreeView tvFiles;
        private ComboBox cmbViewType;
        private StatusStrip statusStrip;
        private ToolStripStatusLabel lblStatus;
        private SaveFileDialog saveFileDialog;
        private FolderBrowserDialog folderBrowserDialog;
        private OpenFileDialog openFileDialog;

        public Form1()
        {
            InitializeComponent();
            CreateControls();
            LoadSettings();
        }

        private void CreateControls()
        {
            this.Text = "FTP клієнт - Лабораторна робота №30";
            this.Size = new System.Drawing.Size(1024, 750);
            this.StartPosition = FormStartPosition.CenterScreen;
            this.BackColor = System.Drawing.Color.FromArgb(240, 240, 240);

            GroupBox gbConnection = new GroupBox()
            {
                Text = "🔌 Підключення до FTP сервера",
                Location = new System.Drawing.Point(12, 12),
                Size = new System.Drawing.Size(980, 100),
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
            };

            Label lblHost = new Label() { Text = "Сервер:", Location = new System.Drawing.Point(15, 28), Size = new System.Drawing.Size(50, 25) };
            txtHost = new TextBox() { Location = new System.Drawing.Point(70, 26), Size = new System.Drawing.Size(220, 23), Text = "ftp://localhost/" };

            Label lblUser = new Label() { Text = "Логін:", Location = new System.Drawing.Point(15, 58), Size = new System.Drawing.Size(50, 25) };
            txtUser = new TextBox() { Location = new System.Drawing.Point(70, 56), Size = new System.Drawing.Size(150, 23), Text = "anonymous" };

            Label lblPass = new Label() { Text = "Пароль:", Location = new System.Drawing.Point(240, 58), Size = new System.Drawing.Size(50, 25) };
            txtPass = new TextBox() { Location = new System.Drawing.Point(295, 56), Size = new System.Drawing.Size(150, 23), UseSystemPasswordChar = true };

            btnConnect = new Button() { Text = "🔌 Підключитися", Location = new System.Drawing.Point(470, 26), Size = new System.Drawing.Size(130, 30), BackColor = System.Drawing.Color.LightGreen };
            btnDisconnect = new Button() { Text = "🔌 Відключитися", Location = new System.Drawing.Point(610, 26), Size = new System.Drawing.Size(130, 30), BackColor = System.Drawing.Color.LightCoral, Enabled = false };
            btnSettings = new Button() { Text = "⚙ Налаштування", Location = new System.Drawing.Point(750, 26), Size = new System.Drawing.Size(120, 30), BackColor = System.Drawing.Color.LightYellow };

            btnConnect.Click += btnConnect_Click;
            btnDisconnect.Click += btnDisconnect_Click;
            btnSettings.Click += btnSettings_Click;

            gbConnection.Controls.AddRange(new Control[] { lblHost, txtHost, lblUser, txtUser, lblPass, txtPass, btnConnect, btnDisconnect, btnSettings });

            GroupBox gbNav = new GroupBox()
            {
                Text = "📂 Навігація",
                Location = new System.Drawing.Point(12, 120),
                Size = new System.Drawing.Size(980, 55),
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
            };

            Label lblDir = new Label() { Text = "Поточний каталог:", Location = new System.Drawing.Point(15, 22), Size = new System.Drawing.Size(100, 25) };
            txtCurrentDir = new TextBox() { Location = new System.Drawing.Point(120, 20), Size = new System.Drawing.Size(650, 23), Text = "/", ReadOnly = true, BackColor = System.Drawing.Color.White };
            btnUp = new Button() { Text = "⬆ Вгору", Location = new System.Drawing.Point(780, 18), Size = new System.Drawing.Size(90, 28), BackColor = System.Drawing.Color.LightBlue };
            btnRefresh = new Button() { Text = "🔄 Оновити", Location = new System.Drawing.Point(880, 18), Size = new System.Drawing.Size(80, 28), BackColor = System.Drawing.Color.LightBlue };

            btnUp.Click += btnUp_Click;
            btnRefresh.Click += btnRefresh_Click;

            gbNav.Controls.AddRange(new Control[] { lblDir, txtCurrentDir, btnUp, btnRefresh });

            GroupBox gbView = new GroupBox()
            {
                Text = "👁 Вигляд",
                Location = new System.Drawing.Point(12, 183),
                Size = new System.Drawing.Size(200, 55),
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
            };

            cmbViewType = new ComboBox()
            {
                Location = new System.Drawing.Point(15, 22),
                Size = new System.Drawing.Size(170, 23),
                DropDownStyle = ComboBoxStyle.DropDownList
            };
            cmbViewType.Items.AddRange(new object[] { "📋 Повний вигляд", "📄 Скорочений вигляд" });
            cmbViewType.SelectedIndex = 0;
            cmbViewType.SelectedIndexChanged += cmbViewType_SelectedIndexChanged;
            gbView.Controls.Add(cmbViewType);

            tvFiles = new TreeView()
            {
                Location = new System.Drawing.Point(12, 245),
                Size = new System.Drawing.Size(980, 280),
                Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right | AnchorStyles.Bottom,
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Regular)
            };
            tvFiles.BeforeExpand += tvFiles_BeforeExpand;
            tvFiles.NodeMouseDoubleClick += tvFiles_NodeMouseDoubleClick;
            tvFiles.MouseClick += tvFiles_MouseClick;
            GroupBox gbOps = new GroupBox()
            {
                Text = "🛠 Операції з файлами та каталогами",
                Location = new System.Drawing.Point(12, 535),
                Size = new System.Drawing.Size(980, 130),
                Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold)
            };

            // Рядок 1
            btnUploadFile = new Button() { Text = "📤 STOR (Завантажити файл)", Location = new System.Drawing.Point(15, 25), Size = new System.Drawing.Size(155, 32), BackColor = System.Drawing.Color.LightBlue };
            btnUploadFolder = new Button() { Text = "📁 Завантажити папку", Location = new System.Drawing.Point(180, 25), Size = new System.Drawing.Size(155, 32), BackColor = System.Drawing.Color.LightBlue };
            btnDownload = new Button() { Text = "📥 RETR (Завантажити)", Location = new System.Drawing.Point(345, 25), Size = new System.Drawing.Size(155, 32), BackColor = System.Drawing.Color.LightBlue };
            btnDelete = new Button() { Text = "🗑 DELE/RMD (Видалити)", Location = new System.Drawing.Point(510, 25), Size = new System.Drawing.Size(155, 32), BackColor = System.Drawing.Color.LightCoral };
            btnSize = new Button() { Text = "📊 SIZE (Розмір)", Location = new System.Drawing.Point(675, 25), Size = new System.Drawing.Size(135, 32), BackColor = System.Drawing.Color.LightYellow };
            btnNList = new Button() { Text = "📋 NLIST", Location = new System.Drawing.Point(820, 25), Size = new System.Drawing.Size(140, 32), BackColor = System.Drawing.Color.LightYellow };

            // Рядок 2
            btnMDTM = new Button() { Text = "📅 MDTM (Дата)", Location = new System.Drawing.Point(15, 65), Size = new System.Drawing.Size(155, 32), BackColor = System.Drawing.Color.LightYellow };
            btnAppend = new Button() { Text = "📝 APPE (Додати до файлу)", Location = new System.Drawing.Point(180, 65), Size = new System.Drawing.Size(155, 32), BackColor = System.Drawing.Color.LightYellow };
            btnStou = new Button() { Text = "🆕 STOU (Унікальне ім'я)", Location = new System.Drawing.Point(345, 65), Size = new System.Drawing.Size(155, 32), BackColor = System.Drawing.Color.LightYellow };
            btnCreateDir = new Button() { Text = "📁 MKD (Створити папку)", Location = new System.Drawing.Point(510, 65), Size = new System.Drawing.Size(155, 32), BackColor = System.Drawing.Color.LightGreen };
            btnRename = new Button() { Text = "✏ RENAME", Location = new System.Drawing.Point(675, 65), Size = new System.Drawing.Size(100, 32), BackColor = System.Drawing.Color.LightYellow };
            txtRename = new TextBox() { Location = new System.Drawing.Point(780, 68), Size = new System.Drawing.Size(100, 23), Text = "" };

            Label lblNewDir = new Label() { Text = "Нова папка:", Location = new System.Drawing.Point(15, 102), Size = new System.Drawing.Size(70, 25) };
            txtNewDir = new TextBox() { Location = new System.Drawing.Point(90, 100), Size = new System.Drawing.Size(150, 23), Text = "" };

            btnUploadFile.Click += btnUploadFile_Click;
            btnUploadFolder.Click += btnUploadFolder_Click;
            btnDownload.Click += btnDownload_Click;
            btnDelete.Click += btnDelete_Click;
            btnSize.Click += btnSize_Click;
            btnNList.Click += btnNList_Click;
            btnMDTM.Click += btnMDTM_Click;
            btnAppend.Click += btnAppend_Click;
            btnStou.Click += btnStou_Click;
            btnCreateDir.Click += btnCreateDir_Click;
            btnRename.Click += btnRename_Click;

            gbOps.Controls.AddRange(new Control[] {
                btnUploadFile, btnUploadFolder, btnDownload, btnDelete, btnSize, btnNList,
                btnMDTM, btnAppend, btnStou, btnCreateDir, btnRename, txtRename, lblNewDir, txtNewDir
            });

            statusStrip = new StatusStrip();
            lblStatus = new ToolStripStatusLabel("✅ Готово до роботи");
            lblStatus.Spring = true;
            statusStrip.Items.Add(lblStatus);

            saveFileDialog = new SaveFileDialog();
            folderBrowserDialog = new FolderBrowserDialog();
            openFileDialog = new OpenFileDialog() { Multiselect = true, Filter = "All files|*.*" };

            this.Controls.AddRange(new Control[] { gbConnection, gbNav, gbView, tvFiles, gbOps, statusStrip });
        }

        private class FileInfoNode
        {
            public string Name { get; set; }
            public bool IsDirectory { get; set; }
            public string FullPath { get; set; }
            public long Size { get; set; }
            public DateTime Modified { get; set; }
        }

        private void tvFiles_MouseClick(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Right)
            {
                var hit = tvFiles.HitTest(e.Location);
                if (hit.Node != null)
                {
                    tvFiles.SelectedNode = hit.Node;
                    ContextMenuStrip menu = new ContextMenuStrip();
                    menu.Items.Add("📄 Інформація", null, (s, ev) => ShowFileInfo());
                    menu.Items.Add("📥 Завантажити", null, (s, ev) => btnDownload_Click(null, null));
                    menu.Items.Add("🗑 Видалити", null, (s, ev) => btnDelete_Click(null, null));
                    menu.Items.Add("✏ Перейменувати", null, (s, ev) => {
                        string newName = Microsoft.VisualBasic.Interaction.InputBox("Нова назва:", "Перейменування", hit.Node.Text);
                        if (!string.IsNullOrEmpty(newName)) { txtRename.Text = newName; btnRename_Click(null, null); }
                    });
                    menu.Show(tvFiles, e.Location);
                }
            }
        }

        private void ShowFileInfo()
        {
            if (tvFiles.SelectedNode?.Tag is FileInfoNode info)
            {
                string type = info.IsDirectory ? "📁 Папка" : "📄 Файл";
                string size = info.IsDirectory ? "—" : FormatSize(info.Size);
                MessageBox.Show($"{type}\nНазва: {info.Name}\nШлях: {info.FullPath}\nРозмір: {size}\nДата: {info.Modified:dd.MM.yyyy HH:mm:ss}",
                    "Інформація", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private string FormatSize(long bytes)
        {
            if (bytes >= 1073741824) return $"{bytes / 1073741824.0:F2} ГБ";
            if (bytes >= 1048576) return $"{bytes / 1048576.0:F2} МБ";
            if (bytes >= 1024) return $"{bytes / 1024.0:F2} КБ";
            return $"{bytes} Б";
        }

        private void LoadSettings()
        {
            if (File.Exists(settingsFile))
            {
                var lines = File.ReadAllLines(settingsFile);
                foreach (var line in lines)
                {
                    if (line.StartsWith("Host=")) txtHost.Text = line.Substring(5);
                    else if (line.StartsWith("User=")) txtUser.Text = line.Substring(5);
                }
            }
        }

        private void SaveSettings()
        {
            File.WriteAllText(settingsFile, $"Host={txtHost.Text}\nUser={txtUser.Text}");
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            Form frm = new Form();
            frm.Text = "⚙ Налаштування FTP клієнта";
            frm.Size = new System.Drawing.Size(450, 220);
            frm.StartPosition = FormStartPosition.CenterParent;
            frm.FormBorderStyle = FormBorderStyle.FixedDialog;
            frm.BackColor = System.Drawing.Color.White;

            TableLayoutPanel layout = new TableLayoutPanel() { Dock = DockStyle.Fill, ColumnCount = 2, Padding = new Padding(15) };
            layout.Controls.Add(new Label() { Text = "Сервер:", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold) }, 0, 0);
            TextBox txtSetHost = new TextBox() { Text = txtHost.Text, Width = 250 };
            layout.Controls.Add(txtSetHost, 1, 0);
            layout.Controls.Add(new Label() { Text = "Логін:", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold) }, 0, 1);
            TextBox txtSetUser = new TextBox() { Text = txtUser.Text, Width = 250 };
            layout.Controls.Add(txtSetUser, 1, 1);
            layout.Controls.Add(new Label() { Text = "Пароль:", TextAlign = System.Drawing.ContentAlignment.MiddleRight, Font = new System.Drawing.Font("Segoe UI", 9, System.Drawing.FontStyle.Bold) }, 0, 2);
            TextBox txtSetPass = new TextBox() { Text = txtPass.Text, Width = 250, UseSystemPasswordChar = true };
            layout.Controls.Add(txtSetPass, 1, 2);

            Button btnOk = new Button() { Text = "✅ Зберегти", DialogResult = DialogResult.OK, Width = 100, BackColor = System.Drawing.Color.LightGreen };
            Button btnCancel = new Button() { Text = "❌ Скасувати", DialogResult = DialogResult.Cancel, Width = 100, BackColor = System.Drawing.Color.LightCoral };
            Panel panel = new Panel() { Height = 45 };
            panel.Controls.Add(btnOk);
            panel.Controls.Add(btnCancel);
            btnOk.Location = new System.Drawing.Point(20, 5);
            btnCancel.Location = new System.Drawing.Point(130, 5);
            layout.Controls.Add(panel, 1, 3);
            layout.SetColumnSpan(panel, 2);
            frm.Controls.Add(layout);

            if (frm.ShowDialog() == DialogResult.OK)
            {
                txtHost.Text = txtSetHost.Text;
                txtUser.Text = txtSetUser.Text;
                txtPass.Text = txtSetPass.Text;
                SaveSettings();
                lblStatus.Text = "✅ Налаштування збережено";
            }
        }

        private void btnConnect_Click(object sender, EventArgs e)
        {
            try
            {
                ftpHost = txtHost.Text.Trim();
                if (!ftpHost.EndsWith("/")) ftpHost += "/";
                credentials = new NetworkCredential(txtUser.Text, txtPass.Text);
                currentDir = "/";
                txtCurrentDir.Text = currentDir;
                LoadDirectory();
                isConnected = true;
                btnConnect.Enabled = false;
                btnDisconnect.Enabled = true;
                lblStatus.Text = $"✅ Підключено до {ftpHost}";
            }
            catch (Exception ex) { MessageBox.Show("❌ Помилка: " + ex.Message, "Помилка", MessageBoxButtons.OK, MessageBoxIcon.Error); }
        }

        private void btnDisconnect_Click(object sender, EventArgs e)
        {
            tvFiles.Nodes.Clear();
            currentDir = "/";
            txtCurrentDir.Text = currentDir;
            isConnected = false;
            btnConnect.Enabled = true;
            btnDisconnect.Enabled = false;
            lblStatus.Text = "🔌 Відключено від сервера";
        }

        private void LoadDirectory()
        {
            tvFiles.Nodes.Clear();
            string url = ftpHost + currentDir;
            FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
            request.Credentials = credentials;
            request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
            request.Timeout = 10000;

            using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
            using (StreamReader reader = new StreamReader(response.GetResponseStream()))
            {
                while (!reader.EndOfStream)
                {
                    string line = reader.ReadLine();
                    if (!string.IsNullOrEmpty(line)) AddNode(line);
                }
            }
            txtCurrentDir.Text = currentDir;
            lblStatus.Text = $"📂 Завантажено: {currentDir}";
        }

        private void AddNode(string line)
        {
            bool isDir = line.Contains("<DIR>") || line.StartsWith("d");
            string name = ExtractName(line);
            if (string.IsNullOrEmpty(name) || name == "." || name == "..") return;

            TreeNode node = new TreeNode(name);
            var info = new FileInfoNode { Name = name, IsDirectory = isDir, FullPath = currentDir + name };

            if (!isDir)
            {
                string sizeStr = ExtractSize(line);
                if (long.TryParse(sizeStr, out long size)) info.Size = size;
            }
            node.Tag = info;
            if (isDir) node.Nodes.Add("...");
            tvFiles.Nodes.Add(node);
        }

        private string ExtractName(string line)
        {
            var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            return parts.Length > 0 ? parts[parts.Length - 1] : "";
        }

        private string ExtractSize(string line)
        {
            var parts = line.Split(new[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length >= 5)
            {
                for (int i = 0; i < parts.Length - 1; i++)
                {
                    if (long.TryParse(parts[i], out _)) return parts[i];
                }
            }
            return "0";
        }

        private void tvFiles_BeforeExpand(object sender, TreeViewCancelEventArgs e)
        {
            if (e.Node.Nodes.Count == 1 && e.Node.Nodes[0].Text == "...")
            {
                e.Node.Nodes.Clear();
                string dirPath = currentDir + e.Node.Text + "/";
                string url = ftpHost + dirPath;
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                request.Credentials = credentials;
                request.Method = WebRequestMethods.Ftp.ListDirectoryDetails;
                try
                {
                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        while (!reader.EndOfStream)
                        {
                            string line = reader.ReadLine();
                            if (string.IsNullOrEmpty(line)) continue;
                            bool isDir = line.Contains("<DIR>") || line.StartsWith("d");
                            string name = ExtractName(line);
                            if (string.IsNullOrEmpty(name) || name == "." || name == "..") continue;
                            TreeNode node = new TreeNode(name);
                            node.Tag = new FileInfoNode { Name = name, IsDirectory = isDir, FullPath = dirPath + name };
                            if (isDir) node.Nodes.Add("...");
                            e.Node.Nodes.Add(node);
                        }
                    }
                }
                catch { }
            }
        }

        private void tvFiles_NodeMouseDoubleClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            var tag = e.Node.Tag as FileInfoNode;
            if (tag != null && tag.IsDirectory)
            {
                currentDir += e.Node.Text + "/";
                LoadDirectory();
            }
        }

        private void btnUp_Click(object sender, EventArgs e)
        {
            if (currentDir != "/")
            {
                currentDir = currentDir.TrimEnd('/');
                int last = currentDir.LastIndexOf('/');
                currentDir = last > 0 ? currentDir.Substring(0, last + 1) : "/";
                LoadDirectory();
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e) { if (isConnected) LoadDirectory(); }
        private void cmbViewType_SelectedIndexChanged(object sender, EventArgs e) { if (isConnected) LoadDirectory(); }

        private void UploadFile(string path)
        {
            try
            {
                string name = Path.GetFileName(path);
                string url = ftpHost + currentDir + name;
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                request.Credentials = credentials;
                request.Method = WebRequestMethods.Ftp.UploadFile;
                byte[] data = File.ReadAllBytes(path);
                using (Stream s = request.GetRequestStream()) s.Write(data, 0, data.Length);
                lblStatus.Text = $"⬆ Завантажено: {name}";
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }

        private void btnUploadFile_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("Підключіться до сервера!"); return; }
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                foreach (string file in openFileDialog.FileNames) UploadFile(file);
                LoadDirectory();
            }
        }

        private void btnUploadFolder_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("Підключіться до сервера!"); return; }
            if (folderBrowserDialog.ShowDialog() == DialogResult.OK)
            {
                string folder = folderBrowserDialog.SelectedPath;
                string folderName = new DirectoryInfo(folder).Name;
                CreateDirectory(folderName);
                UploadFolderRecursive(folderName, folder);
                LoadDirectory();
                MessageBox.Show("✅ Папку успішно завантажено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void CreateDirectory(string name)
        {
            try
            {
                string url = ftpHost + currentDir + name;
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                request.Credentials = credentials;
                request.Method = WebRequestMethods.Ftp.MakeDirectory;
                request.GetResponse().Close();
            }
            catch { }
        }

        private void UploadFolderRecursive(string remotePath, string localPath)
        {
            foreach (string file in Directory.GetFiles(localPath))
            {
                try
                {
                    string name = Path.GetFileName(file);
                    string url = ftpHost + currentDir + remotePath + "/" + name;
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                    request.Credentials = credentials;
                    request.Method = WebRequestMethods.Ftp.UploadFile;
                    byte[] data = File.ReadAllBytes(file);
                    using (Stream s = request.GetRequestStream()) s.Write(data, 0, data.Length);
                }
                catch { }
            }
            foreach (string dir in Directory.GetDirectories(localPath))
            {
                string name = new DirectoryInfo(dir).Name;
                CreateDirectory(remotePath + "/" + name);
                UploadFolderRecursive(remotePath + "/" + name, dir);
            }
        }

        private void btnDownload_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("Підключіться до сервера!"); return; }
            if (tvFiles.SelectedNode?.Tag is FileInfoNode info && !info.IsDirectory)
            {
                saveFileDialog.FileName = info.Name;
                if (saveFileDialog.ShowDialog() == DialogResult.OK)
                {
                    try
                    {
                        string url = ftpHost + currentDir + info.Name;
                        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                        request.Credentials = credentials;
                        request.Method = WebRequestMethods.Ftp.DownloadFile;
                        using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                        using (Stream s = response.GetResponseStream())
                        using (FileStream fs = new FileStream(saveFileDialog.FileName, FileMode.Create))
                            s.CopyTo(fs);
                        lblStatus.Text = $"⬇ Завантажено: {info.Name}";
                        MessageBox.Show($"✅ Файл '{info.Name}' збережено!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
                }
            }
            else MessageBox.Show("Виберіть файл для завантаження!");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("Підключіться до сервера!"); return; }
            if (tvFiles.SelectedNode?.Tag is FileInfoNode info)
            {
                if (MessageBox.Show($"🗑 Видалити '{info.Name}'?", "Підтвердження", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    try
                    {
                        string url = ftpHost + currentDir + info.Name;
                        FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                        request.Credentials = credentials;
                        request.Method = info.IsDirectory ? WebRequestMethods.Ftp.RemoveDirectory : WebRequestMethods.Ftp.DeleteFile;
                        request.GetResponse().Close();
                        LoadDirectory();
                        lblStatus.Text = $"🗑 Видалено: {info.Name}";
                    }
                    catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
                }
            }
        }

        private void btnSize_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("Підключіться до сервера!"); return; }
            if (tvFiles.SelectedNode?.Tag is FileInfoNode info && !info.IsDirectory)
            {
                try
                {
                    string url = ftpHost + currentDir + info.Name;
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                    request.Credentials = credentials;
                    request.Method = WebRequestMethods.Ftp.GetFileSize;
                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                        MessageBox.Show($"📊 Розмір файлу '{info.Name}': {FormatSize(response.ContentLength)}", "SIZE", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
            }
        }

        private void btnNList_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("Підключіться до сервера!"); return; }
            try
            {
                string url = ftpHost + currentDir;
                FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                request.Credentials = credentials;
                request.Method = WebRequestMethods.Ftp.ListDirectory;
                using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    MessageBox.Show(reader.ReadToEnd(), "📋 NLIST - Список файлів", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
        }

        private void btnMDTM_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("Підключіться до сервера!"); return; }
            if (tvFiles.SelectedNode?.Tag is FileInfoNode info && !info.IsDirectory)
            {
                try
                {
                    string url = ftpHost + currentDir + info.Name;
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                    request.Credentials = credentials;
                    request.Method = WebRequestMethods.Ftp.GetDateTimestamp;
                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                        MessageBox.Show($"📅 Дата модифікації '{info.Name}': {response.LastModified}", "MDTM", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
            }
        }

        private void btnAppend_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("Підключіться до сервера!"); return; }
            if (tvFiles.SelectedNode?.Tag is FileInfoNode info && !info.IsDirectory && openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string url = ftpHost + currentDir + info.Name;
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                    request.Credentials = credentials;
                    request.Method = WebRequestMethods.Ftp.AppendFile;
                    byte[] data = File.ReadAllBytes(openFileDialog.FileName);
                    using (Stream s = request.GetRequestStream()) s.Write(data, 0, data.Length);
                    lblStatus.Text = $"📝 Додано до файлу: {info.Name}";
                    MessageBox.Show("✅ Дані додано до файлу!", "Успіх", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
            }
        }

        private void btnStou_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("Підключіться до сервера!"); return; }
            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string url = ftpHost + currentDir;
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                    request.Credentials = credentials;
                    request.Method = WebRequestMethods.Ftp.UploadFileWithUniqueName;
                    byte[] data = File.ReadAllBytes(openFileDialog.FileName);
                    using (Stream s = request.GetRequestStream()) s.Write(data, 0, data.Length);
                    using (FtpWebResponse response = (FtpWebResponse)request.GetResponse())
                        MessageBox.Show($"🆕 Файл збережено з унікальним іменем:\n{response.ResponseUri}", "STOU", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    LoadDirectory();
                }
                catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
            }
        }

        private void btnCreateDir_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("Підключіться до сервера!"); return; }
            if (!string.IsNullOrEmpty(txtNewDir.Text))
            {
                CreateDirectory(txtNewDir.Text);
                LoadDirectory();
                txtNewDir.Clear();
                lblStatus.Text = $"📁 Створено папку: {txtNewDir.Text}";
            }
            else MessageBox.Show("Введіть назву нової папки!");
        }

        private void btnRename_Click(object sender, EventArgs e)
        {
            if (!isConnected) { MessageBox.Show("Підключіться до сервера!"); return; }
            if (tvFiles.SelectedNode?.Tag is FileInfoNode info && !string.IsNullOrEmpty(txtRename.Text))
            {
                try
                {
                    string url = ftpHost + currentDir + info.Name;
                    FtpWebRequest request = (FtpWebRequest)WebRequest.Create(url);
                    request.Credentials = credentials;
                    request.Method = WebRequestMethods.Ftp.Rename;
                    request.RenameTo = txtRename.Text;
                    request.GetResponse().Close();
                    LoadDirectory();
                    txtRename.Clear();
                    lblStatus.Text = $"✏ Перейменовано: {info.Name} → {txtRename.Text}";
                }
                catch (Exception ex) { MessageBox.Show("Помилка: " + ex.Message); }
            }
            else MessageBox.Show("Виберіть файл/папку та введіть нову назву!");
        }
    }
}
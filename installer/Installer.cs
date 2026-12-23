using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

[assembly: AssemblyTitle("破晓启动器 一键安装（内测 0.08.1）")]
[assembly: AssemblyDescription("破晓启动器一键安装（内测 0.08.1），安装完成后打开接入游戏包本体流程")]
[assembly: AssemblyProduct("破晓启动器")]
[assembly: AssemblyCompany("破晓")]
[assembly: AssemblyVersion("0.0.8.1")]
[assembly: AssemblyFileVersion("0.0.8.1")]

namespace DawnInstaller
{
    public sealed class InstallOptions
    {
        public string InstallDir = DefaultInstallDir();
        public bool Silent = false;
        public bool CreateDesktopShortcut = true;
        public bool CreateStartMenuShortcut = true;
        public bool NoWizard = false;

        public static string DefaultInstallDir()
        {
            if (Directory.Exists(@"D:\")) return @"D:\DawnLauncher";
            string local = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
            return Path.Combine(local, @"Programs\DawnLauncher");
        }

        public static InstallOptions Parse(string[] args)
        {
            var o = new InstallOptions();
            if (args == null) return o;
            for (int i = 0; i < args.Length; i++)
            {
                string a = args[i] ?? "";
                if (a.Equals("--silent", StringComparison.OrdinalIgnoreCase)) { o.Silent = true; continue; }
                if (a.Equals("--no-wizard", StringComparison.OrdinalIgnoreCase)) { o.NoWizard = true; continue; }
                if (a.Equals("--no-shortcuts", StringComparison.OrdinalIgnoreCase)) { o.CreateDesktopShortcut = false; o.CreateStartMenuShortcut = false; continue; }
                if (a.Equals("--no-desktop", StringComparison.OrdinalIgnoreCase)) { o.CreateDesktopShortcut = false; continue; }
                if (a.Equals("--no-startmenu", StringComparison.OrdinalIgnoreCase)) { o.CreateStartMenuShortcut = false; continue; }
                if (a.StartsWith("--install-dir=", StringComparison.OrdinalIgnoreCase)) { o.InstallDir = a.Substring("--install-dir=".Length).Trim('"'); continue; }
                if (a.Equals("--install-dir", StringComparison.OrdinalIgnoreCase) && i + 1 < args.Length) { o.InstallDir = args[++i]; continue; }
            }
            if (string.IsNullOrWhiteSpace(o.InstallDir)) o.InstallDir = DefaultInstallDir();
            return o;
        }
    }

    public sealed class InstallResult
    {
        public string InstallDir = "";
        public List<string> Warnings = new List<string>();
        public bool WizardLaunched = false;
        public string WizardError = "";
    }

    public static class InstallEngine
    {
        private const string PayloadResourceName = "payload.zip";

        public static string ValidateInstallDir(string dir)
        {
            if (string.IsNullOrWhiteSpace(dir)) throw new InvalidOperationException("安装路径不能为空。");
            string full = Path.GetFullPath(dir.Trim().Trim('"'));
            string root = Path.GetPathRoot(full);
            if (string.Equals(full.TrimEnd('\\'), (root ?? "").TrimEnd('\\'), StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException("不要直接安装到磁盘根目录；请使用一个子目录，例如 D:\\DawnLauncher。");
            }
            if (File.Exists(full)) throw new InvalidOperationException("安装路径是一个文件，不是文件夹：" + full);
            return full;
        }

        public static void PrepareDirectory(string full)
        {
            Directory.CreateDirectory(full);
        }

        public static void ExtractPayload(string full)
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream resource = asm.GetManifestResourceStream(PayloadResourceName))
            {
                if (resource == null) throw new InvalidOperationException("安装包缺少内嵌资源 payload.zip，无法安装。");
                string root = Path.GetFullPath(full);
                string rootPrefix = root.TrimEnd(Path.DirectorySeparatorChar, Path.AltDirectorySeparatorChar) + Path.DirectorySeparatorChar;
                using (var archive = new ZipArchive(resource, ZipArchiveMode.Read))
                {
                    foreach (ZipArchiveEntry entry in archive.Entries)
                    {
                        string rel = entry.FullName.Replace('/', Path.DirectorySeparatorChar).Replace('\\', Path.DirectorySeparatorChar);
                        if (string.IsNullOrEmpty(rel)) continue;
                        if (entry.Name.Length == 0 || rel.EndsWith(Path.DirectorySeparatorChar.ToString()))
                        {
                            string dirPath = Path.GetFullPath(Path.Combine(root, rel));
                            if (!dirPath.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase)) throw new InvalidOperationException("安装包路径异常：" + entry.FullName);
                            Directory.CreateDirectory(dirPath);
                            continue;
                        }
                        string dest = Path.GetFullPath(Path.Combine(root, rel));
                        if (!dest.StartsWith(rootPrefix, StringComparison.OrdinalIgnoreCase))
                        {
                            throw new InvalidOperationException("安装包路径异常：" + entry.FullName);
                        }
                        string parent = Path.GetDirectoryName(dest);
                        if (!string.IsNullOrEmpty(parent)) Directory.CreateDirectory(parent);
                        using (Stream es = entry.Open())
                        using (var fs = new FileStream(dest, FileMode.Create, FileAccess.Write, FileShare.None))
                        {
                            es.CopyTo(fs);
                        }
                        try { File.SetLastWriteTime(dest, entry.LastWriteTime.LocalDateTime); } catch { }
                    }
                }
            }
            string[] required = { "core.bin", "破晓启动器.exe", "modes.json" };
            foreach (string rel in required)
            {
                if (!File.Exists(Path.Combine(full, rel))) throw new InvalidOperationException("安装后缺少关键文件：" + rel);
            }
        }

        public static List<string> CreateShortcuts(string full, bool desktop, bool startMenu)
        {
            var warnings = new List<string>();
            if (!desktop && !startMenu) return warnings;
            string launcher = Path.Combine(full, "破晓启动器.exe");
            string iconLocation = File.Exists(launcher) ? (launcher + ",0") : "";
            string arguments = "";
            var links = new List<string>();
            if (desktop)
            {
                string dp = Environment.GetFolderPath(Environment.SpecialFolder.DesktopDirectory);
                if (!string.IsNullOrEmpty(dp)) links.Add(Path.Combine(dp, "破晓启动器.lnk"));
            }
            if (startMenu)
            {
                string sp = Environment.GetFolderPath(Environment.SpecialFolder.Programs);
                if (!string.IsNullOrEmpty(sp))
                {
                    string folder = Path.Combine(sp, "破晓");
                    try { Directory.CreateDirectory(folder); links.Add(Path.Combine(folder, "破晓启动器.lnk")); }
                    catch (Exception ex) { warnings.Add("创建开始菜单目录失败：" + ex.Message); }
                }
            }
            foreach (string lnk in links)
            {
                try { CreateShortcut(lnk, launcher, arguments, full, iconLocation, "破晓启动器"); }
                catch (Exception ex) { warnings.Add("创建快捷方式失败（" + lnk + "）：" + ex.Message); }
            }
            return warnings;
        }

        private static void CreateShortcut(string lnkPath, string targetPath, string arguments, string workingDir, string iconLocation, string description)
        {
            string parent = Path.GetDirectoryName(lnkPath);
            if (!string.IsNullOrEmpty(parent)) Directory.CreateDirectory(parent);
            Type shellType = Type.GetTypeFromProgID("WScript.Shell");
            if (shellType == null) throw new InvalidOperationException("系统中没有 WScript.Shell，无法创建快捷方式。");
            object shell = Activator.CreateInstance(shellType);
            object shortcut = null;
            try
            {
                shortcut = shellType.InvokeMember("CreateShortcut", BindingFlags.InvokeMethod, null, shell, new object[] { lnkPath });
                Type scType = shortcut.GetType();
                scType.InvokeMember("TargetPath", BindingFlags.SetProperty, null, shortcut, new object[] { targetPath });
                scType.InvokeMember("Arguments", BindingFlags.SetProperty, null, shortcut, new object[] { arguments });
                scType.InvokeMember("WorkingDirectory", BindingFlags.SetProperty, null, shortcut, new object[] { workingDir });
                scType.InvokeMember("Description", BindingFlags.SetProperty, null, shortcut, new object[] { description });
                if (!string.IsNullOrEmpty(iconLocation))
                {
                    scType.InvokeMember("IconLocation", BindingFlags.SetProperty, null, shortcut, new object[] { iconLocation });
                }
                scType.InvokeMember("Save", BindingFlags.InvokeMethod, null, shortcut, null);
            }
            finally
            {
                if (shortcut != null) { try { Marshal.FinalReleaseComObject(shortcut); } catch { } }
                try { Marshal.FinalReleaseComObject(shell); } catch { }
            }
        }

        public static bool LaunchGamePack(string full, out string error)
        {
            error = "";
            string loader = Path.Combine(full, "破晓启动器.exe");
            if (!File.Exists(loader)) { error = "找不到启动器：" + loader; return false; }
            try
            {
                var psi = new ProcessStartInfo();
                psi.FileName = loader;
                psi.Arguments = "--run Dawn_GamePack.ps1";
                psi.WorkingDirectory = full;
                psi.UseShellExecute = false;
                psi.CreateNoWindow = true;
                psi.WindowStyle = ProcessWindowStyle.Hidden;
                Process.Start(psi);
                return true;
            }
            catch (Exception ex)
            {
                error = ex.Message;
                return false;
            }
        }

        public static void WriteLog(string full, string text)
        {
            try
            {
                string log = Path.Combine(full, "installer_install.log");
                string line = "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + text + "\r\n";
                File.AppendAllText(log, line, new System.Text.UTF8Encoding(false));
            }
            catch { }
        }

        public static string LoadDisclaimer()
        {
            Assembly asm = Assembly.GetExecutingAssembly();
            using (Stream s = asm.GetManifestResourceStream("disclaimer.txt"))
            {
                if (s == null) return "（安装器内未找到非官方声明与免责条款文本；请查看安装包内的 非官方声明与免责条款.txt。）";
                using (var reader = new StreamReader(s, Encoding.UTF8, true))
                {
                    return reader.ReadToEnd();
                }
            }
        }

        public static InstallResult InstallAll(InstallOptions options)
        {
            var result = new InstallResult();
            string full = ValidateInstallDir(options.InstallDir);
            result.InstallDir = full;
            PrepareDirectory(full);
            ExtractPayload(full);
            if (options.CreateDesktopShortcut || options.CreateStartMenuShortcut)
            {
                result.Warnings.AddRange(CreateShortcuts(full, options.CreateDesktopShortcut, options.CreateStartMenuShortcut));
            }
            if (!options.NoWizard)
            {
                result.WizardLaunched = LaunchGamePack(full, out result.WizardError);
            }
            WriteLog(full, "silent install OK; disclaimer_accepted=true; dir=" + full + "; wizard=" + result.WizardLaunched + (result.WizardError != "" ? "; wizard_error=" + result.WizardError : "") + "; warnings=" + result.Warnings.Count);
            return result;
        }

        public static void TryWriteErrorLog(string message)
        {
            try
            {
                string log = Path.Combine(Path.GetTempPath(), "dawn_installer_error.log");
                File.AppendAllText(log, "[" + DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss") + "] " + message + "\r\n", new System.Text.UTF8Encoding(false));
            }
            catch { }
        }
    }

    public sealed class InstallForm : Form
    {
        private readonly InstallOptions _options;
        private readonly TextBox _txtDir;
        private readonly TextBox _txtDisclaimer;
        private readonly CheckBox _chkDesktop;
        private readonly CheckBox _chkAgree;
        private readonly Button _btnInstall;
        private readonly Button _btnClose;
        private readonly Label _lblStatus;
        private readonly ProgressBar _pb;
        private bool _busy;

        public InstallForm(InstallOptions options)
        {
            _options = options;
            Text = "破晓启动器 · 一键安装（内测 0.08.1）";
            ClientSize = new Size(840, 676);
            StartPosition = FormStartPosition.CenterScreen;
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Font = new Font("Microsoft YaHei UI", 9.5f);
            BackColor = Color.FromArgb(250, 250, 250);
            AutoScaleMode = AutoScaleMode.Dpi;
            AutoScaleDimensions = new SizeF(96F, 96F);
            try { Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath); } catch { }

            var titleFont = new Font("Microsoft YaHei UI", 18F, FontStyle.Bold);
            var hintFont = new Font("Microsoft YaHei UI", 8.8F);

            var lblTitle = new Label
            {
                Text = "破晓启动器 · 一键安装（内测 0.08.1）",
                Font = titleFont,
                ForeColor = Color.FromArgb(28, 32, 38),
                BackColor = Color.Transparent,
                Location = new Point(24, 16),
                Size = new Size(792, 38)
            };
            Controls.Add(lblTitle);

            var lblSub = new Label
            {
                Text = "安装启动器，完成后自动打开“接入游戏包本体”流程。本安装包不包含 24GB 游戏本体；需要本机已有游戏包。使用前请阅读并同意下方声明。",
                Font = hintFont,
                ForeColor = Color.FromArgb(95, 102, 112),
                BackColor = Color.Transparent,
                Location = new Point(24, 56),
                Size = new Size(792, 40)
            };
            Controls.Add(lblSub);

            var grp = new GroupBox
            {
                Text = "安装位置",
                Font = Font,
                Location = new Point(24, 100),
                Size = new Size(792, 116)
            };
            Controls.Add(grp);

            var lblDir = new Label
            {
                Text = "安装到：",
                Location = new Point(16, 28),
                Size = new Size(70, 22),
                BackColor = Color.Transparent
            };
            grp.Controls.Add(lblDir);

            _txtDir = new TextBox
            {
                Font = Font,
                Location = new Point(90, 24),
                Size = new Size(570, 26),
                Text = options.InstallDir
            };
            grp.Controls.Add(_txtDir);

            var btnBrowse = new Button
            {
                Text = "浏览…",
                Font = Font,
                Location = new Point(672, 22),
                Size = new Size(90, 30),
                UseVisualStyleBackColor = true
            };
            btnBrowse.Click += (s, e) =>
            {
                using (var dlg = new FolderBrowserDialog())
                {
                    dlg.Description = "选择 破晓启动器的安装目录";
                    dlg.ShowNewFolderButton = true;
                    try { if (Directory.Exists(_txtDir.Text)) dlg.SelectedPath = _txtDir.Text; } catch { }
                    if (dlg.ShowDialog(this) == DialogResult.OK) _txtDir.Text = dlg.SelectedPath;
                }
            };
            grp.Controls.Add(btnBrowse);

            var lblHint = new Label
            {
                Text = "只安装启动器本体，不会改动你的 CODOL 游戏文件。安装后会自动打开“接入游戏包本体”：可选择已有 Game 文件夹，或选择 .7z.001 游戏包自动解压。",
                Font = hintFont,
                ForeColor = Color.FromArgb(95, 102, 112),
                BackColor = Color.Transparent,
                Location = new Point(16, 62),
                Size = new Size(758, 42)
            };
            grp.Controls.Add(lblHint);

            _chkDesktop = new CheckBox
            {
                Text = "创建桌面快捷方式（开始菜单快捷方式始终创建）",
                Font = Font,
                Location = new Point(36, 224),
                Size = new Size(500, 24),
                Checked = true,
                BackColor = Color.Transparent
            };
            Controls.Add(_chkDesktop);

            var grpDisc = new GroupBox
            {
                Text = "破晓启动器非官方声明与免责条款",
                Font = Font,
                Location = new Point(24, 254),
                Size = new Size(792, 284)
            };
            Controls.Add(grpDisc);

            _txtDisclaimer = new TextBox
            {
                Multiline = true,
                ReadOnly = true,
                ScrollBars = ScrollBars.Vertical,
                WordWrap = true,
                Font = new Font("Microsoft YaHei UI", 8.8F),
                Location = new Point(16, 24),
                Size = new Size(760, 212),
                Text = InstallEngine.LoadDisclaimer(),
                BackColor = Color.White,
                TabStop = false
            };
            grpDisc.Controls.Add(_txtDisclaimer);

            _chkAgree = new CheckBox
            {
                Text = "我已阅读并同意《破晓启动器非官方声明与免责条款》（勾选后才能安装）",
                Font = Font,
                Location = new Point(16, 246),
                Size = new Size(760, 26),
                Checked = false,
                BackColor = Color.Transparent
            };
            grpDisc.Controls.Add(_chkAgree);

            _lblStatus = new Label
            {
                Text = "请先阅读并勾选同意上述声明，再点击“一键安装”。",
                Font = Font,
                ForeColor = Color.FromArgb(95, 102, 112),
                BackColor = Color.Transparent,
                Location = new Point(24, 546),
                Size = new Size(792, 34)
            };
            Controls.Add(_lblStatus);

            _pb = new ProgressBar
            {
                Location = new Point(24, 586),
                Size = new Size(792, 14),
                Style = ProgressBarStyle.Marquee,
                MarqueeAnimationSpeed = 30,
                Visible = false
            };
            Controls.Add(_pb);

            _btnInstall = new Button
            {
                Text = "一键安装",
                Font = new Font("Microsoft YaHei UI", 10F, FontStyle.Bold),
                Location = new Point(24, 608),
                Size = new Size(200, 42),
                UseVisualStyleBackColor = true,
                Enabled = false
            };
            _btnInstall.Click += BtnInstall_Click;
            Controls.Add(_btnInstall);

            _btnClose = new Button
            {
                Text = "退出",
                Font = Font,
                Location = new Point(676, 608),
                Size = new Size(130, 42),
                UseVisualStyleBackColor = true
            };
            _btnClose.Click += (s, e) => { if (!_busy) Close(); };
            Controls.Add(_btnClose);

            _chkAgree.CheckedChanged += (s, e) =>
            {
                if (!_busy)
                {
                    _btnInstall.Enabled = _chkAgree.Checked;
                    _lblStatus.Text = _chkAgree.Checked
                        ? "已同意声明。选择安装目录后点击“一键安装”。"
                        : "请先阅读并勾选同意上述声明，再点击“一键安装”。";
                    _lblStatus.ForeColor = Color.FromArgb(95, 102, 112);
                }
            };
            AcceptButton = _btnInstall;
            CancelButton = _btnClose;
            FormClosing += (s, e) =>
            {
                if (_busy)
                {
                    e.Cancel = true;
                    MessageBox.Show(this, "正在安装，请等待完成后再关闭。", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            };
        }

        private void SetBusy(bool busy)
        {
            _busy = busy;
            _txtDir.Enabled = !busy;
            _chkDesktop.Enabled = !busy;
            _chkAgree.Enabled = !busy;
            _txtDisclaimer.Enabled = !busy;
            _btnInstall.Enabled = !busy && _chkAgree.Checked;
            _btnClose.Enabled = !busy;
            _pb.Visible = busy;
            foreach (Control c in Controls)
            {
                if (c is GroupBox)
                {
                    foreach (Control gc in c.Controls)
                    {
                        if (gc is TextBox || gc is Button || gc is CheckBox) gc.Enabled = !busy;
                    }
                }
            }
        }

        private async void BtnInstall_Click(object sender, EventArgs e)
        {
            if (_busy) return;
            if (!_chkAgree.Checked)
            {
                MessageBox.Show(this, "请先阅读并勾选同意《破晓启动器非官方声明与免责条款》，再开始安装。", Text, MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            string full;
            try { full = InstallEngine.ValidateInstallDir(_txtDir.Text); }
            catch (Exception ex)
            {
                MessageBox.Show(this, ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            try
            {
                if (Directory.Exists(full) && Directory.EnumerateFileSystemEntries(full).Any())
                {
                    var r = MessageBox.Show(this,
                        "安装目录已有文件：\r\n" + full + "\r\n\r\n继续会覆盖同名启动器文件（不会删除你的 Game 或其他文件）。继续吗？",
                        Text, MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (r != DialogResult.Yes) return;
                }
                string driveRoot = Path.GetPathRoot(full);
                try
                {
                    var di = new DriveInfo(driveRoot);
                    if (di.IsReady && di.AvailableFreeSpace < 300L * 1024 * 1024)
                    {
                        MessageBox.Show(this, "磁盘可用空间不足 300 MB，无法安装。", Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }
                catch { }
            }
            catch (Exception ex)
            {
                MessageBox.Show(this, "检查安装目录失败：" + ex.Message, Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            SetBusy(true);
            _lblStatus.Text = "正在安装启动器本体，请稍候……";
            _lblStatus.ForeColor = Color.FromArgb(95, 102, 112);
            try
            {
                InstallEngine.PrepareDirectory(full);
                InstallEngine.WriteLog(full, "UI install begin; dir=" + full + "; disclaimer_accepted=true");
                await Task.Run(() => InstallEngine.ExtractPayload(full));
                var warnings = InstallEngine.CreateShortcuts(full, _chkDesktop.Checked, true);
                string wizardError;
                bool launched = InstallEngine.LaunchGamePack(full, out wizardError);
                InstallEngine.WriteLog(full, "UI install OK; wizard=" + launched + (wizardError != "" ? "; wizard_error=" + wizardError : "") + "; warnings=" + warnings.Count);
                if (!launched)
                {
                    SetBusy(false);
                    _lblStatus.Text = "启动器已安装，但自动打开接入流程失败。";
                    _lblStatus.ForeColor = Color.FromArgb(175, 35, 35);
                    MessageBox.Show(this,
                        "启动器已安装到：\r\n" + full + "\r\n\r\n但自动打开“接入游戏包本体”流程失败：" + wizardError +
                        "\r\n\r\n请打开启动器，点击“接入游戏包本体”按钮继续。",
                        Text, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }
                _lblStatus.Text = "安装完成，正在打开接入游戏包本体流程……";
                _lblStatus.ForeColor = Color.FromArgb(0, 120, 60);
                SetBusy(false);
                await Task.Delay(650);
                Close();
            }
            catch (Exception ex)
            {
                SetBusy(false);
                _lblStatus.Text = "安装失败：" + ex.Message;
                _lblStatus.ForeColor = Color.FromArgb(175, 35, 35);
                InstallEngine.WriteLog(full, "UI install FAILED: " + ex.ToString());
                InstallEngine.TryWriteErrorLog("UI install failed: " + ex.ToString());
                MessageBox.Show(this, "安装失败：\r\n" + ex.Message + "\r\n\r\n日志：" + Path.Combine(full, "installer_install.log"), Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }

    static class Program
    {
        [STAThread]
        static int Main(string[] args)
        {
            InstallOptions options = InstallOptions.Parse(args);
            if (options.Silent)
            {
                try
                {
                    InstallResult result = InstallEngine.InstallAll(options);
                    return 0;
                }
                catch (Exception ex)
                {
                    InstallEngine.TryWriteErrorLog("silent install failed: " + ex.ToString());
                    return 1;
                }
            }
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new InstallForm(options));
            return 0;
        }
    }
}

using ITRecoveryTool.UI.Helpers;
using ITRecoveryTool.UI.Services;
using System.Diagnostics;

namespace ITRecoveryTool.UI
{
    public partial class MainForm : Form
    {
        private readonly TeamsService _teamsService;
        private readonly OutlookService _outlookService;
        private CancellationTokenSource? _cancellationTokenSource;
        
        public MainForm()
        {
            InitializeComponent();
            _teamsService = new TeamsService();
            _outlookService = new OutlookService();
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            // 1. Yetki Kontrolü
            if (!Helpers.AdminHelper.IsRunningAsAdmin())
            {
                MessageBox.Show("Bu araç servisleri durdurmak ve dosya silmek için YÖNETİCİ yetkisi gerektirir.\n\n" +
                        "Lütfen uygulamayı sağ tıklayıp 'Yönetici Olarak Çalıştır' seçeneği ile başlatın.",
                        "Yetki Hatası", MessageBoxButtons.OK, MessageBoxIcon.Error);
                Application.Exit();
                return;
            }

            // 2. Kullanıcı Listesi Yükle
            RefreshUserList();
        }

        private void RefreshUserList()
        {
            var users = UserHelper.GetActiveUsers();
            cmbUsers.Items.Clear();

            if (users.Count > 0)
            {
                cmbUsers.Items.AddRange(users.ToArray());
                cmbUsers.SelectedIndex = 0;
            }
            else
            {
                WriteLog("Kullanıcı profilleri çekilemedi!");
                Logger.LogError("Kullanıcı profilleri çekilemedi!");
            }
        }

        private async void btnFixTeams_Click(object sender, EventArgs e)
        {
            string? selectedUser = cmbUsers.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedUser))
            {
                MessageBox.Show("Lütfen bir kullanıcı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = new CancellationTokenSource();
            
            SetUIEnabled(false);
            bool doClearCreds = chkClearCredentials.Checked;
            bool doNetReset = chkNetworkReset.Checked;
            WriteLog($"{selectedUser} için Teams onarımı başlıyor...");
            Logger.LogInfo($"Teams onarımı başlatıldı - Kullanıcı: {selectedUser}, ClearCreds: {doClearCreds}, NetReset: {doNetReset}");
            if (doClearCreds) WriteLog("Bilgi: Kimlik bilgileri temizlenecek.");

            try
            {
                string result = await _teamsService.ExecuteRecoveryAsync(selectedUser, doClearCreds, doNetReset, _cancellationTokenSource.Token);
                WriteLog(result);
            }
            catch (OperationCanceledException)
            {
                WriteLog("İşlem kullanıcı tarafından iptal edildi.");
                Logger.LogWarning("Teams recovery cancelled by user");
            }
            catch (Exception ex)
            {
                WriteLog($"Beklenmeyen hata: {ex.Message}");
                Logger.LogError("Unexpected error in Teams recovery", ex);
            }
            finally
            {
                SetUIEnabled(true);
            }
        }

        private async void btnFixOutlook_Click(object sender, EventArgs e)
        {
            string? selectedUser = cmbUsers.SelectedItem?.ToString();
            if (string.IsNullOrEmpty(selectedUser))
            {
                MessageBox.Show("Lütfen bir kullanıcı seçiniz.", "Uyarı", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            _cancellationTokenSource?.Dispose();
            _cancellationTokenSource = new CancellationTokenSource();
            
            SetUIEnabled(false);

            bool useClassic = rbClassicOutlook.Checked;
            bool doClearCreds = chkClearCredentials.Checked;
            bool doNetReset = chkNetworkReset.Checked;
            WriteLog($"{selectedUser} için {(useClassic ? "Klasik" : "New")} Outlook onarımı başlıyor...");
            Logger.LogInfo($"Outlook onarımı başlatıldı - Kullanıcı: {selectedUser}, Classic: {useClassic}, ClearCreds: {doClearCreds}, NetReset: {doNetReset}");

            try
            {
                string result = await _outlookService.ExecuteRecoveryAsync(selectedUser, useClassic, doClearCreds, doNetReset, _cancellationTokenSource.Token);
                WriteLog(result);
            }
            catch (OperationCanceledException)
            {
                WriteLog("İşlem kullanıcı tarafından iptal edildi.");
                Logger.LogWarning("Outlook recovery cancelled by user");
            }
            catch (Exception ex)
            {
                WriteLog($"Beklenmeyen hata: {ex.Message}");
                Logger.LogError("Unexpected error in Outlook recovery", ex);
            }
            finally
            {
                SetUIEnabled(true);
            }
        }

        private void WriteLog(string message)
        {
            string displayMessage = $"[{DateTime.Now:HH:mm:ss}] {message}";
            rtbLogs.AppendText(displayMessage + Environment.NewLine);
            rtbLogs.SelectionStart = rtbLogs.Text.Length;
            rtbLogs.ScrollToCaret();
        }

        private void SetUIEnabled(bool state)
        {
            cmbUsers.Enabled = state;
            btnFixTeams.Enabled = state;
            btnFixOutlook.Enabled = state;
            btnCancel.Enabled = !state;
            btnCancel.Visible = !state;
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            if (_cancellationTokenSource != null && !_cancellationTokenSource.IsCancellationRequested)
            {
                WriteLog("İptal isteği gönderiliyor...");
                Logger.LogInfo("User requested operation cancellation");
                _cancellationTokenSource.Cancel();
                btnCancel.Enabled = false;
            }
        }

        private void btnOpenLogs_Click(object sender, EventArgs e)
        {
            try
            {
                string path = Helpers.Logger.GetLogFolderPath();
                Process.Start(new ProcessStartInfo
                {
                    FileName = "explorer.exe",
                    Arguments = path,
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Klasör açılamadı: {ex.Message}");
                Logger.LogError("Log klasörü açılamadı", ex);
            }
        }
    }
}

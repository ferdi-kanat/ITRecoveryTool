using ITRecoveryTool.UI.Helpers;
using ITRecoveryTool.UI.Models;
using System.Text;

namespace ITRecoveryTool.UI.Services
{
    public class TeamsService
    {
        // New Teams Cache Paths
        private const string NewTeamsCacheSuffix = @"AppData\Local\Packages\MSTeams_8wekyb3d8bbwe\LocalCache\Microsoft\MSTeams";
        
        // Legacy Teams Paths (Classic Desktop Client)
        private const string LegacyTeamsCacheSuffix = @"AppData\Roaming\Microsoft\Teams\Cache";
        private const string LegacyTeamsAppDataSuffix = @"AppData\Roaming\Microsoft\Teams";
        
        // WebView2 Data (Critical for New Teams)
        private const string WebView2DataSuffix = @"AppData\Local\Microsoft\TeamsMeetingAddin\WebView2";
        private const string WebView2GeneralSuffix = @"AppData\Local\Microsoft\EdgeWebView\EBWebView";
        
        // Configuration & Settings
        private const string TeamsSettingsSuffix = @"AppData\Roaming\Microsoft\Teams\settings.json";
        private const string TeamsDesktopConfigSuffix = @"AppData\Roaming\Microsoft\Teams\desktop-config.json";
        
        // Logs (can grow large over time)
        private const string TeamsLogsSuffix = @"AppData\Roaming\Microsoft\Teams\logs.txt";
        private const string TeamsLogsDirectorySuffix = @"AppData\Roaming\Microsoft\Teams\Logs";
        
        // GPU Cache
        private const string TeamsGPUCacheSuffix = @"AppData\Roaming\Microsoft\Teams\GPUCache";

        // Process names to terminate
        private static readonly string[] TeamsProcesses = ["ms-teams", "Teams", "msteamsupdate", "msedgewebview2", "msedge"];

        // Cleanup paths for Teams
        private static readonly Dictionary<string, string> CleanupPaths = new()
        {
            { "New Teams Cache", NewTeamsCacheSuffix },
            { "Legacy Teams Cache", LegacyTeamsCacheSuffix },
            { "Legacy Teams AppData", LegacyTeamsAppDataSuffix },
            { "WebView2 Teams Data", WebView2DataSuffix },
            { "WebView2 General Cache", WebView2GeneralSuffix },
            { "Teams Logs", TeamsLogsDirectorySuffix },
            { "Teams GPU Cache", TeamsGPUCacheSuffix }
        };

        // Configuration files to clean
        private static readonly Dictionary<string, string> ConfigFiles = new()
        {
            { "settings.json", TeamsSettingsSuffix },
            { "desktop-config.json", TeamsDesktopConfigSuffix },
            { "logs.txt", TeamsLogsSuffix }
        };

        private const int InitialStringBuilderCapacity = 4096;

        public async Task<string> ExecuteRecoveryAsync(string userName, bool clearCredentials, bool resetNetwork, CancellationToken cancellationToken = default)
        {
            StringBuilder logResult = new StringBuilder(InitialStringBuilderCapacity);
            logResult.AppendLine($"--- Microsoft Teams Onarım Başlatıldı ({DateTime.Now:HH:mm:ss}) ---");
            logResult.AppendLine($"Hedef Kullanıcı: {userName}");

            try
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                // 1. ADIM: Süreçleri Sonlandır (Teams + WebView2 + Edge Processes)
                logResult.AppendLine("> Adım 1: Teams ve ilgili işlemler sonlandırılıyor...");
                await ProcessKillingHelper.KillProcessesWithRetryAsync(TeamsProcesses, logResult, cancellationToken);

                cancellationToken.ThrowIfCancellationRequested();
                
                // 2. ADIM: Kapsamlı Cache ve Veri Temizliği
                logResult.AppendLine("> Adım 2: Teams cache ve veri dosyaları temizleniyor...");
                await DirectoryCleanupHelper.CleanupDirectoriesAsync(userName, CleanupPaths, logResult, cancellationToken);

                cancellationToken.ThrowIfCancellationRequested();
                
                // 3. ADIM: Konfigürasyon Dosyalarını Temizle
                logResult.AppendLine("> Adım 3: Teams ayar dosyaları temizleniyor...");
                int deletedCount = DirectoryCleanupHelper.DeleteConfigFiles(userName, ConfigFiles, logResult, cancellationToken);

                if (deletedCount == 0)
                {
                    logResult.AppendLine("  ○ Temizlenecek ayar dosyası bulunamadı.");
                }
                else
                {
                    logResult.AppendLine($"  Toplam {deletedCount} ayar dosyası temizlendi.");
                }

                cancellationToken.ThrowIfCancellationRequested();
                
                // 4. ADIM: EKSTRA ONARIMLAR (İsteğe Bağlı)
                if (clearCredentials)
                {
                    logResult.AppendLine("> Adım 4: Office/Teams Kimlik bilgileri temizleniyor...");
                    string regResult = RegistryHelper.ClearOfficeIdentities(userName);
                    logResult.AppendLine($"  Sonuç: {regResult}");
                }

                if (resetNetwork)
                {
                    logResult.AppendLine("> Adım 5: Ağ (DNS) sıfırlanıyor...");
                    string netResult = SystemRepairHelper.ResetNetworkSettings();
                    logResult.AppendLine($"  Sonuç: {netResult}");
                }

                cancellationToken.ThrowIfCancellationRequested();
                
                // 5. ADIM: Başlatma ve Sağlık Kontrolü
                logResult.AppendLine("> Adım 6: Teams yeniden başlatılıyor...");
                ProcessHelper.StartProcess("msteams:");

                logResult.AppendLine("  > Uygulama durumu izleniyor (Max 30sn)...");
                var healthCheck = await HealthCheckHelper.VerifyAppLaunchAsync("ms-teams", timeoutSeconds: 30, cancellationToken);

                if (healthCheck.Status == OperationStatus.Success)
                    logResult.AppendLine($"  [BAŞARILI] {healthCheck.Message}");
                else
                    logResult.AppendLine($"  [UYARI] {healthCheck.Message} (Login ekranında bekliyor olabilir)");

                logResult.AppendLine("");
                logResult.AppendLine("=== İşlem Tamamlandı ===");
                logResult.AppendLine("Teams temizlik ve onarım işlemi başarıyla tamamlandı.");
                logResult.AppendLine("Not: İlk açılışta giriş yapmanız ve ayarları yeniden yapılandırmanız gerekebilir.");
            }
            catch (OperationCanceledException)
            {
                logResult.AppendLine("--- İşlem İptal Edildi ---");
                Logger.LogWarning($"Teams recovery cancelled for user: {userName}");
            }
            catch (Exception ex)
            {
                logResult.AppendLine($"KRİTİK HATA: {ex.Message}");
                Logger.LogError($"Critical error in Teams recovery for user: {userName}", ex);
            }

            return logResult.ToString();
        }
    }
}
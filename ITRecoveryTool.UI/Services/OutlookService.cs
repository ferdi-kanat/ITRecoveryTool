using ITRecoveryTool.UI.Helpers;
using ITRecoveryTool.UI.Models;
using System.Text;

namespace ITRecoveryTool.UI.Services
{
    public class OutlookService
    {
        // New Outlook (Outlook for Windows) Cache Paths
        private const string NewOutlookCacheSuffix = @"AppData\Local\Packages\Microsoft.OutlookForWindows_8wekyb3d8bbwe\LocalCache\Microsoft\Outlook";
        private const string NewOutlookAppDataSuffix = @"AppData\Local\Packages\Microsoft.OutlookForWindows_8wekyb3d8bbwe\LocalCache";

        // WebView2 Cache for New Outlook (Critical)
        private const string NewOutlookWebView2Suffix = @"AppData\Local\Packages\Microsoft.OutlookForWindows_8wekyb3d8bbwe\LocalCache\Microsoft\EdgeWebView";
        private const string OutlookWebView2GeneralSuffix = @"AppData\Local\Microsoft\EdgeWebView\EBWebView\Microsoft.OutlookForWindows";

        // Classic Outlook Cache Paths
        private const string OutlookRoamCacheSuffix = @"AppData\Local\Microsoft\Outlook\RoamCache";
        private const string OutlookFormsCacheSuffix = @"AppData\Local\Microsoft\Forms";
        private const string OutlookOfflineAddressCacheSuffix = @"AppData\Local\Microsoft\Outlook\Offline Address Books";

        // Navigation Pane Settings (Classic Outlook)
        private const string OutlookNavigationPaneSuffix = @"AppData\Roaming\Microsoft\Outlook";

        // Temporary Files and Logs
        private const string OutlookTempSuffix = @"AppData\Local\Microsoft\Outlook\Temp";
        private const string OutlookLogsSuffix = @"AppData\Local\Temp\Outlook Logging";

        // New Outlook AppId
        private const string NewOutlookAppId = "Microsoft.OutlookForWindows_8wekyb3d8bbwe!Microsoft.OutlookforWindows";

        // Process names to terminate
        private static readonly string[] OutlookProcesses = ["olk", "outlook", "OfficeC2RClient", "msedgewebview2", "msedge"];

        // Cleanup paths for Classic Outlook
        private static readonly Dictionary<string, string> ClassicCleanupPaths = new()
        {
            { "RoamCache", OutlookRoamCacheSuffix },
            { "Forms Cache", OutlookFormsCacheSuffix },
            { "Offline Address Books", OutlookOfflineAddressCacheSuffix },
            { "Temp Files", OutlookTempSuffix },
            { "Outlook Logs", OutlookLogsSuffix }
        };

        // Cleanup paths for New Outlook
        private static readonly Dictionary<string, string> NewOutlookCleanupPaths = new()
        {
            { "New Outlook Cache", NewOutlookCacheSuffix },
            { "New Outlook AppData", NewOutlookAppDataSuffix },
            { "New Outlook WebView2 Cache", NewOutlookWebView2Suffix },
            { "WebView2 General Cache", OutlookWebView2GeneralSuffix },
            { "Outlook Temp Files", OutlookTempSuffix },
            { "Outlook Logs", OutlookLogsSuffix }
        };

        // Config file patterns for Classic Outlook
        private static readonly string[] ConfigFilePatterns = ["*.xml", "*.dat", "outcmd.dat"];

        private const int InitialStringBuilderCapacity = 4096;

        /// <summary>
        /// Outlook onarım, temizlik ve kontrollü başlatma sürecini yönetir.
        /// </summary>
        /// <param name="userName">İşlem yapılacak kullanıcı</param>
        /// <param name="launchInSafeMode">True ise Classic Outlook'u /safe parametresiyle açar.</param>
        /// <param name="cancellationToken">Cancellation token for operation cancellation</param>
        public async Task<string> ExecuteRecoveryAsync(string userName, bool isClassicMode, bool clearCredentials, bool resetNetwork, CancellationToken cancellationToken = default)
        {
            StringBuilder logResult = new StringBuilder(InitialStringBuilderCapacity);
            logResult.AppendLine($"--- Outlook Onarım Başlatıldı ({DateTime.Now:HH:mm:ss}) ---");
            logResult.AppendLine($"Hedef Kullanıcı: {userName}");
            logResult.AppendLine($"Mod: {(isClassicMode ? "Classic Outlook (Safe Mode)" : "New Outlook (Standart)")}");

            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                // 1. ADIM: Süreçleri Sonlandır (Outlook + Office Click-to-Run + WebView2)
                logResult.AppendLine("> Adım 1: Outlook ve ilgili işlemler sonlandırılıyor...");
                await ProcessKillingHelper.KillProcessesWithRetryAsync(OutlookProcesses, logResult, cancellationToken);

                cancellationToken.ThrowIfCancellationRequested();

                // 2. ADIM: Kapsamlı Cache ve Veri Temizliği
                logResult.AppendLine("> Adım 2: Outlook cache ve veri dosyaları temizleniyor...");

                if (isClassicMode)
                {
                    logResult.AppendLine("  Mod: Classic Outlook - Güvenli cache temizliği yapılıyor...");
                    logResult.AppendLine("  Not: OST/PST dosyaları korunacak (veri güvenliği).");
                    await DirectoryCleanupHelper.CleanupDirectoriesAsync(userName, ClassicCleanupPaths, logResult, cancellationToken);
                }
                else
                {
                    logResult.AppendLine("  Mod: New Outlook - Kapsamlı cache temizliği yapılıyor...");
                    await DirectoryCleanupHelper.CleanupDirectoriesAsync(userName, NewOutlookCleanupPaths, logResult, cancellationToken);
                }

                cancellationToken.ThrowIfCancellationRequested();

                // 3. ADIM: Navigation Pane ve Konfigürasyon Temizliği (Sadece Classic)
                if (isClassicMode)
                {
                    logResult.AppendLine("> Adım 3: Classic Outlook ayar dosyaları temizleniyor...");
                    
                    int deletedCount = DirectoryCleanupHelper.DeleteConfigFilesByPattern(
                        userName, 
                        OutlookNavigationPaneSuffix, 
                        ConfigFilePatterns, 
                        logResult, 
                        cancellationToken);

                    if (deletedCount == 0)
                    {
                        logResult.AppendLine("  ○ Temizlenecek ayar dosyası bulunamadı.");
                    }
                    else
                    {
                        logResult.AppendLine($"  Toplam {deletedCount} ayar dosyası temizlendi.");
                    }
                }

                cancellationToken.ThrowIfCancellationRequested();

                // 4. ADIM: EKSTRA ONARIMLAR (İsteğe Bağlı)
                if (clearCredentials)
                {
                    logResult.AppendLine("> Adım 4: Office/Outlook Kimlik bilgileri temizleniyor...");
                    string regResult = RegistryHelper.ClearOfficeIdentities(userName);
                    logResult.AppendLine($"  Sonuç: {regResult}");
                }

                if (resetNetwork)
                {
                    logResult.AppendLine("> Adım 5: Ağ ayarları (DNS) sıfırlanıyor...");
                    string netResult = SystemRepairHelper.ResetNetworkSettings();
                    logResult.AppendLine($"  Sonuç: {netResult}");
                }

                cancellationToken.ThrowIfCancellationRequested();

                // 5. ADIM: Başlatma ve Sağlık Kontrolü
                logResult.AppendLine("> Adım 6: Outlook yeniden başlatılıyor...");

                if (isClassicMode)
                {
                    // SENARYO A: Classic Outlook - Safe Mode
                    try
                    {
                        ProcessHelper.StartProcess("outlook.exe", "/safe");
                        logResult.AppendLine("  > Komut gönderildi: outlook.exe /safe");

                        var healthCheck = await HealthCheckHelper.VerifyAppLaunchAsync("outlook", timeoutSeconds: 15, cancellationToken);

                        if (healthCheck.Status == OperationStatus.Success)
                            logResult.AppendLine($"  [BAŞARILI] {healthCheck.Message}");
                        else
                            logResult.AppendLine($"  [UYARI] {healthCheck.Message}");
                    }
                    catch (Exception ex)
                    {
                        logResult.AppendLine($"  [HATA] Safe Mode başlatılamadı: {ex.Message}");
                        Logger.LogError("Failed to launch Classic Outlook in Safe Mode", ex);
                    }
                }
                else
                {
                    // SENARYO B: New Outlook - Standart
                    string launchCommand = $@"shell:AppsFolder\{NewOutlookAppId}";
                    try
                    {
                        ProcessHelper.StartProcess("explorer.exe", launchCommand);
                        logResult.AppendLine("  > Komut gönderildi: New Outlook");

                        var healthCheck = await HealthCheckHelper.VerifyAppLaunchAsync("olk", timeoutSeconds: 25, cancellationToken);

                        if (healthCheck.Status == OperationStatus.Success)
                            logResult.AppendLine($"  [BAŞARILI] {healthCheck.Message}");
                        else
                            logResult.AppendLine($"  [UYARI] {healthCheck.Message} (New Outlook arka planda yükleniyor olabilir)");
                    }
                    catch (Exception ex)
                    {
                        logResult.AppendLine($"  [HATA] New Outlook başlatılamadı: {ex.Message}");
                        Logger.LogError("Failed to launch New Outlook", ex);
                    }
                }

                logResult.AppendLine("");
                logResult.AppendLine("=== İşlem Tamamlandı ===");
                logResult.AppendLine($"Outlook onarım işlemi tamamlandı ({(isClassicMode ? "Classic Safe Mode" : "New Outlook")}).");
                logResult.AppendLine("Not: İlk açılışta giriş yapmanız ve profil ayarlarını kontrol etmeniz gerekebilir.");
            }
            catch (OperationCanceledException)
            {
                logResult.AppendLine("--- İşlem İptal Edildi ---");
                Logger.LogWarning($"Outlook recovery cancelled for user: {userName}");
            }
            catch (Exception ex)
            {
                logResult.AppendLine($"KRİTİK HATA: {ex.Message}");
                Logger.LogError($"Critical error in Outlook recovery for user: {userName}", ex);
            }

            return logResult.ToString();
        }
    }
}
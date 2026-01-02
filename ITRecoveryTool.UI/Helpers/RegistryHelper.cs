using Microsoft.Win32;
using System.Security.Principal;

namespace ITRecoveryTool.UI.Helpers
{
    public static class RegistryHelper
    {
        /// <summary>
        /// Seçili kullanıcının (Target User) Office kimlik bilgilerini temizler.
        /// Admin yetkisiyle çalışırken doğru kullanıcının registry alanına (HKEY_USERS) erişir.
        /// </summary>
        public static string ClearOfficeIdentities(string userName)
        {
            string sid;
            try
            {
                // 1. Kullanıcı adını SID'ye çevir (Örn: S-1-5-21-...)
                NTAccount f = new NTAccount(userName);
                SecurityIdentifier s = (SecurityIdentifier)f.Translate(typeof(SecurityIdentifier));
                sid = s.ToString();
            }
            catch (Exception ex)
            {
                Logger.LogError($"SID resolution failed for user: {userName}", ex);
                return $"Kullanıcı SID'si bulunamadı. Kullanıcı adı doğru mu? ({userName})";
            }

            // 2. HKEY_USERS altında bu SID yüklü mü kontrol et ve Identity anahtarını temizle
            // Not: Kullanıcı oturumu açıksa (Logged On) SID burada görünür.
            string identityPath = $@"{sid}\Software\Microsoft\Office\16.0\Common\Identity\Identities";
            
            try
            {
                // Directly try to open the identities key - this will also verify SID is loaded
                using (RegistryKey? identitiesKey = Registry.Users.OpenSubKey(identityPath, writable: true))
                {
                    if (identitiesKey == null)
                    {
                        // Check if SID exists but no identities, or SID not loaded at all
                        using (RegistryKey? userHive = Registry.Users.OpenSubKey(sid))
                        {
                            if (userHive == null)
                            {
                                Logger.LogWarning($"User registry hive not loaded for SID: {sid}");
                                return $"Kullanıcı kayıt defteri yüklü değil. Kullanıcı oturum açmış mı? (SID: {sid})";
                            }
                        }
                        
                        Logger.LogInfo($"No Office identities found at: {identityPath}");
                        return "Temizlenecek Office kimlik bilgisi bulunamadı.";
                    }

                    string[] subKeys = identitiesKey.GetSubKeyNames();
                    if (subKeys.Length == 0)
                    {
                        Logger.LogInfo($"Office identities key exists but is empty: {identityPath}");
                        return "Kimlik anahtarı boş, temizlenecek veri yok.";
                    }

                    int deletedCount = 0;
                    List<string> failedKeys = new();

                    foreach (string subKey in subKeys)
                    {
                        try
                        {
                            identitiesKey.DeleteSubKeyTree(subKey);
                            deletedCount++;
                            Logger.LogInfo($"Deleted Office identity: {subKey}");
                        }
                        catch (Exception ex)
                        {
                            failedKeys.Add(subKey);
                            Logger.LogError($"Failed to delete identity subkey: {subKey}", ex);
                        }
                    }

                    if (failedKeys.Count > 0)
                    {
                        return $"Kısmi temizlik: {deletedCount} kimlik silindi, {failedKeys.Count} başarısız.";
                    }

                    Logger.LogInfo($"Successfully cleared {deletedCount} Office identities for user: {userName}");
                    return $"Kullanıcının kimlik önbelleği başarıyla temizlendi ({deletedCount} kayıt).";
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                Logger.LogError($"Access denied clearing Office identities for: {userName}", ex);
                return "Registry erişim hatası: Yetki reddedildi. Uygulama yönetici olarak çalışıyor mu?";
            }
            catch (Exception ex)
            {
                Logger.LogError($"Registry operation failed for user: {userName}", ex);
                return $"Registry erişim hatası: {ex.Message}";
            }
        }
    }
}
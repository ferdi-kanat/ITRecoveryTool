using System.Diagnostics;

namespace ITRecoveryTool.UI.Helpers
{
    public static class SystemRepairHelper
    {
        /// <summary>
        /// DNS önbelleğini temizler (ipconfig /flushdns).
        /// </summary>
        public static string ResetNetworkSettings()
        {
            try
            {
                ProcessStartInfo psi = new ProcessStartInfo
                {
                    FileName = "cmd.exe",
                    Arguments = "/c ipconfig /flushdns",
                    WindowStyle = ProcessWindowStyle.Hidden,
                    CreateNoWindow = true,
                    UseShellExecute = false,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using var proc = Process.Start(psi);

                if (proc == null)
                {
                    const string errorMsg = "DNS sıfırlama başlatılamadı.";
                    Logger.LogError(errorMsg);
                    return errorMsg;
                }

                // Wait for exit first, then read streams to prevent deadlock
                bool exited = proc.WaitForExit(5000);

                string output = proc.StandardOutput.ReadToEnd();
                string error = proc.StandardError.ReadToEnd();

                if (!exited)
                {
                    proc.Kill();
                    proc.WaitForExit();
                    const string timeoutMsg = "DNS sıfırlama zaman aşımına uğradı.";
                    Logger.LogWarning(timeoutMsg);
                    return timeoutMsg;
                }

                if (proc.ExitCode != 0)
                {
                    string errorMsg = $"DNS sıfırlama hatası (Exit Code: {proc.ExitCode}): {error}";
                    Logger.LogError(errorMsg);
                    return errorMsg;
                }

                Logger.LogInfo("DNS önbelleği başarıyla sıfırlandı.");
                return "DNS önbelleği sıfırlandı.";
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                string errorMsg = $"Ağ sıfırlama yetki hatası: {ex.Message}";
                Logger.LogError(errorMsg, ex);
                return errorMsg;
            }
            catch (Exception ex)
            {
                string errorMsg = $"Ağ sıfırlama hatası: {ex.Message}";
                Logger.LogError(errorMsg, ex);
                return errorMsg;
            }
        }
    }
}
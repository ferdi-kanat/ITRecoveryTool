using System.Diagnostics;
using ITRecoveryTool.UI.Models;

namespace ITRecoveryTool.UI.Helpers
{
    public static class HealthCheckHelper
    {
        /// <summary>
        /// Belirtilen işlemin başlamasını ve 'Responding' (Yanıt Veriyor) durumuna geçmesini bekler.
        /// </summary>
        /// <param name="processName">İşlem adı (uzantısız). Örn: "ms-teams", "outlook"</param>
        /// <param name="timeoutSeconds">Maksimum bekleme süresi (Saniye)</param>
        /// <param name="cancellationToken">Cancellation token for operation cancellation</param>
        public static async Task<ProcessActionResult> VerifyAppLaunchAsync(string processName, int timeoutSeconds = 20, CancellationToken cancellationToken = default)
        {
            DateTime deadLine = DateTime.Now.AddSeconds(timeoutSeconds);

            while (DateTime.Now < deadLine)
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                Process[] processes = Process.GetProcessesByName(processName);
                
                try
                {
                    if (processes.Length > 0)
                    {
                        foreach (var proc in processes)
                        {
                            try
                            {
                                if (proc.Responding)
                                {
                                    int pid = proc.Id;
                                    return ProcessActionResult.CreateSuccess($"Uygulama başarıyla başlatıldı ve yanıt veriyor: {processName} (PID: {pid})");
                                }
                            }
                            catch
                            {
                                // Ignore process access errors
                            }
                        }
                    }
                }
                finally
                {
                    // Dispose all processes once at the end
                    foreach (var proc in processes)
                    {
                        proc.Dispose();
                    }
                }
                
                await Task.Delay(1000, cancellationToken);
            }
            
            return ProcessActionResult.CreateFailure($"Uygulama başlatılamadı veya yanıt vermiyor (Timeout: {timeoutSeconds}sn).");
        }
    }
}

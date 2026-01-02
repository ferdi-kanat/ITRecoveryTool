using ITRecoveryTool.UI.Models;
using System.Text;

namespace ITRecoveryTool.UI.Helpers
{
    /// <summary>
    /// Shared helper for process killing operations across services.
    /// Eliminates duplicate code from TeamsService and OutlookService.
    /// </summary>
    public static class ProcessKillingHelper
    {
        /// <summary>
        /// Kills all processes in the provided array with retry and force kill logic.
        /// </summary>
        /// <param name="processNames">Array of process names to terminate</param>
        /// <param name="logResult">StringBuilder to append log messages</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>True if any processes were killed, false otherwise</returns>
        public static async Task<bool> KillProcessesWithRetryAsync(
            string[] processNames, 
            StringBuilder logResult, 
            CancellationToken cancellationToken)
        {
            bool anyKilled = false;
            bool needsForceKill = false;

            // First attempt: Normal kill
            foreach (string processName in processNames)
            {
                var killResult = ProcessManager.KillProcessTree(processName);

                if (killResult.Status == OperationStatus.Success)
                {
                    anyKilled = true;
                    logResult.AppendLine($"  [OK] {killResult.Message}");
                }
                else if (killResult.Status == OperationStatus.PartialSuccess)
                {
                    logResult.AppendLine($"  [UYARI] {killResult.Message}");
                    needsForceKill = true;
                    anyKilled = true;
                }
                else if (killResult.Status == OperationStatus.Failed)
                {
                    logResult.AppendLine($"  [HATA] {killResult.Message}");
                    needsForceKill = true;
                }
            }

            // Second attempt: Force kill if needed
            if (needsForceKill)
            {
                logResult.AppendLine("  > Normal sonlandýrma baþarýsýz, zorla kapatýlýyor (taskkill /F)...");

                foreach (string processName in processNames)
                {
                    var forceResult = ProcessManager.ForceKillAll(processName);
                    if (forceResult.Status == OperationStatus.Success)
                    {
                        logResult.AppendLine($"  [OK] {forceResult.Message}");
                        anyKilled = true;
                    }
                }

                logResult.AppendLine("  > Dosya kilitleri serbest býrakýlmasý bekleniyor (8 saniye)...");
                await Task.Delay(8000, cancellationToken);
            }
            else if (anyKilled)
            {
                logResult.AppendLine("  > Süreçlerin tamamen kapanmasý bekleniyor (5 saniye)...");
                await Task.Delay(5000, cancellationToken);
            }
            else
            {
                logResult.AppendLine("  [Bilgi] Çalýþan iþlem bulunamadý.");
            }

            return anyKilled;
        }
    }
}

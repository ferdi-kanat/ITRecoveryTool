using System.Diagnostics;

namespace ITRecoveryTool.UI.Helpers
{
    /// <summary>
    /// Helper for process operations.
    /// For advanced process tree killing with retry logic, use ProcessManager.KillProcessTree.
    /// </summary>
    public static class ProcessHelper
    {
        /// <summary>
        /// Starts a process using shell execute.
        /// </summary>
        /// <param name="path">Path or URI to start (e.g., "outlook.exe", "msteams:", "https://...")</param>
        public static void StartProcess(string path)
        {
            StartProcess(path, string.Empty);
        }

        /// <summary>
        /// Starts a process with arguments using shell execute.
        /// </summary>
        /// <param name="path">Path or executable to start (e.g., "outlook.exe", "explorer.exe")</param>
        /// <param name="arguments">Command line arguments (e.g., "/safe", "shell:AppsFolder\...")</param>
        public static void StartProcess(string path, string arguments)
        {
            try
            {
                string logMessage = string.IsNullOrEmpty(arguments) 
                    ? $"Starting process: {path}"
                    : $"Starting process: {path} {arguments}";
                
                Logger.LogInfo(logMessage);

                using var process = Process.Start(new ProcessStartInfo
                {
                    FileName = path,
                    Arguments = arguments,
                    UseShellExecute = true
                });

                if (process == null)
                {
                    Logger.LogWarning($"Process.Start returned null for: {path}");
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Failed to start process: {path}", ex);
            }
        }
    }
}



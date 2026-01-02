using ITRecoveryTool.UI.Models;
using System.Diagnostics;
using System.Management;

namespace ITRecoveryTool.UI.Helpers
{
    public static class ProcessManager
    {
        public static ProcessActionResult KillProcessTree(string processName)
        {
            try
            {
                Logger.LogInfo($"Attempting to kill process tree: {processName}");
                
                Process[] processes = Process.GetProcessesByName(processName);
                
                if (processes.Length == 0)
                {
                    Logger.LogInfo($"Process not running: {processName}");
                    return ProcessActionResult.CreateSuccess($"Süreç çalışmıyor: {processName}");
                }

                // Build process tree once using single WMI query (huge performance gain)
                var processTree = BuildProcessTree();

                int killedCount = 0;
                foreach (var process in processes)
                {
                    try
                    {
                        using (process)
                        {
                            KillProcessAndChildren(process.Id, processTree);
                            killedCount++;
                        }
                    }
                    catch (Exception ex)
                    {
                        Logger.LogError($"Failed to kill process {process.Id}", ex);
                    }
                }

                if (!WaitForProcessToExit(processName, timeoutSeconds: 5))
                {
                    Process[] remainingProcesses = Process.GetProcessesByName(processName);
                    int remaining = remainingProcesses.Length;
                    
                    foreach (var proc in remainingProcesses)
                    {
                        proc.Dispose();
                    }
                    
                    Logger.LogWarning($"{remaining} instance(s) of {processName} still running after kill attempt");
                    return ProcessActionResult.CreateFailure($"Süreç tam olarak sonlandırılamadı: {processName} ({remaining} örnek kaldı)");
                }

                Logger.LogInfo($"Successfully killed {killedCount} instance(s) of {processName}");
                return ProcessActionResult.CreateSuccess($"Süreç ve alt dalları temizlendi: {processName}");
            }
            catch (Exception ex)
            {
                Logger.LogError($"KillProcessTree failed for {processName}", ex);
                return ProcessActionResult.CreateFailure($"KillProcessTree hatası: {ex.Message}", ex);
            }
        }

        private static bool WaitForProcessToExit(string processName, int timeoutSeconds)
        {
            for (int i = 0; i < timeoutSeconds; i++)
            {
                Process[] processes = Process.GetProcessesByName(processName);
                
                if (processes.Length == 0)
                {
                    Logger.LogInfo($"Process {processName} confirmed terminated after {i + 1}s");
                    return true;
                }
                
                foreach (var proc in processes)
                {
                    proc.Dispose();
                }
                
                Thread.Sleep(1000);
            }
            return false;
        }

        /// <summary>
        /// Builds a complete process tree using a single WMI query for optimal performance.
        /// This is dramatically faster than querying WMI separately for each process.
        /// </summary>
        /// <returns>Dictionary mapping parent process IDs to lists of child process IDs</returns>
        private static Dictionary<int, List<int>> BuildProcessTree()
        {
            var tree = new Dictionary<int, List<int>>();
            
            try
            {
                // Single WMI query to get ALL process relationships at once
                // This is ~90% faster than individual queries per process
                using var searcher = new ManagementObjectSearcher(
                    "SELECT ProcessID, ParentProcessID FROM Win32_Process");
                using var results = searcher.Get();
                
                foreach (ManagementObject mo in results)
                {
                    using (mo)
                    {
                        try
                        {
                            int processId = Convert.ToInt32(mo["ProcessID"]);
                            int parentId = Convert.ToInt32(mo["ParentProcessID"]);
                            
                            if (!tree.TryGetValue(parentId, out var children))
                            {
                                children = new List<int>();
                                tree[parentId] = children;
                            }
                            
                            children.Add(processId);
                        }
                        catch (Exception ex)
                        {
                            Logger.LogError($"Failed to process WMI result", ex);
                        }
                    }
                }
                
                Logger.LogInfo($"Process tree built successfully with {tree.Count} parent processes");
            }
            catch (Exception ex)
            {
                Logger.LogError("Failed to build process tree via WMI", ex);
            }
            
            return tree;
        }

        /// <summary>
        /// Recursively kills a process and all its children using a pre-built process tree.
        /// This avoids the O(N²) complexity of querying WMI for each child process.
        /// </summary>
        private static void KillProcessAndChildren(int pid, Dictionary<int, List<int>> processTree)
        {
            // Find and kill all children first (depth-first traversal)
            if (processTree.TryGetValue(pid, out var children))
            {
                foreach (int childPid in children)
                {
                    KillProcessAndChildren(childPid, processTree);
                }
            }

            // Then kill the parent process
            try
            {
                using var proc = Process.GetProcessById(pid);
                if (!proc.HasExited)
                {
                    proc.Kill();
                    proc.WaitForExit(2000);
                }
            }
            catch (ArgumentException)
            {
                Logger.LogInfo($"Process {pid} already exited before kill attempt");
            }
            catch (UnauthorizedAccessException ex)
            {
                Logger.LogError($"Access denied killing process {pid}", ex);
            }
            catch (System.ComponentModel.Win32Exception ex)
            {
                Logger.LogError($"Win32 error killing process {pid}", ex);
            }
            catch (Exception ex)
            {
                Logger.LogError($"Unexpected error killing process {pid}", ex);
            }
        }

        /// <summary>
        /// Forces termination of all processes with the given name using Windows taskkill /F /T
        /// Use as last resort when KillProcessTree fails.
        /// </summary>
        public static ProcessActionResult ForceKillAll(string processName)
        {
            try
            {
                Logger.LogInfo($"Force killing all instances: {processName}");
                
                var psi = new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "taskkill",
                    Arguments = $"/F /IM {processName}.exe /T",
                    UseShellExecute = false,
                    CreateNoWindow = true,
                    RedirectStandardOutput = true,
                    RedirectStandardError = true
                };

                using var process = System.Diagnostics.Process.Start(psi);
                if (process == null)
                    return ProcessActionResult.CreateFailure($"Failed to start taskkill for: {processName}");

                process.WaitForExit();
                string output = process.StandardOutput.ReadToEnd();
                string error = process.StandardError.ReadToEnd();

                // Wait for processes to fully terminate
                System.Threading.Thread.Sleep(1000);

                // Verify all instances are gone
                var remaining = System.Diagnostics.Process.GetProcessesByName(processName);
                
                try
                {
                    if (remaining.Length == 0)
                    {
                        return ProcessActionResult.CreateSuccess($"Force killed all instances: {processName}");
                    }
                    else
                    {
                        return ProcessActionResult.CreatePartialSuccess($"Force kill attempted but {remaining.Length} instance(s) still running: {processName}");
                    }
                }
                finally
                {
                    // Dispose remaining process handles
                    foreach (var proc in remaining)
                    {
                        proc.Dispose();
                    }
                }
            }
            catch (Exception ex)
            {
                return ProcessActionResult.CreateFailure($"Force kill failed for {processName}: {ex.Message}", ex);
            }
        }
    }
}
using ITRecoveryTool.UI.Models;

namespace ITRecoveryTool.UI.Helpers
{
    public static class FileSystemManager
    {
        /// <summary>
        /// Klasörü silmeyi dener. Kilitli dosya varsa belirli aralıklarla tekrar dener.
        /// Optimized: Only clears read-only attributes if deletion fails first.
        /// </summary>
        public static async Task<ProcessActionResult> DeleteDirectoryWithRetryAsync(string path, int maxRetries = 3, CancellationToken cancellationToken = default)
        {
            if (!Directory.Exists(path))
                return ProcessActionResult.CreateSuccess($"Klasör zaten mevcut değil");

            for (int attempt = 1; attempt <= maxRetries; attempt++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                
                try
                {
                    Directory.Delete(path, true);
                    Logger.LogInfo($"Directory deleted successfully: {path}");
                    return ProcessActionResult.CreateSuccess($"Temizlik başarılı: {path}");
                }
                catch (UnauthorizedAccessException)
                {
                    if (attempt == maxRetries)
                        return ProcessActionResult.CreateFailure($"Erişim engellendi, silinemedi: {path} (Deneme: {attempt})");

                    Logger.LogWarning($"Access denied on attempt {attempt}, clearing read-only attributes: {path}");
                    ClearReadOnlyAttributes(path);
                    await Task.Delay(attempt * 1000, cancellationToken);
                }
                catch (IOException)
                {
                    if (attempt == maxRetries)
                        return ProcessActionResult.CreateFailure($"Dosya Kilitli, silinemedi: {path} (Deneme: {attempt})");

                    Logger.LogWarning($"File locked on attempt {attempt}: {path}");
                    await Task.Delay(attempt * 1000, cancellationToken);
                }
                catch (Exception ex)
                {
                    Logger.LogError($"Unexpected error deleting directory: {path}", ex);
                    return ProcessActionResult.CreateFailure($"Beklenmedik hata: {ex.Message}", ex);
                }
            }
            
            return ProcessActionResult.CreateFailure($"Bilinmeyen durum: {path}");
        }

        /// <summary>
        /// Clears read-only attributes from all files and directories.
        /// </summary>
        private static void ClearReadOnlyAttributes(string path)
        {
            try
            {
                var dirInfo = new DirectoryInfo(path);
                
                // Clear read-only for all files and directories in a single pass
                foreach (var info in dirInfo.EnumerateFileSystemInfos("*", SearchOption.AllDirectories))
                {
                    if ((info.Attributes & FileAttributes.ReadOnly) == FileAttributes.ReadOnly)
                    {
                        info.Attributes &= ~FileAttributes.ReadOnly;
                    }
                }
            }
            catch (Exception ex)
            {
                Logger.LogError($"Failed to clear read-only attributes: {path}", ex);
            }
        }
    }
}

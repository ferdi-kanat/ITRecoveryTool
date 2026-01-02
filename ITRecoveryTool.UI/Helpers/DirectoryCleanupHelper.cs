using ITRecoveryTool.UI.Models;
using System.Text;

namespace ITRecoveryTool.UI.Helpers
{
    /// <summary>
    /// Shared helper for directory cleanup operations across services.
    /// Eliminates duplicate cleanup code from TeamsService and OutlookService.
    /// </summary>
    public static class DirectoryCleanupHelper
    {
        /// <summary>
        /// Cleans up multiple directories with retry logic and provides detailed logging.
        /// </summary>
        /// <param name="userName">Username for building paths</param>
        /// <param name="cleanupPaths">Dictionary of directory descriptions and path suffixes</param>
        /// <param name="logResult">StringBuilder for logging results</param>
        /// <param name="cancellationToken">Cancellation token</param>
        public static async Task CleanupDirectoriesAsync(
            string userName,
            Dictionary<string, string> cleanupPaths,
            StringBuilder logResult,
            CancellationToken cancellationToken)
        {
            int successCount = 0;
            int failCount = 0;
            int skippedCount = 0;

            foreach (var cleanup in cleanupPaths)
            {
                cancellationToken.ThrowIfCancellationRequested();

                string targetPath = FileHelper.BuildPath(userName, cleanup.Value);
                logResult.AppendLine($"  ? {cleanup.Key}: {targetPath}");

                var cleanResult = await FileSystemManager.DeleteDirectoryWithRetryAsync(targetPath, 3, cancellationToken);

                switch (cleanResult.Status)
                {
                    case OperationStatus.Success:
                        logResult.AppendLine($"    ? {cleanResult.Message}");
                        successCount++;
                        break;
                    case OperationStatus.Failed:
                        logResult.AppendLine($"    ? {cleanResult.Message}");
                        failCount++;
                        break;
                    default:
                        skippedCount++;
                        break;
                }
            }

            logResult.AppendLine($"  Temizlik Özeti: {successCount} baþarýlý, {failCount} baþarýsýz, {skippedCount} atlandý");
        }

        /// <summary>
        /// Deletes specific config files by exact path.
        /// </summary>
        /// <param name="userName">Username for building paths</param>
        /// <param name="configFiles">Dictionary of config file descriptions and path suffixes</param>
        /// <param name="logResult">StringBuilder for logging results</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of files successfully deleted</returns>
        public static int DeleteConfigFiles(
            string userName,
            Dictionary<string, string> configFiles,
            StringBuilder logResult,
            CancellationToken cancellationToken)
        {
            int deletedCount = 0;

            foreach (var config in configFiles)
            {
                cancellationToken.ThrowIfCancellationRequested();

                string filePath = FileHelper.BuildPath(userName, config.Value);

                if (File.Exists(filePath))
                {
                    try
                    {
                        File.Delete(filePath);
                        logResult.AppendLine($"  ? Silindi: {config.Key}");
                        deletedCount++;
                    }
                    catch (Exception ex)
                    {
                        logResult.AppendLine($"  ? Silinemedi: {config.Key} - {ex.Message}");
                        Logger.LogError($"Failed to delete config file: {filePath}", ex);
                    }
                }
                else
                {
                    logResult.AppendLine($"  ? Bulunamadý: {config.Key}");
                }
            }

            return deletedCount;
        }

        /// <summary>
        /// Deletes config files matching wildcard patterns.
        /// </summary>
        /// <param name="userName">Username for building paths</param>
        /// <param name="basePath">Base directory path suffix</param>
        /// <param name="patterns">Array of file patterns (e.g., "*.xml", "outcmd.dat")</param>
        /// <param name="logResult">StringBuilder for logging results</param>
        /// <param name="cancellationToken">Cancellation token</param>
        /// <returns>Number of files successfully deleted</returns>
        public static int DeleteConfigFilesByPattern(
            string userName,
            string basePath,
            string[] patterns,
            StringBuilder logResult,
            CancellationToken cancellationToken)
        {
            int deletedCount = 0;
            string fullBasePath = FileHelper.BuildPath(userName, basePath);

            foreach (var pattern in patterns)
            {
                cancellationToken.ThrowIfCancellationRequested();

                try
                {
                    string fullPattern = Path.Combine(fullBasePath, pattern);
                    string directory = Path.GetDirectoryName(fullPattern) ?? fullBasePath;
                    string searchPattern = Path.GetFileName(fullPattern);

                    if (Directory.Exists(directory))
                    {
                        var files = Directory.GetFiles(directory, searchPattern);
                        foreach (var file in files)
                        {
                            try
                            {
                                File.Delete(file);
                                logResult.AppendLine($"  ? Silindi: {Path.GetFileName(file)}");
                                deletedCount++;
                            }
                            catch (Exception ex)
                            {
                                logResult.AppendLine($"  ? Silinemedi: {Path.GetFileName(file)} - {ex.Message}");
                                Logger.LogError($"Failed to delete config file: {file}", ex);
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    logResult.AppendLine($"  ? Hata: {ex.Message}");
                    Logger.LogError($"Failed to process pattern: {pattern}", ex);
                }
            }

            return deletedCount;
        }
    }
}

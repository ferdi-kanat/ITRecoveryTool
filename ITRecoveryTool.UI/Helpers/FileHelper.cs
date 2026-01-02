namespace ITRecoveryTool.UI.Helpers
{
    /// <summary>
    /// Helper for file system path operations.
    /// For file/directory deletion with retry logic, use FileSystemManager.DeleteDirectoryWithRetryAsync.
    /// </summary>
    public static class FileHelper
    {
        /// <summary>
        /// Builds a full path by combining the user profile directory with a relative path suffix.
        /// </summary>
        /// <param name="selectedUser">Username (e.g., "JohnDoe")</param>
        /// <param name="appPathSuffix">Relative path from user directory (e.g., "AppData\Local\Temp")</param>
        /// <returns>Full path (e.g., "C:\Users\JohnDoe\AppData\Local\Temp")</returns>
        public static string BuildPath(string selectedUser, string appPathSuffix)
        {
            return Path.Combine(@"C:\Users", selectedUser, appPathSuffix);
        }
    }
}


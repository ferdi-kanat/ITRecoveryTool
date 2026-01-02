using System.Diagnostics;

namespace ITRecoveryTool.UI.Helpers
{
    public static class Logger
    {
        private static readonly string LogDirectory = @"C:\ITRecoveryLogs";
        private static readonly object _lock = new object();
        private static readonly List<string> _buffer = new();
        private static readonly int BufferSize = 10;
        private static System.Threading.Timer? _flushTimer;
        private static readonly TimeSpan FlushInterval = TimeSpan.FromSeconds(5);

        static Logger()
        {
            _flushTimer = new System.Threading.Timer(_ => FlushBuffer(), null, FlushInterval, FlushInterval);
        }

        /// <summary>
        /// Mesajı hem formatlayıp dosyaya yazar hem de tarih ekler.
        /// Thread-safe implementation with buffering.
        /// </summary>
        public static void Write(string message)
        {
            try
            {
                string logLine = $"[{DateTime.Now:HH:mm:ss}] {message}";
                
                Debug.WriteLine(logLine);

                lock (_lock)
                {
                    _buffer.Add(logLine);
                    
                    if (_buffer.Count >= BufferSize)
                    {
                        FlushBufferInternal();
                    }
                }
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOGGER ERROR] Unexpected: {ex}");
            }
        }

        /// <summary>
        /// Forces immediate flush of buffered log entries to disk.
        /// </summary>
        public static void FlushBuffer()
        {
            lock (_lock)
            {
                FlushBufferInternal();
            }
        }

        private static void FlushBufferInternal()
        {
            if (_buffer.Count == 0)
                return;

            try
            {
                if (!Directory.Exists(LogDirectory))
                    Directory.CreateDirectory(LogDirectory);

                string fileName = $"Log_{DateTime.Now:yyyy-MM-dd}.txt";
                string fullPath = Path.Combine(LogDirectory, fileName);

                string content = string.Join(Environment.NewLine, _buffer) + Environment.NewLine;
                File.AppendAllText(fullPath, content);
                
                _buffer.Clear();
            }
            catch (UnauthorizedAccessException ex)
            {
                Debug.WriteLine($"[LOGGER ERROR] Access denied: {ex.Message}");
            }
            catch (IOException ex)
            {
                Debug.WriteLine($"[LOGGER ERROR] IO error: {ex.Message}");
            }
            catch (Exception ex)
            {
                Debug.WriteLine($"[LOGGER ERROR] Unexpected: {ex}");
            }
        }

        /// <summary>
        /// Hata mesajı ile exception bilgisini loglar.
        /// </summary>
        public static void LogError(string message, Exception? ex = null)
        {
            string logMessage = $"ERROR: {message}";
            if (ex != null)
            {
                logMessage += $"{Environment.NewLine}  └─ Exception: {ex.GetType().Name}: {ex.Message}";
                if (ex.InnerException != null)
                {
                    logMessage += $"{Environment.NewLine}  └─ Inner: {ex.InnerException.Message}";
                }
                logMessage += $"{Environment.NewLine}  └─ Stack: {ex.StackTrace}";
            }
            Write(logMessage);
        }

        /// <summary>
        /// Bilgi mesajı loglar.
        /// </summary>
        public static void LogInfo(string message)
        {
            Write($"INFO: {message}");
        }

        /// <summary>
        /// Uyarı mesajı loglar.
        /// </summary>
        public static void LogWarning(string message)
        {
            Write($"WARNING: {message}");
        }

        /// <summary>
        /// Log klasörünün yolunu döndürür (Arayüzde butona basınca açmak için).
        /// </summary>
        public static string GetLogFolderPath()
        {
            try
            {
                FlushBuffer();
                
                if (!Directory.Exists(LogDirectory))
                    Directory.CreateDirectory(LogDirectory);
                return LogDirectory;
            }
            catch
            {
                return Environment.GetFolderPath(Environment.SpecialFolder.Desktop);
            }
        }

        /// <summary>
        /// Cleanup method for application shutdown. Flushes remaining logs and disposes timer.
        /// </summary>
        public static void Shutdown()
        {
            _flushTimer?.Dispose();
            FlushBuffer();
        }
    }
}

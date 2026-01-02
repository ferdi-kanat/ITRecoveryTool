namespace ITRecoveryTool.UI.Models
{
    public enum OperationStatus
    {
        Success,
        PartialSuccess,
        Warning,
        Failed,
        Skipped
    }

    public class ProcessActionResult
    {
        public OperationStatus Status { get; set; }
        public required string Message { get; set; }
        public Exception? Exception { get; set; }
        public DateTime Timestamp { get; set; } = DateTime.Now;
        public string? StackTrace => Exception?.StackTrace;

        public static ProcessActionResult CreateSuccess(string message)
        {
            Helpers.Logger.LogInfo($"✓ {message}");
            return new ProcessActionResult { Status = OperationStatus.Success, Message = message };
        }

        public static ProcessActionResult CreatePartialSuccess(string message)
        {
            Helpers.Logger.LogWarning($"⚠ {message}");
            return new ProcessActionResult { Status = OperationStatus.PartialSuccess, Message = message };
        }

        public static ProcessActionResult CreateFailure(string message, Exception? ex = null)
        {
            Helpers.Logger.LogError($"✗ {message}", ex);
            return new ProcessActionResult { Status = OperationStatus.Failed, Message = message, Exception = ex };
        }

        public static ProcessActionResult CreateWarning(string message)
        {
            Helpers.Logger.LogWarning($"⚠ {message}");
            return new ProcessActionResult { Status = OperationStatus.Warning, Message = message };
        }

        public static ProcessActionResult CreateSkipped(string message)
        {
            Helpers.Logger.LogInfo($"⊘ {message}");
            return new ProcessActionResult { Status = OperationStatus.Skipped, Message = message };
        }

        public override string ToString() => $"[{Status}] {Message}";
    }
}
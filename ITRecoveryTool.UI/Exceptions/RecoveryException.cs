namespace ITRecoveryTool.UI.Exceptions
{
    public class RecoveryException : Exception
    {
        public string Operation { get; }
        public string? TargetUser { get; }

        public RecoveryException(string operation, string message, string? user = null, Exception? innerException = null)
            : base(message, innerException)
        {
            Operation = operation;
            TargetUser = user;
        }
    }

    public class ProcessKillException : RecoveryException
    {
        public int ProcessId { get; }

        public ProcessKillException(int pid, string message, Exception? innerException = null)
            : base("ProcessKill", message, null, innerException)
        {
            ProcessId = pid;
        }
    }

    public class FileOperationException : RecoveryException
    {
        public string FilePath { get; }

        public FileOperationException(string path, string message, Exception? innerException = null)
            : base("FileOperation", message, null, innerException)
        {
            FilePath = path;
        }
    }
}
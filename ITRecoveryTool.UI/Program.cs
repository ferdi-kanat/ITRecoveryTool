namespace ITRecoveryTool.UI
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // ? Catch all unhandled exceptions
            Application.ThreadException += Application_ThreadException;
            AppDomain.CurrentDomain.UnhandledException += CurrentDomain_UnhandledException;

            try
            {
                // To customize application configuration such as set high DPI settings or default font,
                // see https://aka.ms/applicationconfiguration.
                ApplicationConfiguration.Initialize();
                Helpers.Logger.LogInfo("Application started");
                Application.Run(new MainForm());
            }
            catch (Exception ex)
            {
                Helpers.Logger.LogError("Fatal application error", ex);
                MessageBox.Show(
                    $"Kritik bir hata oluþtu:{Environment.NewLine}{ex.Message}{Environment.NewLine}{Environment.NewLine}" +
                    $"Detaylar için log dosyasýna bakýnýz: {Helpers.Logger.GetLogFolderPath()}",
                    "Kritik Hata",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                Helpers.Logger.LogInfo("Application shutting down");
                Helpers.Logger.Shutdown();
            }
        }

        private static void Application_ThreadException(object sender, System.Threading.ThreadExceptionEventArgs e)
        {
            Helpers.Logger.LogError("Unhandled UI thread exception", e.Exception);
            MessageBox.Show(
                $"Beklenmeyen bir hata oluþtu:{Environment.NewLine}{e.Exception.Message}{Environment.NewLine}{Environment.NewLine}" +
                $"Log: {Helpers.Logger.GetLogFolderPath()}",
                "Hata",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }

        private static void CurrentDomain_UnhandledException(object sender, UnhandledExceptionEventArgs e)
        {
            if (e.ExceptionObject is Exception ex)
            {
                Helpers.Logger.LogError("Unhandled AppDomain exception", ex);
            }
            else
            {
                Helpers.Logger.LogError($"Unhandled non-exception object: {e.ExceptionObject}");
            }
        }
    }
}
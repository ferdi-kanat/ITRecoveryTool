namespace ITRecoveryTool.UI.Helpers
{
    public static class UserHelper
    {
        public static List<string> GetActiveUsers()
        {
            string usersRoot = @"C:\Users";
            string[] excludeList = { "Public", "Default", "Default User", "All Users", "desktop.ini"};
            try
            {
                if (!Directory.Exists(usersRoot)) return new List<string>();

                return Directory.GetDirectories(usersRoot)
                    .Select(Path.GetFileName)
                    .Where(dir => !string.IsNullOrEmpty(dir) && !excludeList.Contains(dir, StringComparer.OrdinalIgnoreCase))
                    .ToList();
            }
            catch (Exception)
            {
                return new List<string>();
            }
        }

    }
}

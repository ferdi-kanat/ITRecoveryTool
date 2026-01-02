using System.Security.Principal;

namespace ITRecoveryTool.UI.Helpers
{
    public static class AdminHelper
    {
        /// <summary>
        /// Uygulamanın yönetici (Administrator) yetkileriyle çalışıp çalışmadığını kontrol eder.
        /// </summary>
        /// <returns>Yönetici ise true, değilse false döner.</returns>
        public static bool IsRunningAsAdmin()
        {
            using (WindowsIdentity identity = WindowsIdentity.GetCurrent())
            {
                WindowsPrincipal principal = new WindowsPrincipal(identity);
                return principal.IsInRole(WindowsBuiltInRole.Administrator);
            }
        }
    }
}
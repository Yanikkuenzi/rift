using System;
using System.Runtime.InteropServices;

namespace Rift
{
    public static class Program
    {

         [DllImport("user32.dll")]
         private static extern bool SetProcessDPIAware();


        [STAThread]
        static void Main()
        {
            SetProcessDPIAware();
            using var game = new Rift();
            game.Run();
        }
    }
}

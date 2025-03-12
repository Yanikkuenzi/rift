using System;

namespace Rift
{
    public static class Program
    {
        [STAThread]
        static void Main()
        {
            using var game = new Rift();
            game.Run();
        }
    }
}

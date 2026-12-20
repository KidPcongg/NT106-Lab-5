using System;
using System.Windows.Forms;
using Bai5.Backend;
using Bai5.Forms;

namespace Bai5
{
    internal static class Program
    {
        [STAThread]
        static void Main(string[] args)
        {
            if (args.Length > 0 && args[0] == "--test-server")
            {
                int port = 5000;
                if (args.Length > 1 && int.TryParse(args[1], out int p)) port = p;

                var server = new RestApiServer(port);
                server.RequestLogged += (method, path, status, ip) =>
                {
                    Console.WriteLine($"[API] {method} {path} -> {status} ({ip})");
                };
                server.Start();
                Console.WriteLine("SERVER_STARTED");
                Console.ReadLine();
                server.Stop();
                return;
            }

            Application.SetHighDpiMode(HighDpiMode.SystemAware);
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainLauncherForm());
        }
    }
}

using System.Windows;
using System.IO;

namespace LibraryMaterialApp
{
    public partial class App : Application
    {
        public App()
        {
            this.DispatcherUnhandledException += (s, e) =>
            {
                File.WriteAllText("crash.log", e.Exception.ToString() + "\nInner:\n" + e.Exception.InnerException?.ToString());
                e.Handled = true;
                this.Shutdown();
            };
        }
    }
}
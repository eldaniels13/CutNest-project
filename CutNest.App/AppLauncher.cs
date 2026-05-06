using System.Runtime.InteropServices;

namespace CutNest.App
{
    internal static class AppLauncher
    {
        [DllImport("kernel32.dll", SetLastError = true)]
        private static extern bool AllocConsole();

        [STAThread]

        // this file host the same WinForms UI (CutNestForm) as in CutNest project without AutoCAD
        // standalone entry point / exe // NO business logic here
        static void Main() 
        {
#if DEBUG // Attach a console window in debug mode so we can print boot diagnostics or logs or errors or anything needed
            try
            {
                AllocConsole();
                Console.OutputEncoding = System.Text.Encoding.UTF8;
                Console.WriteLine($"[BOOT] {DateTime.Now:HH:mm:ss.fff} Console attached.");
            }
            catch
            {
                // Ignore console allocation errors 
            }
#endif
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new CutNest.WinFormsUI.CutNestForm()); // Launch the CutNestForm directly
        }
    }
}
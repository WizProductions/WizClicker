using System;
using System.Runtime.InteropServices;
using System.Windows.Forms;

namespace WizClicker
{
    internal static class Program
    {
        [DllImport("shell32.dll")]
        static extern int SetCurrentProcessExplicitAppUserModelID(
            [MarshalAs(UnmanagedType.LPWStr)] string appID);
        
        /// <summary>
        /// Point d'entrée principal de l'application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // Fix needed because when user run this app with a shortcut, windows only uses the app icon, and it cannot be changed in runtime.
            SetCurrentProcessExplicitAppUserModelID("WizProductions.WizClicker.Runtime.Window");
            
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new MainForm());
        }
    }
}

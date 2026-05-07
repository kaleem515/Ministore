using App.WindowsApp.Forms;
using static System.Collections.Immutable.ImmutableArray<T>;
using static System.Collections.Immutable.ImmutableHashSet<T>;
using static System.Collections.Immutable.ImmutableSortedDictionary<TKey, TValue>;
using static System.Windows.Forms.Design.AxImporter;
namespace App.WindowsApp
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new MainForm());
        }
    }

    
}
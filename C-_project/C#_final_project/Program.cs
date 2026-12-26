using System;
using System.IO;
using System.Windows.Forms;

namespace C__final_project
{
    internal static class Program
    {
        /// <summary>
        /// The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            CrmStore store;
            try
            {
                store = new CrmStore(Path.Combine(Application.StartupPath, "Data"));
            }
            catch (Exception ex) when (ex is IOException || ex is UnauthorizedAccessException || ex is FormatException)
            {
                MessageBox.Show(
                    "تعذر قراءة ملفات البيانات في مجلد Data." + Environment.NewLine + ex.Message,
                    "CRM", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // The main form closes with SwitchEmployee set when another employee wants to log in.
            bool showLogin = true;
            while (showLogin)
            {
                Employee employee;
                using (LoginForm login = new LoginForm(store))
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        return;
                    }
                    employee = login.Employee;
                }

                using (Form1 main = new Form1(store, employee))
                {
                    Application.Run(main);
                    showLogin = main.SwitchEmployee;
                }
            }
        }
    }
}

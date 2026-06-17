using System;
using System.Windows.Forms;
using MovieCatalog.Data;
using MovieCatalog.Forms;

namespace MovieCatalog
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            try
            {
                DataStore.SeedDatabase();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Ошибка подключения к БД: {ex.Message}");
                return;
            }

            Application.Run(new LoginForm());  // ← Теперь должно работать
        }
    }
}
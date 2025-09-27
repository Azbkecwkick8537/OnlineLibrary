using System.Windows;
using OnlineLibrary.Services;

namespace OnlineLibrary
{
    public partial class App : Application
    {
        protected override void OnStartup(StartupEventArgs e)
        {
            base.OnStartup(e);

            // Сбрасываем базу и создаём тестовые данные
            DatabaseInitializer.ResetDatabase();

            // Открываем окно логина
            LoginWindow login = new LoginWindow();
            login.Show();
        }
    }
}

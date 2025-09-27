using System.Windows;
using System.Windows.Controls;
using OnlineLibrary.Pages;
using OnlineLibrary.Services;

namespace OnlineLibrary
{
    public partial class MainWindow : Window
    {
        private ProfilePage profilePage;

        public MainWindow()
        {
            InitializeComponent();

            if (UserService.CurrentUser == null || !UserService.CurrentUser.IsAdmin)
            {
                AdminButton.Visibility = Visibility.Collapsed;
            }

            // По умолчанию открываем каталог
            MainFrame.Navigate(new CatalogPage(MainFrame));

            // Создаём экземпляр ProfilePage
            profilePage = new ProfilePage();
        }

        private void Catalog_Click(object sender, RoutedEventArgs e)
        {
            MainFrame.Navigate(new CatalogPage(MainFrame));
        }

        private void Profile_Click(object sender, RoutedEventArgs e)
        {
            profilePage.LoadProfile(); // обновляем данные профиля
            MainFrame.Navigate(profilePage);
        }

        private void Favorites_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show("Избранное пока не реализовано");
        }

        private void Logout_Click(object sender, RoutedEventArgs e)
        {
            // возвращаемся на окно логина
            LoginWindow login = new LoginWindow();
            login.Show();
            this.Close();
        }
        private void Admin_Click(object sender, RoutedEventArgs e)
        {
            if (UserService.CurrentUser != null && UserService.CurrentUser.IsAdmin)
            {
                MainFrame.Navigate(new AdminPage());
            }
            else
            {
                MessageBox.Show("Доступ запрещён. Вы не администратор.");
            }
        }


    }
}

using OnlineLibrary.Services;
using System.Windows;
using System.Windows.Controls;

namespace OnlineLibrary.Pages
{
    public partial class ProfilePage : Page
    {
        public ProfilePage()
        {
            InitializeComponent();
            LoadProfile();
        }

        public void LoadProfile()
        {
            var user = UserService.CurrentUser;
            if (user != null)
            {
                txtUserName.Text = user.Username;
                txtUserEmail.Text = user.Email;
                txtTotalBooks.Text = user.TotalBooks.ToString();
                txtReadBooks.Text = user.ReadBooks.ToString();
                txtInProgressBooks.Text = user.InProgressBooks.ToString();
                icFavoriteBooks.ItemsSource = user.FavoriteBooks;
            }
        }

        private void EditProfile_Click(object sender, RoutedEventArgs e)
        {
            if (UserService.CurrentUser == null) return;

            // Окно редактирования профиля
            ProfileEditorWindow editor = new ProfileEditorWindow(UserService.CurrentUser);
            if (editor.ShowDialog() == true)
            {
                // Обновляем данные на странице
                LoadProfile();
            }
        }

        private void ChangePassword_Click(object sender, RoutedEventArgs e)
        {
            if (UserService.CurrentUser == null) return;

            // Окно смены пароля
            ChangePasswordWindow window = new ChangePasswordWindow(UserService.CurrentUser);
            window.ShowDialog();
        }



        public void RefreshStats()
        {
            LoadProfile();
        }
    }
}

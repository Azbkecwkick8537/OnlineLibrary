using System.Windows;
using OnlineLibrary.Models;
using OnlineLibrary.Services;

namespace OnlineLibrary
{
    public partial class ChangePasswordWindow : Window
    {
        private User user;

        public ChangePasswordWindow(User user)
        {
            InitializeComponent();
            this.user = user;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string newPassword = NewPasswordBox.Password;

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                MessageBox.Show("Пароль не может быть пустым");
                return;
            }

            user.Password = newPassword;
            UserService.UpdateUser(user);

            MessageBox.Show("Пароль успешно изменён!");
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.Close();
        }
    }
}

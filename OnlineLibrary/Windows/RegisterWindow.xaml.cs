using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OnlineLibrary.Services;

namespace OnlineLibrary
{
    public partial class RegisterWindow : Window
    {
        public RegisterWindow()
        {
            InitializeComponent();
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb.Text == "Email" || tb.Text == "Имя")
            {
                tb.Text = "";
                tb.Foreground = Brushes.Black;
            }
        }

        private void TextBox_LostFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (string.IsNullOrWhiteSpace(tb.Text))
            {
                if (tb.Name == "EmailBox")
                    tb.Text = "Email";
                else if (tb.Name == "UsernameBox")
                    tb.Text = "Имя";
                tb.Foreground = Brushes.Gray;
            }
        }

        private void Register_Click(object sender, RoutedEventArgs e)
        {
            string username = UsernameBox.Text;
            string email = EmailBox.Text;
            string password = PasswordBox.Password;

            if (username == "Имя") username = "";
            if (email == "Email") email = "";

            bool success = UserService.Register(username, email, password);
            if (success)
            {
                MessageBox.Show("Регистрация прошла успешно!", "Успех", MessageBoxButton.OK, MessageBoxImage.Information);
                this.Close();
            }
            else
            {
                MessageBox.Show("Пользователь с таким email уже существует.", "Ошибка", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

    }
}

using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using OnlineLibrary.Services;

namespace OnlineLibrary
{
    public partial class LoginWindow : Window
    {
        public LoginWindow()
        {
            InitializeComponent();
        }

        private void TextBox_GotFocus(object sender, RoutedEventArgs e)
        {
            TextBox tb = sender as TextBox;
            if (tb.Text == "Email")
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
                tb.Text = "Email";
                tb.Foreground = Brushes.Gray;
            }
        }

        private void Login_Click(object sender, RoutedEventArgs e)
        {
            string email = EmailBox.Text;
            string password = PasswordBox.Password;

            bool success = UserService.Login(email, password);
            if (success)
            {
                MainWindow main = new MainWindow();

                // Меняем главное окно на MainWindow
                Application.Current.MainWindow = main;
                main.Show();

                this.Close();
            }
            else
            {
                MessageBox.Show("Неверный email или пароль");
            }
        }

        private void GoToRegister_Click(object sender, RoutedEventArgs e)
        {
            RegisterWindow register = new RegisterWindow();
            register.ShowDialog();
        }
    }
}

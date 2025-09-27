using System.Windows;
using OnlineLibrary.Models;
using OnlineLibrary.Services;

namespace OnlineLibrary
{
    public partial class ProfileEditorWindow : Window
    {
        private User user;

        public ProfileEditorWindow(User user)
        {
            InitializeComponent();
            this.user = user;

            UsernameBox.Text = user.Username;
            EmailBox.Text = user.Email;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            user.Username = UsernameBox.Text;
            user.Email = EmailBox.Text;

            UserService.UpdateUser(user);

            this.DialogResult = true;
            this.Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            this.DialogResult = false;
            this.Close();
        }
    }
}

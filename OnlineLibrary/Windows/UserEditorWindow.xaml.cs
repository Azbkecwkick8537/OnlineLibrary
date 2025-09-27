using System.Windows;
using OnlineLibrary.Data;
using OnlineLibrary.Models;

namespace OnlineLibrary.Admin
{
    public partial class UserEditorWindow : Window
    {
        private User user;

        public UserEditorWindow(User user = null)
        {
            InitializeComponent();
            this.user = user;

            if (user != null)
            {
                UsernameBox.Text = user.Username;
                EmailBox.Text = user.Email;
                PasswordBox.Password = user.Password;
                IsAdminCheck.IsChecked = user.IsAdmin;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new LibraryContext())
            {
                if (user == null)
                {
                    user = new User();
                    db.Users.Add(user);
                }
                else
                {
                    db.Users.Attach(user);
                }

                user.Username = UsernameBox.Text;
                user.Email = EmailBox.Text;
                user.Password = PasswordBox.Password;
                user.IsAdmin = IsAdminCheck.IsChecked ?? false;

                db.SaveChanges();
            }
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

using System.Linq;
using System.Windows;
using System.Windows.Controls;
using OnlineLibrary.Admin;
using OnlineLibrary.Data;
using OnlineLibrary.Models;

namespace OnlineLibrary.Pages
{
    public partial class AdminPage : Page
    {
        public AdminPage()
        {
            InitializeComponent();
            LoadUsers();
            LoadBooks();
        }

        // ----------------- Пользователи -----------------
        private void LoadUsers()
        {
            using (var db = new LibraryContext())
            {
                UsersListView.ItemsSource = db.Users.ToList();
            }
        }

        private void AddUser_Click(object sender, RoutedEventArgs e)
        {
            UserEditorWindow editor = new UserEditorWindow();
            if (editor.ShowDialog() == true)
            {
                LoadUsers();
            }
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            if (UsersListView.SelectedItem is User user)
            {
                UserEditorWindow editor = new UserEditorWindow(user);
                if (editor.ShowDialog() == true)
                {
                    LoadUsers();
                }
            }
        }

        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            if (UsersListView.SelectedItem is User user)
            {
                if (MessageBox.Show($"Удалить пользователя {user.Username}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (var db = new LibraryContext())
                    {
                        db.Users.Remove(user);
                        db.SaveChanges();
                    }
                    LoadUsers();
                }
            }
        }

        // ----------------- Книги -----------------
        private void LoadBooks()
        {
            using (var db = new LibraryContext())
            {
                BooksListView.ItemsSource = db.Books.ToList();
            }
        }

        private void AddBook_Click(object sender, RoutedEventArgs e)
        {
            BookEditorWindow editor = new BookEditorWindow();
            if (editor.ShowDialog() == true)
            {
                LoadBooks();
            }
        }

        private void EditBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksListView.SelectedItem is Book book)
            {
                BookEditorWindow editor = new BookEditorWindow(book);
                if (editor.ShowDialog() == true)
                {
                    LoadBooks();
                }
            }
        }

        private void DeleteBook_Click(object sender, RoutedEventArgs e)
        {
            if (BooksListView.SelectedItem is Book book)
            {
                if (MessageBox.Show($"Удалить книгу {book.Title}?", "Подтверждение", MessageBoxButton.YesNo) == MessageBoxResult.Yes)
                {
                    using (var db = new LibraryContext())
                    {
                        db.Books.Remove(book);
                        db.SaveChanges();
                    }
                    LoadBooks();
                }
            }
        }
    }
}

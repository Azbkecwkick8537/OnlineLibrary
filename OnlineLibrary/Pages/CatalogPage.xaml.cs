using OnlineLibrary.Models;
using OnlineLibrary.Services;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;

namespace OnlineLibrary.Pages
{
    public partial class CatalogPage : Page
    {
        private Frame MainFrame;

        public CatalogPage(Frame mainFrame)
        {
            InitializeComponent();
            MainFrame = mainFrame;
            LoadBooks();
        }

        private void LoadBooks()
        {
            List<Book> books = BookService.GetAllBooks();
            BooksList.ItemsSource = books;
        }

        private void More_Click(object sender, RoutedEventArgs e)
        {
            var button = sender as Button;
            if (button == null) return;

            var book = button.DataContext as Book;
            if (book == null) return;

            // Навигация на страницу книги
            MainFrame.Navigate(new BookDetailPage(book));
        }
    }
}

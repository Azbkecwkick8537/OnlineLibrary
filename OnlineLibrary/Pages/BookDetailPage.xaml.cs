using System.Windows;
using System.Windows.Controls;
using OnlineLibrary.Models;
using OnlineLibrary.Services;

namespace OnlineLibrary.Pages
{
    public partial class BookDetailPage : Page
    {
        private Book CurrentBook;

        public BookDetailPage(Book book)
        {
            InitializeComponent();
            CurrentBook = book;

            txtTitle.Text = book.Title;
            txtAuthor.Text = $"Автор: {book.Author}";
            txtFullDescription.Text = book.FullDescription;

            try
            {
                imgCover.Source = new System.Windows.Media.Imaging.BitmapImage(new System.Uri(book.Cover, System.UriKind.RelativeOrAbsolute));
            }
            catch { }
        }

        private void StartReading_Click(object sender, RoutedEventArgs e)
        {
            var user = UserService.CurrentUser;
            if (user != null)
            {
                user.InProgressBooks++;
                user.TotalBooks++;
                UserService.UpdateUser(user);
                MessageBox.Show($"Вы начали читать: {CurrentBook.Title}");
            }
        }

        private void FinishedReading_Click(object sender, RoutedEventArgs e)
        {
            var user = UserService.CurrentUser;
            if (user != null)
            {
                user.ReadBooks++;
                user.TotalBooks++;
                UserService.UpdateUser(user);
                MessageBox.Show($"Вы прочитали: {CurrentBook.Title}");
            }
        }

        private void Download_Click(object sender, RoutedEventArgs e)
        {
            MessageBox.Show($"Скачивание книги: {CurrentBook.Title}");
        }
    }
}

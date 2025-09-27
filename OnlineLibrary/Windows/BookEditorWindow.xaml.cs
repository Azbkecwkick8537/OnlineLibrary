using System.Windows;
using OnlineLibrary.Data;
using OnlineLibrary.Models;

namespace OnlineLibrary.Admin
{
    public partial class BookEditorWindow : Window
    {
        private Book book;

        public BookEditorWindow(Book book = null)
        {
            InitializeComponent();
            this.book = book;

            if (book != null)
            {
                TitleBox.Text = book.Title;
                AuthorBox.Text = book.Author;
                DescriptionBox.Text = book.Description;
                FullDescriptionBox.Text = book.FullDescription;
                CoverBox.Text = book.Cover;
                FilePathBox.Text = book.FilePath;
            }
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            using (var db = new LibraryContext())
            {
                if (book == null)
                {
                    book = new Book();
                    db.Books.Add(book);
                }
                else
                {
                    db.Books.Attach(book);
                }

                book.Title = TitleBox.Text;
                book.Author = AuthorBox.Text;
                book.Description = DescriptionBox.Text;
                book.FullDescription = FullDescriptionBox.Text;
                book.Cover = CoverBox.Text;
                book.FilePath = FilePathBox.Text;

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

using OnlineLibrary.Data;
using OnlineLibrary.Models;
using System.Collections.Generic;
using System.Linq;

namespace OnlineLibrary.Services
{
    public static class BookService
    {
        public static List<Book> GetAllBooks()
        {
            using (var db = new LibraryContext())
            {
                return db.Books.ToList();
            }
        }

        public static void AddBook(Book book)
        {
            using (var db = new LibraryContext())
            {
                db.Books.Add(book);
                db.SaveChanges();
            }
        }
    }
}

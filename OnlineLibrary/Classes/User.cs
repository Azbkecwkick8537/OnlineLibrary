using System.Collections.Generic;

namespace OnlineLibrary.Models
{
    public class User
    {
        public int Id { get; set; } 
        public string Username { get; set; }
        public string Email { get; set; }
        public string Password { get; set; }
        public bool IsAdmin { get; set; } = false;


        // Статистика
        public int TotalBooks { get; set; } = 0;
        public int ReadBooks { get; set; } = 0;
        public int InProgressBooks { get; set; } = 0;

        public virtual List<Book> FavoriteBooks { get; set; } = new List<Book>();

    } 

}

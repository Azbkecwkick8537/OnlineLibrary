using OnlineLibrary.Data;
using OnlineLibrary.Models;
using System.Linq;
using System.Windows;

namespace OnlineLibrary.Services
{
    public static class UserService
    {
        public static User CurrentUser { get; private set; }

        public static bool Register(string username, string email, string password)
        {
            using (var db = new LibraryContext())
            {
                if (db.Users.Any(u => u.Email == email)) return false;

                var user = new User { Username = username, Email = email, Password = password };
                db.Users.Add(user);
                db.SaveChanges();
                return true;
            }
        }

        public static bool Login(string email, string password)
        {
            try
            {
                using (var db = new LibraryContext())
                {
                    var user = db.Users.FirstOrDefault(u => u.Email == email && u.Password == password);
                    if (user != null)
                    {
                        CurrentUser = user;
                        return true;
                    }
                }
                return false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при подключении к базе: " + ex.Message);
                return false;
            }
        }

        public static void UpdateUser(User user)
        {
            using (var db = new LibraryContext())
            {
                db.Users.Update(user);
                db.SaveChanges();
            }
        }

        public static void EnsureAdminExists()
        {
            try
            {
                using (var db = new LibraryContext())
                {
                    if (!db.Users.Any())
                    {
                        db.Users.Add(new User
                        {
                            Username = "Admin",
                            Email = "admin@mail.com",
                            Password = "123",
                            IsAdmin = true
                        });
                        db.SaveChanges();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Ошибка при инициализации администратора: " + ex.Message);
            }
        }

    }
}

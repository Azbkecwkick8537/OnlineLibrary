using OnlineLibrary.Data;
using OnlineLibrary.Models;
using System.Collections.Generic;
using System.Linq;
using System.Windows;

namespace OnlineLibrary.Services
{
    public static class DatabaseInitializer
    {
        public static void ResetDatabase()
        {
            try
            {
                using (var db = new LibraryContext())
                {
                    // Удаляем все данные
                    db.Books.RemoveRange(db.Books);
                    db.Users.RemoveRange(db.Users);
                    db.SaveChanges();

                    // Создаём администратора
                    var admin = new User
                    {
                        Username = "Admin",
                        Email = "admin@mail.com",
                        Password = "123",
                        IsAdmin = true
                    };
                    db.Users.Add(admin);

                    // Создаём тестовые книги
                    var books = new List<Book>
                    {
                        new Book
                        {
                            Title = "Война и мир",
                            Author = "Лев Толстой",
                            Cover = "C:\\Users\\Даниил\\source\\repos\\OnlineLibrary\\OnlineLibrary\\Images\\war_and_peace.jpg",
                            Description = "Исторический роман о войне 1812 года.",
                            FullDescription = "Подробное описание романа «Война и мир»...",
                            FilePath = ""
                        },
                        new Book
                        {
                            Title = "Преступление и наказание",
                            Author = "Ф.М. Достоевский",
                            Cover = "C:\\Users\\Даниил\\source\\repos\\OnlineLibrary\\OnlineLibrary\\Images\\crime_and_punishment.jpg",
                            Description = "История о моральных терзаниях студента Раскольникова.",
                            FullDescription = "Подробное описание романа «Преступление и наказание»...",
                            FilePath = ""
                        },
                        new Book
                        {
                            Title = "Мастер и Маргарита",
                            Author = "М.А. Булгаков",
                            Cover = "C:\\Users\\Даниил\\source\\repos\\OnlineLibrary\\OnlineLibrary\\Images\\master_and_margarita.jpg",
                            Description = "Мистика и философия в Москве 1930-х.",
                            FullDescription = "Подробное описание романа «Мастер и Маргарита»...",
                            FilePath = ""
                        },
                        new Book
                        {
                            Title = "Анна Каренина",
                            Author = "Лев Толстой",
                            Cover = "C:\\Users\\Даниил\\source\\repos\\OnlineLibrary\\OnlineLibrary\\Images\\anna_karenina.jpg",
                            Description = "Трагическая история любви и семьи.",
                            FullDescription = "Подробное описание романа «Анна Каренина»...",
                            FilePath = ""
                        },
                        new Book
                        {
                            Title = "Идиот",
                            Author = "Ф.М. Достоевский",
                            Cover = "C:\\Users\\Даниил\\source\\repos\\OnlineLibrary\\OnlineLibrary\\Images\\idiot.jpg",
                            Description = "Роман о наивном и благородном князе Мышкине.",
                            FullDescription = "Подробное описание романа «Идиот»...",
                            FilePath = ""
                        },
                        new Book
                        {
                            Title = "Собачье сердце",
                            Author = "М.А. Булгаков",
                            Cover = "C:\\Users\\Даниил\\source\\repos\\OnlineLibrary\\OnlineLibrary\\Images\\heart_of_a_dog.jpg",
                            Description = "Сатирическая повесть о научном эксперименте.",
                            FullDescription = "Подробное описание повести «Собачье сердце»...",
                            FilePath = ""
                        },
                        new Book
                        {
                            Title = "Тихий Дон",
                            Author = "М.А. Шолохов",
                            Cover = "C:\\Users\\Даниил\\source\\repos\\OnlineLibrary\\OnlineLibrary\\Images\\quiet_don.jpg",
                            Description = "Эпопея о жизни казаков в годы Первой мировой и Гражданской войн.",
                            FullDescription = "Подробное описание романа «Тихий Дон»...",
                            FilePath = ""
                        },
                        new Book
                        {
                            Title = "Доктор Живаго",
                            Author = "Б.Л. Пастернак",
                            Cover = "C:\\Users\\Даниил\\source\\repos\\OnlineLibrary\\OnlineLibrary\\Images\\doctor_zhivago.jpg",
                            Description = "Роман о любви и судьбе на фоне революции.",
                            FullDescription = "Подробное описание романа «Доктор Живаго»...",
                            FilePath = ""
                        },
                        new Book
                        {
                            Title = "451 градус по Фаренгейту",
                            Author = "Рэй Брэдбери",
                            Cover = "C:\\Users\\Даниил\\source\\repos\\OnlineLibrary\\OnlineLibrary\\Images\\fahrenheit_451.jpg",
                            Description = "Антиутопия о запрете книг и цензуре.",
                            FullDescription = "Подробное описание романа «451 градус по Фаренгейту»...",
                            FilePath = ""
                        },
                        new Book
                        {
                            Title = "Хождение по мукам",
                            Author = "А.Н. Толстой",
                            Cover = "C:\\Users\\Даниил\\source\\repos\\OnlineLibrary\\OnlineLibrary\\Images\\walk_through_torments.jpg",
                            Description = "Роман о судьбах семьи на фоне революционных событий.",
                            FullDescription = "Подробное описание романа «Хождение по мукам»...",
                            FilePath = ""
                        }
                        
                    };

                    db.Books.AddRange(books);
                    db.SaveChanges();

                    MessageBox.Show("База успешно сброшена и заполнена тестовыми данными.");
                }
            }
            catch (System.Exception ex)
            {
                MessageBox.Show("Ошибка при сбросе базы: " + ex.Message);
            }
        }
    }
}

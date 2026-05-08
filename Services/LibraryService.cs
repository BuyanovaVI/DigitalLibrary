using DigitalLibrary.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DigitalLibrary.Services
{
    public class LibraryService
    {
        private List<Book> _books = new();
        private int _nextReviewId = 100;
        private List<int> _favorites = new();

        public LibraryService()
        {
            SeedData();
        }

        private void SeedData()
        {
            var random = new Random();

            _books = new List<Book>
            {
                // 1. Мастер и Маргарита
                new Book
                {
                    Id = 1,
                    Title = "Мастер и Маргарита",
                    Author = "Михаил Булгаков",
                    Description = "Роман, в котором переплетаются две сюжетные линии: любовь Мастера и Маргариты и визит Воланда в Москву.",
                    CoverUrl = "/images/master_and_margarita.jpg",
                    PdfUrl = "/books/master_and_margarita.pdf",
                    Year = 1967,
                    Genre = "Классика",
                    Views = random.Next(100, 5000),
                    IsNew = false,
                    Quotes = new List<string>
                    {
                        "Никогда ничего не просите! Никогда и ничего, и в особенности у тех, кто сильнее вас. Сами предложат и сами всё дадут!",
                        "Рукописи не горят.",
                        "Злые языки могут наделать бед гораздо больше, чем злые руки."
                    },
                    Reviews = new List<Review>
                    {
                        new Review { Id = _nextReviewId++, BookId = 1, UserName = "Анна", Rating = 5, Comment = "Шедевр!", Date = DateTime.Now.AddDays(-30) },
                        new Review { Id = _nextReviewId++, BookId = 1, UserName = "Михаил", Rating = 4, Comment = "Отличная книга!", Date = DateTime.Now.AddDays(-15) }
                    }
                },
                // 2. Преступление и наказание
                new Book
                {
                    Id = 2,
                    Title = "Преступление и наказание",
                    Author = "Фёдор Достоевский",
                    Description = "Раскольников решает убить старуху-процентщицу, чтобы проверить свою теорию.",
                    CoverUrl = "/images/crime_and_punishment.jpg",
                    PdfUrl = "/books/crime_and_punishment.pdf",
                    Year = 1866,
                    Genre = "Роман",
                    Views = random.Next(100, 5000),
                    IsNew = false,
                    Quotes = new List<string>
                    {
                        "Тварь ли я дрожащая или право имею?",
                        "Страдание и боль — это всегда обязательно для широкого сознания и глубокого сердца."
                    },
                    Reviews = new List<Review>
                    {
                        new Review { Id = _nextReviewId++, BookId = 2, UserName = "Дмитрий", Rating = 5, Comment = "Гениально!", Date = DateTime.Now.AddDays(-20) }
                    }
                },
                // 3. 1984
                new Book
                {
                    Id = 3,
                    Title = "1984",
                    Author = "Джордж Оруэлл",
                    Description = "Роман-антиутопия о тоталитарном режиме.",
                    CoverUrl = "/images/1984.jpg",
                    PdfUrl = "/books/1984.pdf",
                    Year = 1949,
                    Genre = "Антиутопия",
                    Views = random.Next(100, 5000),
                    IsNew = false,
                    Quotes = new List<string>
                    {
                        "Большой Брат следит за тобой.",
                        "Свобода — это возможность сказать, что дважды два — четыре."
                    },
                    Reviews = new List<Review>
                    {
                        new Review { Id = _nextReviewId++, BookId = 3, UserName = "Алексей", Rating = 5, Comment = "Страшно актуально!", Date = DateTime.Now.AddDays(-25) }
                    }
                },
                // 4. Война и мир
                new Book
                {
                    Id = 4,
                    Title = "Война и мир",
                    Author = "Лев Толстой",
                    Description = "Масштабная эпопея о жизни русского общества.",
                    CoverUrl = "/images/war_and_peace.jpg",
                    PdfUrl = "/books/war_and_peace.pdf",
                    Year = 1869,
                    Genre = "Эпопея",
                    Views = random.Next(100, 5000),
                    IsNew = false,
                    Quotes = new List<string>
                    {
                        "Надо жить, надо любить, надо верить.",
                        "Нет величия там, где нет простоты, добра и правды."
                    },
                    Reviews = new List<Review>
                    {
                        new Review { Id = _nextReviewId++, BookId = 4, UserName = "Сергей", Rating = 5, Comment = "Гениально!", Date = DateTime.Now.AddDays(-12) }
                    }
                },
                // 5. Гарри Поттер
                new Book
                {
                    Id = 5,
                    Title = "Гарри Поттер и философский камень",
                    Author = "Джоан Роулинг",
                    Description = "Первый роман о юном волшебнике.",
                    CoverUrl = "/images/harry_potter.jpg",
                    PdfUrl = "/books/harry_potter_1.pdf",
                    Year = 1997,
                    Genre = "Фэнтези",
                    Views = random.Next(100, 5000),
                    IsNew = false,
                    Quotes = new List<string>
                    {
                        "Счастье можно найти даже в самые темные времена, если не забывать включать свет.",
                        "Не жалей мертвых, Гарри. Жалей живых."
                    },
                    Reviews = new List<Review>
                    {
                        new Review { Id = _nextReviewId++, BookId = 5, UserName = "София", Rating = 5, Comment = "Моё детство!", Date = DateTime.Now.AddDays(-18) }
                    }
                },
                // 6. Три товарища (ВОССТАНОВЛЕНА)
                new Book
                {
                    Id = 6,
                    Title = "Три товарища",
                    Author = "Эрих Мария Ремарк",
                    Description = "Роман о дружбе, любви и жизни в Германии между мировыми войнами.",
                    CoverUrl = "/images/three_comrades.jpg",
                    PdfUrl = "/books/three_comrades.pdf",
                    Year = 1936,
                    Genre = "Роман",
                    Views = random.Next(100, 5000),
                    IsNew = false,
                    Quotes = new List<string>
                    {
                        "Только глупый человек пытается быть сильным. Умный признает свою слабость.",
                        "Женщина не должна говорить мужчине, что она его любит. Пусть об этом говорят её сияющие, счастливые глаза."
                    },
                    Reviews = new List<Review>
                    {
                        new Review { Id = _nextReviewId++, BookId = 6, UserName = "Максим", Rating = 5, Comment = "Очень трогательная история!", Date = DateTime.Now.AddDays(-14) }
                    }
                },
                // 7. Убить пересмешника (ВОССТАНОВЛЕНА)
                new Book
                {
                    Id = 7,
                    Title = "Убить пересмешника",
                    Author = "Харпер Ли",
                    Description = "Роман о расовой несправедливости в американском Юге глазами маленькой девочки.",
                    CoverUrl = "/images/to_kill_a_mockingbird.jpg",
                    PdfUrl = "/books/to_kill_a_mockingbird.pdf",
                    Year = 1960,
                    Genre = "Классика",
                    Views = random.Next(100, 5000),
                    IsNew = false,
                    Quotes = new List<string>
                    {
                        "Никогда не понимай человека полностью, пока не встанешь на его место.",
                        "Храбрость — это когда знаешь, что проиграешь, но всё равно идешь."
                    },
                    Reviews = new List<Review>
                    {
                        new Review { Id = _nextReviewId++, BookId = 7, UserName = "Андрей", Rating = 5, Comment = "Важная книга о справедливости!", Date = DateTime.Now.AddDays(-9) }
                    }
                },
                // 8. 451 градус по Фаренгейту
                new Book
                {
                    Id = 8,
                    Title = "451 градус по Фаренгейту",
                    Author = "Рэй Брэдбери",
                    Description = "Антиутопия о мире, где книги запрещены и сжигаются.",
                    CoverUrl = "/images/fahrenheit_451.jpg",
                    PdfUrl = "/books/fahrenheit_451.pdf",
                    Year = 1953,
                    Genre = "Антиутопия",
                    Views = random.Next(100, 5000),
                    IsNew = false,
                    Quotes = new List<string>
                    {
                        "Нечего смотреть, ничего не видно, зато всё понятно.",
                        "Книги — это зеркала: если в них заглядывает обезьяна, то оттуда не может выглянуть апостол."
                    },
                    Reviews = new List<Review>
                    {
                        new Review { Id = _nextReviewId++, BookId = 8, UserName = "Роман", Rating = 5, Comment = "Обязательно к прочтению!", Date = DateTime.Now.AddDays(-11) }
                    }
                },
                // 9. Четвёртое крыло (НОВИНКА)
                new Book
                {
                    Id = 9,
                    Title = "Четвёртое крыло",
                    Author = "Ребекка Яррос",
                    Description = "Эпическое фэнтези о драконах, магии и борьбе за выживание. Бестселлер 2023 года.",
                    CoverUrl = "/images/fourth_wing.jpg",
                    PdfUrl = "/books/fourth_wing.pdf",
                    Year = 2023,
                    Genre = "Фэнтези",
                    Views = random.Next(100, 5000),
                    IsNew = true,
                    Quotes = new List<string>
                    {
                        "Страх — это не враг. Враг — это позволить страху управлять тобой.",
                        "Драконы не служат людям. Они выбирают равных."
                    },
                    Reviews = new List<Review>()
                },
                // 10. Железное пламя (НОВИНКА)
                new Book
                {
                    Id = 10,
                    Title = "Железное пламя",
                    Author = "Ребекка Яррос",
                    Description = "Продолжение бестселлера «Четвёртое крыло». Новые испытания и битвы.",
                    CoverUrl = "/images/iron_flame.jpg",
                    PdfUrl = "/books/iron_flame.pdf",
                    Year = 2024,
                    Genre = "Фэнтези",
                    Views = random.Next(100, 5000),
                    IsNew = true,
                    Quotes = new List<string>
                    {
                        "Тьма не отступает перед светом. Она учится с ним сосуществовать.",
                        "Сила не в способности убивать, а в готовности защищать."
                    },
                    Reviews = new List<Review>()
                },
                // 11. Женщины (НОВИНКА)
                new Book
                {
                    Id = 11,
                    Title = "Женщины",
                    Author = "Кристин Ханна",
                    Description = "Трогательная история о женщинах на Вьетнамской войне.",
                    CoverUrl = "/images/women.jpg",
                    PdfUrl = "/books/women.pdf",
                    Year = 2024,
                    Genre = "Драма",
                    Views = random.Next(100, 5000),
                    IsNew = true,
                    Quotes = new List<string>
                    {
                        "Ты сильнее, чем думаешь, и храбрее, чем веришь.",
                        "Иногда нужно потерять всё, чтобы понять, что действительно важно."
                    },
                    Reviews = new List<Review>()
                },
                


            };

            // Вычисляем средний рейтинг для каждой книги
            foreach (var book in _books)
            {
                if (book.Reviews.Any())
                {
                    book.AverageRating = book.Reviews.Average(r => r.Rating);
                }
                else
                {
                    book.AverageRating = 0;
                }
            }
        }

        public List<Book> GetAllBooks() => _books.ToList();

        public List<Book> GetNewBooks() => _books.Where(b => b.IsNew).ToList();

        public List<Book> GetFavorites() => _books.Where(b => _favorites.Contains(b.Id)).ToList();

        public void AddToFavorites(int bookId)
        {
            if (!_favorites.Contains(bookId))
                _favorites.Add(bookId);
        }

        public void RemoveFromFavorites(int bookId)
        {
            if (_favorites.Contains(bookId))
                _favorites.Remove(bookId);
        }

        public bool IsFavorite(int bookId) => _favorites.Contains(bookId);

        public Book? GetBookById(int id)
        {
            var book = _books.FirstOrDefault(b => b.Id == id);
            if (book != null) book.Views += 1;
            return book;
        }

        public List<Book> SearchBooks(string query)
        {
            if (string.IsNullOrWhiteSpace(query))
                return _books.ToList();

            return _books.Where(b =>
                b.Title.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                b.Author.Contains(query, StringComparison.OrdinalIgnoreCase) ||
                b.Genre.Contains(query, StringComparison.OrdinalIgnoreCase)).ToList();
        }

        public Book? AddReview(int bookId, string userName, int rating, string comment)
        {
            var book = _books.FirstOrDefault(b => b.Id == bookId);
            if (book == null) return null;

            var review = new Review
            {
                Id = _nextReviewId++,
                BookId = bookId,
                UserName = string.IsNullOrWhiteSpace(userName) ? "Гость" : userName,
                Rating = Math.Clamp(rating, 1, 5),
                Comment = comment,
                Date = DateTime.Now
            };

            book.Reviews.Add(review);
            book.AverageRating = book.Reviews.Average(r => r.Rating);

            return book;
        }

        public bool DeleteReview(int bookId, int reviewId, string userName)
        {
            var book = _books.FirstOrDefault(b => b.Id == bookId);
            if (book == null) return false;

            var review = book.Reviews.FirstOrDefault(r => r.Id == reviewId);
            if (review == null || review.UserName != userName) return false;

            book.Reviews.Remove(review);
            book.AverageRating = book.Reviews.Any() ? book.Reviews.Average(r => r.Rating) : 0;

            return true;
        }
    }
}
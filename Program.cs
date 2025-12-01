using System;
using System.Collections.Generic;
using System.Linq;

namespace pr12{
    public class Genre{
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
    }
    public class Author{
        public int Id { get; set; }
        public string FullName { get; set; }
        public string Pseudonym { get; set; }
    }
    public class Book{
        public int Id { get; set; }
        public string Title { get; set; }
        public int Year { get; set; }
        public int GenreId { get; set; }
    }
    public class BookAuthor{
        public int BookId { get; set; }
        public int AuthorId { get; set; }
    }
    public class Reader{
        public int Id { get; set; }
        public string FullName { get; set; }
        public string CardNumber { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
    }
    public class Review{
        public int Id { get; set; }
        public int Rating { get; set; }
        public string Comment { get; set; }
        public int BookId { get; set; } 
        public int ReaderId { get; set; } 
    }

    class Program{
        static List<Genre> Genres = new List<Genre>();
        static List<Author> Authors = new List<Author>();
        static List<Book> Books = new List<Book>();
        static List<BookAuthor> BookAuthors = new List<BookAuthor>();
        static List<Review> Reviews = new List<Review>();
        static List<Reader> Readers = new List<Reader>();

        static void Main(string[] args){
            Genres.Add(new Genre { Id = 1, Name = "Фантастика" });
            Authors.Add(new Author { Id = 10, FullName = "Леонид Андреев" });
            Books.Add(new Book { Id = 100, Title = "Красный смех", GenreId = 1 });
            BookAuthors.Add(new BookAuthor { BookId = 100, AuthorId = 10 });
            Readers.Add(new Reader { Id = 500, FullName = "Сергей" });
            Reviews.Add(new Review { Id = 1, BookId = 100, ReaderId = 500, Rating = 5, Comment = "Самое то после пар" });
            foreach (var review in Reviews){
                var book = Books.FirstOrDefault(b => b.Id == review.BookId);
                
                var reader = Readers.FirstOrDefault(r => r.Id == review.ReaderId);

                var genre = Genres.FirstOrDefault(g => g.Id == book.GenreId);

                Console.WriteLine($"Отзыв #{review.Id}:");
                Console.WriteLine($" - Книга: {book.Title} ({genre.Name})");
                Console.WriteLine($" - Автор отзыва: {reader.FullName}");
                Console.WriteLine($" - Оценка: {review.Rating}/5");
                Console.WriteLine($" - Текст: {review.Comment}");
            }
        }
    }
}
